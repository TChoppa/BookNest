using BookNest.DTO;
using BookNest.Models;

namespace BookNest.IServices
{
    public interface ISalesService
    {
        Task<MarketplaceSetting> GetSettingAsync();
        Task SaveSettingAsync(string? upiId, decimal commissionPercent);
        // returns an error message, or null when the purchase request was recorded
        Task<string?> BuyAsync(string buyer, int publicationId, string paymentMethod, string? reference);
        Task<List<PublicationSale>> GetPurchasesAsync(string buyer);
        Task<List<PublicationSale>> GetSalesOfAuthorAsync(string author);
        Task<List<PublicationSale>> GetAllAsync();
        Task<bool> ReviewPaymentAsync(int saleId, bool received);
        Task<bool> SettleAsync(int saleId);
        Task<bool> HasPaidAsync(string buyer, int publicationId);
        Task<int> GetPendingCountAsync();
        Task<SalesSummaryDto> GetSummaryAsync(string username);
    }
}
