using BookNest.IServices;
using BookNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Controllers
{
    [Authorize]
    [AutoValidateAntiforgeryToken]
    public class SalesController : Controller
    {
        private const string Buyers = "Student,Faculty";
        private readonly ISalesService _salesService;
        private readonly IPublicationService _publicationService;

        public SalesController(ISalesService salesService, IPublicationService publicationService)
        {
            _salesService = salesService;
            _publicationService = publicationService;
        }

        [HttpGet]
        [Authorize(Roles = Buyers)]
        public async Task<IActionResult> Buy(int id)
        {
            var publication = await _publicationService.GetAsync(id);
            if (publication == null || publication.Status != Publication.Approved)
                return NotFound();

            ViewBag.UpiId = (await _salesService.GetSettingAsync()).UpiId;
            return View(publication);
        }

        [HttpPost]
        [Authorize(Roles = Buyers)]
        public async Task<IActionResult> Buy(int publicationId, string paymentMethod, string? reference)
        {
            var error = await _salesService.BuyAsync(User.Identity!.Name!, publicationId, paymentMethod, reference);
            if (error != null)
            {
                TempData["Message"] = error;
                return RedirectToAction(nameof(Buy), new { id = publicationId });
            }
            TempData["Message"] = "Request sent. You can download the book once Admin confirms your payment.";
            return RedirectToAction(nameof(Purchases));
        }

        [Authorize(Roles = Buyers)]
        public async Task<IActionResult> Purchases() => View(await _salesService.GetPurchasesAsync(User.Identity!.Name!));

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Earnings() => View(await _salesService.GetSalesOfAuthorAsync(User.Identity!.Name!));

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            ViewBag.Setting = await _salesService.GetSettingAsync();
            return View(await _salesService.GetAllAsync());
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ReviewPayment(int saleId, bool received)
        {
            var ok = await _salesService.ReviewPaymentAsync(saleId, received);
            TempData["Message"] = !ok ? "That payment was already reviewed."
                : received ? "Payment confirmed. The buyer can now download the book." : "Payment rejected.";
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Settle(int saleId)
        {
            TempData["Message"] = await _salesService.SettleAsync(saleId)
                ? "Marked as paid to the author." : "That sale can't be settled.";
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Settings(string? upiId, decimal? commissionPercent)
        {
            if (commissionPercent is null or < 0 or > 100 || upiId?.Length > 100)
            {
                TempData["Message"] = "Enter a commission between 0 and 100 and a UPI ID of up to 100 characters.";
            }
            else
            {
                await _salesService.SaveSettingAsync(upiId, commissionPercent.Value);
                TempData["Message"] = "Settings saved.";
            }
            return RedirectToAction(nameof(Manage));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingCount() => Ok(await _salesService.GetPendingCountAsync());
    }
}
