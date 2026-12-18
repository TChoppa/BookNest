using BookNest.DatabaseContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Controllers
{
    // only Admin can make someone a Librarian or Admin
    [Authorize(Roles = "Admin")]
    [AutoValidateAntiforgeryToken]
    public class UsersController : Controller
    {
        private readonly AppDbContext _dbContext;

        public UsersController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Roles = await _dbContext.RoleMasters.AsNoTracking().OrderBy(r => r.RoleId).ToListAsync();
            return View(await _dbContext.users.AsNoTracking().OrderBy(u => u.Username).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(int userId, int roleId)
        {
            var user = await _dbContext.users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || !await _dbContext.RoleMasters.AnyAsync(r => r.RoleId == roleId))
                TempData["Message"] = "User or role not found.";
            else if (string.Equals(user.Username, User.Identity!.Name, StringComparison.OrdinalIgnoreCase))
                TempData["Message"] = "You can't change your own role."; // keeps at least one Admin
            else
            {
                user.Fk_RoleId = roleId;
                await _dbContext.SaveChangesAsync();
                TempData["Message"] = $"Role updated. {user.Username} gets it at their next login.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
