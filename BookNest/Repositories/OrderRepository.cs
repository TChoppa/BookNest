using BookNest.DatabaseContext;
using BookNest.Interfaces;
using BookNest.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _dbContext;
        public OrderRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddOrder(Order entity)
        {
            await _dbContext.Orders.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddOrderItem(OrderItem entity)
        {
            await _dbContext.OrderItems.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<List<Order>> GetAllOrders()
        {
            return await _dbContext.Orders.ToListAsync();
        }
        public async Task<List<Order>> GetOrderByUsername(string username)
        {
            return await _dbContext.Orders.Where(x => x.Username == username).ToListAsync();
        }
        public async Task<List<OrderItem>> GetOrderItemByUsername(int orderId)
        {
            return await _dbContext.OrderItems.Where(x => x.OrderId == orderId).ToListAsync();
        }
        public async Task<List<OrderItem>> GetAllOrderItems()
        {
            return await _dbContext.OrderItems.ToListAsync();
        }

        public async Task<OrderItem> GetOrderItemById(int orderItemId)
        {
            return await _dbContext.OrderItems.FirstOrDefaultAsync(i => i.OrderItemId == orderItemId);
        }

        public async Task<Order> GetOrderById(int orderId)
        {
            return await _dbContext.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        }
        public async Task<Order> UpdateOrder(Order order)
        {
            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync();
            return order;
        }
        public async Task UpdateOrderItem(OrderItem orderItem)
        {
            _dbContext.OrderItems.Update(orderItem);
            await _dbContext.SaveChangesAsync();
            //return orderItem;
        }
        public async Task UpdateOrderItemsBulk(List<OrderItem> orderItems)
        {
            _dbContext.OrderItems.UpdateRange(orderItems);
            await _dbContext.SaveChangesAsync();
        }
        public async Task DeleteOrderItem(int orderItemId)
        {
            // Remove the order item and delete the parent order if it has no more items
            var item = await _dbContext.OrderItems.FirstOrDefaultAsync(i => i.OrderItemId == orderItemId);
            if (item == null) return;

            // Use a transaction to ensure atomicity
            using (var tx = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    var book = await _dbContext.Books.Where(x => x.BookId == item.BookId).FirstOrDefaultAsync();
                    // returned copies are already back in stock, so don't add them twice
                    if (book != null && item.ReturnStatus != "Returned")
                    {
                        book.AvailableQuantity += item.Quantity;
                        await _dbContext.SaveChangesAsync();
                    }

                    var orderId = item.OrderId;
                    _dbContext.OrderItems.Remove(item);
                    await _dbContext.SaveChangesAsync();

                    // if no remaining items for the order, remove the order as well
                    var remaining = await _dbContext.OrderItems.AnyAsync(i => i.OrderId == orderId);
                    if (!remaining)
                    {
                        var parent = await _dbContext.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
                        if (parent != null)
                        {
                            _dbContext.Orders.Remove(parent);
                            await _dbContext.SaveChangesAsync();
                        }
                    }

                    await tx.CommitAsync();
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            }
        }

        public async Task<List<int>> DeleteAllOrders()
        {
            var items = await _dbContext.OrderItems.ToListAsync();
            var outstanding = items.Where(i => i.ReturnStatus != "Returned").ToList();
            var bookIds = outstanding.Select(i => i.BookId).Distinct().ToList();
            var books = await _dbContext.Books.Where(b => bookIds.Contains(b.BookId)).ToListAsync();

            foreach (var book in books)
                book.AvailableQuantity += outstanding.Where(i => i.BookId == book.BookId).Sum(i => i.Quantity);

            _dbContext.OrderItems.RemoveRange(items);
            _dbContext.Orders.RemoveRange(await _dbContext.Orders.ToListAsync());

            // a single SaveChanges runs in one transaction
            await _dbContext.SaveChangesAsync();
            return bookIds;
        }

        public async Task<(List<(OrderItem oi, Order o)> data, int totalCount)>
    GetOverdueNotClearedOrders(int page, int pageSize, string? search)
        {
            var query = from oi in _dbContext.OrderItems
                        join o in _dbContext.Orders
                            on oi.OrderId equals o.OrderId
                        where oi.Status != "Cleared"
                              && o.ReturnDate.HasValue
                              && o.ReturnDate < DateTime.UtcNow
                        select new { oi, o };

            // 🔍 Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    (x.oi.Title ?? "").Contains(search) ||
                    (x.o.OrderCode ?? "").Contains(search) ||
                    (x.o.Username ?? "").Contains(search)
                );
            }

            var totalCount = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.o.OrderDate)
                .Skip((Math.Max(1, page) - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // convert anonymous → tuple
            var result = data.Select(x => (x.oi, x.o)).ToList();

            return (result, totalCount);
        }

    }
}
