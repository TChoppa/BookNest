using BookNest.DTO;
using BookNest.Models;

namespace BookNest.IServices
{
    public interface IPublicationService
    {
        // returns an error message, or null when the book was submitted
        Task<string?> SubmitAsync(string username, PublicationSubmitDto dto);
        Task<List<Publication>> GetApprovedAsync();
        Task<List<Publication>> GetAllAsync();
        Task<List<Publication>> GetByAuthorAsync(string username);
        Task<List<Publication>> GetPendingAsync();
        Task<Publication?> GetAsync(int publicationId);
        Task<bool> ReviewAsync(int publicationId, string reviewer, bool approve, string? reason);
        string GetPdfPath(Publication publication);
        // counts per status; pass null to count every author's books
        Task<Dictionary<string, int>> GetStatusCountsAsync(string? authorUsername);
    }
}
