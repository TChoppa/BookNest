using BookNest.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookNest.Controllers
{
    [Authorize(Roles = "Admin")]
    [AutoValidateAntiforgeryToken]
    public class AdminDeleteController : Controller
    {
        private readonly AdminDeleteService _delete;

        public AdminDeleteController(AdminDeleteService delete)
        {
            _delete = delete;
        }

        [HttpPost]
        public async Task<IActionResult> Orders(int[] ids, string? returnUrl) =>
            Back(returnUrl, $"{await _delete.DeleteOrderItemsAsync(ids)} order record(s) deleted.");

        [HttpPost]
        public async Task<IActionResult> Rooms(int[] ids, string? returnUrl) =>
            Back(returnUrl, $"{await _delete.DeleteRoomsAsync(ids)} room(s) deleted.");

        [HttpPost]
        public async Task<IActionResult> Publications(int[] ids, string? returnUrl)
        {
            var (deleted, hidden) = await _delete.DeletePublicationsAsync(ids);
            return Back(returnUrl, $"{deleted} book(s) deleted, {hidden} sold book(s) removed from the shop.");
        }

        [HttpPost]
        public async Task<IActionResult> Sales(int[] ids, string? returnUrl) =>
            Back(returnUrl, $"{await _delete.DeleteSalesAsync(ids)} sale record(s) deleted.");

        [HttpPost]
        public async Task<IActionResult> Waitlist(int[] ids, string? returnUrl) =>
            Back(returnUrl, $"{await _delete.DeleteWaitlistEntriesAsync(ids)} waitlist entry(ies) deleted.");

        [HttpPost]
        public async Task<IActionResult> Users(int[] ids, string? returnUrl) =>
            Back(returnUrl, $"{await _delete.DeleteUsersAsync(ids, User.Identity!.Name!)} account(s) deleted.");

        private IActionResult Back(string? returnUrl, string message)
        {
            TempData["Message"] = message;
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/Home/Dashboard");
        }
    }
}
