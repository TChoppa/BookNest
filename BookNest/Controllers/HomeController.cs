using BookNest.IServices;
using BookNest.DTO;
using BookNest.Interfaces;
using BookNest.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using System.Security.Claims;
using BookNest.Enums;
namespace BookNest.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHome _HomeService;

        
        public HomeController(ILogger<HomeController> logger , IHome homeserive)
        {
            _logger = logger;
            _HomeService = homeserive;  
        }

        public IActionResult Index()
        {
            ViewBag.PageTitle = "DashBoard";
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            ViewBag.PageTitle = "Register";

            if (dto == null)
                return BadRequest(new { success = false, message = "Invalid request data" });

            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    success = false,
                    message = "Please correct the registration fields and try again.",
                    errors = ModelState.Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(entry => entry.Key, entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray())
                });

            try
            {
                var isNotUserRegister = await _HomeService.Register(dto);

                if (isNotUserRegister)
                    return Ok(new
                    {
                        success = true,
                        message = "Registration Successful",
                        redirectUrl = Url.Action("Login", "Home")
                    });

                return Unauthorized(new { success = false, message = "Duplicate User" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.PageTitle = "Login";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            ViewBag.PageTitle = "Login";
            try { 
                    if (dto == null)
                        return BadRequest(new { success = false, message = "Invalid user" });
                    if (!ModelState.IsValid)
                        return BadRequest(new
                        {
                            success = false,
                            message = "Please enter a valid username and password.",
                            errors = ModelState.Where(entry => entry.Value?.Errors.Count > 0)
                                .ToDictionary(entry => entry.Key, entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray())
                        });

                    var loginResult = await _HomeService.Login(dto);
                if (!loginResult.Success)
                    return Unauthorized(new { success = false, message = "Invalid credentials" });
                ViewBag.RoleName = loginResult.Role;
                HttpContext.Session.SetString("RoleName", loginResult.Role);
                
                    var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.Name, loginResult.UserList.Username),
                        new Claim(ClaimTypes.Email, loginResult.UserList.Email),
                        new Claim(ClaimTypes.Role, loginResult.Role)
                    };
                    var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal,
                        new AuthenticationProperties
                        {
                            IsPersistent = false,
                            ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
                        });

                    HttpContext.Session.SetString("UserName", loginResult.UserList.Username);
                var userName = HttpContext.Session.GetString("UserName");
                ViewBag.UserName = userName;

                return Ok(new { success = true, message = loginResult.Message, redirectUrl = Url.Action("Dashboard", "Home") });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            ViewBag.PageTitle = "ForgetPassword";
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPassword dto)
        {
            ViewBag.PageTitle = "ForgetPassword";
            if (dto == null)
                return BadRequest(new { success = false, message = "Invalid user" });
            var isPasswordChange = await _HomeService.EditPasssword(dto);
            var result = isPasswordChange switch
            {
                PasswordChange.UnChanged => new { success = false, message = "Error While Changing Password" },
                PasswordChange.PasswordMismatch => new { success = false, message = "Both Password Should be Same" },
                PasswordChange.DuplicatePassword => new { success = false, message = "Previous Password is same" },
                PasswordChange.NotAllowed => new { success = false, message = "Password reset is available only for Student and Faculty accounts" },
                PasswordChange.Success => new { success = true, message = "Password Changed Successfully" },
                _ => new { success = false, message = "Invalid Credentials" }
            };

            return Ok(result);

        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Dashboard([FromServices] IPublicationService publicationService, [FromServices] ISalesService salesService)
        {
            var userName = User.Identity!.Name!;
            ViewBag.UserName = userName;
            var users = await _HomeService.GetDashboard(userName);
            var isReviewer = User.IsInRole("Librarian") || User.IsInRole("Admin");
            ViewBag.PublicationCounts = await publicationService.GetStatusCountsAsync(isReviewer ? null : userName);
            ViewBag.Sales = await salesService.GetSummaryAsync(userName);         
            return View(users);
        }
        [HttpGet]
        public async Task<IActionResult> GetUserRole()
        {
            var username = HttpContext.Session.GetString("UserName");
            var res = await _HomeService.GetUserRole(username);
            return Ok(res.ToString());
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
