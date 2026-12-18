using System.Data;
using BookNest.DatabaseContext;
using BookNest.IServices;
using BookNest.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services
{
    // Bulk deletes for Admin, keeping stock, queues and files in step
    public class AdminDeleteService
    {
        private readonly AppDbContext _db;
        private readonly IOrderService _orders;
        private readonly IBookWaitlistService _waitlist;
        private readonly IPublicationService _publications;
        private readonly IWebHostEnvironment _environment;

        public AdminDeleteService(AppDbContext db, IOrderService orders, IBookWaitlistService waitlist,
            IPublicationService publications, IWebHostEnvironment environment)
        {
            _db = db;
            _orders = orders;
            _waitlist = waitlist;
            _publications = publications;
            _environment = environment;
        }

        public async Task<int> DeleteOrderItemsAsync(int[] orderItemIds)
        {
            var deleted = 0;
            foreach (var id in orderItemIds.Distinct())
                if (await _orders.DeleteOrderItemAsAdmin(id))
                    deleted++;
            return deleted;
        }

        // members and attachment rows go with the room (cascade); the files are removed here
        public async Task<int> DeleteRoomsAsync(int[] roomIds)
        {
            var rooms = await _db.ClubHostRooms.Include(r => r.Attachments)
                .Where(r => roomIds.Contains(r.Id)).ToListAsync();
            var files = rooms.SelectMany(r => r.Attachments).Select(a => a.FilePath).ToList();
            _db.ClubHostRooms.RemoveRange(rooms);
            await _db.SaveChangesAsync();

            foreach (var file in files)
                DeleteFile(Path.Combine(_environment.WebRootPath, "uploads", Path.GetFileName(file)));
            return rooms.Count;
        }

        // a book someone has paid for (or is paying for) is only hidden, so buyers and accounts keep it
        public async Task<(int Deleted, int Hidden)> DeletePublicationsAsync(int[] publicationIds)
        {
            var books = await _db.Publications.Where(p => publicationIds.Contains(p.PublicationId)).ToListAsync();
            var soldIds = await _db.PublicationSales
                .Where(s => publicationIds.Contains(s.PublicationId) && s.Status != PublicationSale.Rejected)
                .Select(s => s.PublicationId).Distinct().ToListAsync();

            var unsold = books.Where(b => !soldIds.Contains(b.PublicationId)).ToList();
            foreach (var book in books.Except(unsold))
                book.Status = Publication.Removed;
            _db.Publications.RemoveRange(unsold);
            await _db.SaveChangesAsync();

            foreach (var book in unsold)
            {
                DeleteFile(_publications.GetPdfPath(book));
                DeleteFile(Path.Combine(_environment.WebRootPath, "uploads", "covers", Path.GetFileName(book.CoverImageUrl)));
            }
            return (unsold.Count, books.Count - unsold.Count);
        }

        public Task<int> DeleteSalesAsync(int[] saleIds) =>
            _db.PublicationSales.Where(s => saleIds.Contains(s.PublicationSaleId)).ExecuteDeleteAsync();

        public async Task<int> DeleteWaitlistEntriesAsync(int[] waitlistIds)
        {
            List<BookWaitlistEntry> entries;
            var releasedBookIds = new List<int>();
            await using (var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable))
            {
                entries = await _db.BookWaitlistEntries.Where(e => waitlistIds.Contains(e.WaitlistId)).ToListAsync();

                // offered and accepted entries hold a copy; give it back
                foreach (var entry in entries.Where(e => e.Status == "Offered" || e.Status == "Accepted"))
                {
                    var book = await _db.Books.FirstOrDefaultAsync(b => b.BookId == entry.BookId);
                    if (book == null)
                        continue;
                    book.AvailableQuantity++;
                    releasedBookIds.Add(book.BookId);
                }
                _db.BookWaitlistEntries.RemoveRange(entries);
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();
            }

            foreach (var bookId in releasedBookIds.Distinct())
                await _waitlist.OfferAvailableCopiesAsync(bookId);
            return entries.Count;
        }

        public async Task<int> DeleteUsersAsync(int[] userIds, string currentUsername)
        {
            var users = await _db.users.Where(u => userIds.Contains(u.Id) && u.Username != currentUsername).ToListAsync();
            foreach (var user in users)
            {
                var name = user.Username;

                // queue entries first, so returned copies aren't offered back to this user
                await DeleteWaitlistEntriesAsync(await _db.BookWaitlistEntries
                    .Where(e => e.Username == name).Select(e => e.WaitlistId).ToArrayAsync());

                var orderIds = await _db.Orders.Where(o => o.Username == name).Select(o => o.OrderId).ToListAsync();
                await DeleteOrderItemsAsync(await _db.OrderItems
                    .Where(i => orderIds.Contains(i.OrderId)).Select(i => i.OrderItemId).ToArrayAsync());
                await _db.Orders.Where(o => o.Username == name).ExecuteDeleteAsync();
                await _db.CartList.Where(c => c.Username == name).ExecuteDeleteAsync();

                await _db.PublicationSales.Where(s => s.BuyerUsername == name && s.Status == PublicationSale.Pending)
                    .ExecuteDeleteAsync();
                await DeletePublicationsAsync(await _db.Publications
                    .Where(p => p.AuthorUsername == name).Select(p => p.PublicationId).ToArrayAsync());

                // rename the kept history, so someone registering this username later doesn't inherit it
                var former = $"{name} (deleted {user.Id})"; // brackets can't be used in a real username
                await _db.PublicationSales.Where(s => s.BuyerUsername == name)
                    .ExecuteUpdateAsync(set => set.SetProperty(s => s.BuyerUsername, former));
                await _db.Publications.Where(p => p.AuthorUsername == name)
                    .ExecuteUpdateAsync(set => set.SetProperty(p => p.AuthorUsername, former));

                _db.users.Remove(user);
                await _db.SaveChangesAsync();
            }
            return users.Count;
        }

        private static void DeleteFile(string path)
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}
