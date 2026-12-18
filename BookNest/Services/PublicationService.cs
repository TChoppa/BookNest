using BookNest.DatabaseContext;
using BookNest.DTO;
using BookNest.IServices;
using BookNest.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services
{
    public class PublicationService : IPublicationService
    {
        private const long MaxCoverBytes = 2 * 1024 * 1024;
        private const long MaxPdfBytes = 20 * 1024 * 1024;
        private readonly AppDbContext _dbContext;
        private readonly IWebHostEnvironment _environment;

        public PublicationService(AppDbContext dbContext, IWebHostEnvironment environment)
        {
            _dbContext = dbContext;
            _environment = environment;
        }

        // PDFs live outside wwwroot so they can't be opened by guessing a link
        private string PdfFolder => Path.Combine(_environment.ContentRootPath, "App_Data", "publications");
        private string CoverFolder => Path.Combine(_environment.WebRootPath, "uploads", "covers");

        public string GetPdfPath(Publication publication) => Path.Combine(PdfFolder, publication.PdfFileName);

        public async Task<string?> SubmitAsync(string username, PublicationSubmitDto dto)
        {
            var coverExtension = Path.GetExtension(dto.Cover!.FileName).ToLowerInvariant();
            var isPng = coverExtension == ".png" && await StartsWithAsync(dto.Cover, 0x89, 0x50, 0x4E, 0x47);
            var isJpg = (coverExtension == ".jpg" || coverExtension == ".jpeg") && await StartsWithAsync(dto.Cover, 0xFF, 0xD8, 0xFF);
            if (!(isPng || isJpg) || dto.Cover.Length > MaxCoverBytes)
                return "The cover must be a JPG or PNG image up to 2 MB.";

            if (!Path.GetExtension(dto.Pdf!.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
                || !await StartsWithAsync(dto.Pdf, 0x25, 0x50, 0x44, 0x46) // %PDF
                || dto.Pdf.Length > MaxPdfBytes)
                return "The book file must be a PDF up to 20 MB.";

            var coverName = Guid.NewGuid() + coverExtension;
            var pdfName = Guid.NewGuid() + ".pdf";
            await SaveAsync(dto.Cover, CoverFolder, coverName);
            await SaveAsync(dto.Pdf, PdfFolder, pdfName);

            _dbContext.Publications.Add(new Publication
            {
                AuthorUsername = username,
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                Price = dto.Price!.Value,
                CoverImageUrl = "/uploads/covers/" + coverName,
                PdfFileName = pdfName,
                SubmittedAt = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync();
            return null;
        }

        public Task<List<Publication>> GetApprovedAsync() =>
            _dbContext.Publications.AsNoTracking().Where(p => p.Status == Publication.Approved)
                .OrderByDescending(p => p.ReviewedAt).ToListAsync();

        public Task<List<Publication>> GetAllAsync() =>
            _dbContext.Publications.AsNoTracking().OrderByDescending(p => p.SubmittedAt).ToListAsync();

        public Task<List<Publication>> GetByAuthorAsync(string username) =>
            _dbContext.Publications.AsNoTracking().Where(p => p.AuthorUsername == username)
                .OrderByDescending(p => p.SubmittedAt).ToListAsync();

        public Task<List<Publication>> GetPendingAsync() =>
            _dbContext.Publications.AsNoTracking().Where(p => p.Status == Publication.Pending)
                .OrderBy(p => p.SubmittedAt).ToListAsync();

        public async Task<Publication?> GetAsync(int publicationId) =>
            await _dbContext.Publications.AsNoTracking().FirstOrDefaultAsync(p => p.PublicationId == publicationId);

        public Task<Dictionary<string, int>> GetStatusCountsAsync(string? authorUsername) =>
            _dbContext.Publications
                .Where(p => authorUsername == null || p.AuthorUsername == authorUsername)
                .GroupBy(p => p.Status)
                .Select(group => new { group.Key, Count = group.Count() })
                .ToDictionaryAsync(item => item.Key, item => item.Count);

        public async Task<bool> ReviewAsync(int publicationId, string reviewer, bool approve, string? reason)
        {
            var publication = await _dbContext.Publications.FirstOrDefaultAsync(p => p.PublicationId == publicationId);
            if (publication == null || publication.Status != Publication.Pending)
                return false;

            publication.Status = approve ? Publication.Approved : Publication.Rejected;
            publication.RejectionReason = approve ? null : reason?.Trim();
            publication.ReviewedBy = reviewer;
            publication.ReviewedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        private static async Task<bool> StartsWithAsync(IFormFile file, params byte[] signature)
        {
            var header = new byte[signature.Length];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            return read == header.Length && header.SequenceEqual(signature);
        }

        private static async Task SaveAsync(IFormFile file, string folder, string name)
        {
            Directory.CreateDirectory(folder);
            await using var stream = new FileStream(Path.Combine(folder, name), FileMode.CreateNew);
            await file.CopyToAsync(stream);
        }
    }
}
