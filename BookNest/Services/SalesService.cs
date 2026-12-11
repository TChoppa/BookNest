using BookNest.DatabaseContext;
using BookNest.DTO;
using BookNest.IServices;
using BookNest.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services
{
    public class SalesService : ISalesService
    {
        private readonly AppDbContext _dbContext;

        public SalesService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MarketplaceSetting> GetSettingAsync() =>
            await _dbContext.MarketplaceSettings.OrderBy(s => s.MarketplaceSettingId).FirstOrDefaultAsync()
            ?? new MarketplaceSetting();

        public async Task SaveSettingAsync(string? upiId, decimal commissionPercent)
        {
            var setting = await GetSettingAsync();
            setting.UpiId = string.IsNullOrWhiteSpace(upiId) ? null : upiId.Trim();
            setting.CommissionPercent = commissionPercent;
            if (setting.MarketplaceSettingId == 0)
                _dbContext.MarketplaceSettings.Add(setting);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<string?> BuyAsync(string buyer, int publicationId, string paymentMethod, string? reference)
        {
            var publication = await _dbContext.Publications.FirstOrDefaultAsync(p => p.PublicationId == publicationId);
            if (publication == null || publication.Status != Publication.Approved)
                return "This book is not available.";
            if (string.Equals(publication.AuthorUsername, buyer, StringComparison.OrdinalIgnoreCase))
                return "You can't buy your own book.";
            if (await _dbContext.PublicationSales.AnyAsync(s => s.PublicationId == publicationId
                    && s.BuyerUsername == buyer && s.Status != PublicationSale.Rejected))
                return "You have already requested this book.";

            var setting = await GetSettingAsync();
            if (paymentMethod != "Cash" && !(paymentMethod == "UPI" && setting.UpiId != null))
                return "Choose a payment method.";
            reference = reference?.Trim();
            if (paymentMethod == "UPI" && (string.IsNullOrEmpty(reference) || reference.Length > 50))
                return "Enter the UPI transaction reference (up to 50 characters).";

            var commission = Math.Round(publication.Price * setting.CommissionPercent / 100, 2, MidpointRounding.AwayFromZero);
            _dbContext.PublicationSales.Add(new PublicationSale
            {
                PublicationId = publicationId,
                BuyerUsername = buyer,
                Amount = publication.Price,
                CommissionPercent = setting.CommissionPercent,
                CommissionAmount = commission,
                AuthorAmount = publication.Price - commission,
                PaymentMethod = paymentMethod,
                PaymentReference = paymentMethod == "UPI" ? reference : null,
                RequestedAt = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync();
            return null;
        }

        private IQueryable<PublicationSale> Sales =>
            _dbContext.PublicationSales.AsNoTracking().Include(s => s.Publication)
                .OrderByDescending(s => s.RequestedAt);

        public Task<List<PublicationSale>> GetPurchasesAsync(string buyer) =>
            Sales.Where(s => s.BuyerUsername == buyer).ToListAsync();

        public Task<List<PublicationSale>> GetSalesOfAuthorAsync(string author) =>
            Sales.Where(s => s.Publication.AuthorUsername == author && s.Status == PublicationSale.Paid).ToListAsync();

        public Task<List<PublicationSale>> GetAllAsync() => Sales.ToListAsync();

        // single conditional updates, so a double click can't process a sale twice
        public async Task<bool> ReviewPaymentAsync(int saleId, bool received)
        {
            var status = received ? PublicationSale.Paid : PublicationSale.Rejected;
            return await _dbContext.PublicationSales
                .Where(s => s.PublicationSaleId == saleId && s.Status == PublicationSale.Pending)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(s => s.Status, status)
                    .SetProperty(s => s.ReviewedAt, DateTime.UtcNow)) == 1;
        }

        public async Task<bool> SettleAsync(int saleId) =>
            await _dbContext.PublicationSales
                .Where(s => s.PublicationSaleId == saleId && s.Status == PublicationSale.Paid && s.SettledAt == null)
                .ExecuteUpdateAsync(set => set.SetProperty(s => s.SettledAt, DateTime.UtcNow)) == 1;

        public Task<bool> HasPaidAsync(string buyer, int publicationId) =>
            _dbContext.PublicationSales.AnyAsync(s => s.PublicationId == publicationId
                && s.BuyerUsername == buyer && s.Status == PublicationSale.Paid);

        public Task<int> GetPendingCountAsync() =>
            _dbContext.PublicationSales.CountAsync(s => s.Status == PublicationSale.Pending);

        public async Task<SalesSummaryDto> GetSummaryAsync(string username)
        {
            var sales = _dbContext.PublicationSales;
            var paid = sales.Where(s => s.Status == PublicationSale.Paid);
            var mine = paid.Where(s => s.Publication.AuthorUsername == username);
            return new SalesSummaryDto
            {
                Purchased = await paid.CountAsync(s => s.BuyerUsername == username),
                AwaitingConfirmation = await sales.CountAsync(s => s.BuyerUsername == username && s.Status == PublicationSale.Pending),
                Earned = await mine.SumAsync(s => s.AuthorAmount),
                AwaitingPayout = await mine.Where(s => s.SettledAt == null).SumAsync(s => s.AuthorAmount),
                Commission = await paid.SumAsync(s => s.CommissionAmount),
                PaymentsToConfirm = await GetPendingCountAsync(),
                PayoutsDue = await paid.Where(s => s.SettledAt == null).SumAsync(s => s.AuthorAmount)
            };
        }
    }
}
