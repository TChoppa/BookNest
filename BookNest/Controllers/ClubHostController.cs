using BookNest.IServices;
using BookNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace BookNest.Controllers
{
    public class ClubHostController : Controller
    {
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".txt", ".jpg", ".jpeg", ".png", ".gif"
        };
        private const long MaxFileBytes = 10 * 1024 * 1024;
        private readonly IClubHostService _clubHostService;
        public ClubHostController(IClubHostService clubHostService)
        {
            _clubHostService = clubHostService;
        }
        public async Task<IActionResult> Index()
        {
            var rooms = await _clubHostService.GetAllRooms();
            ViewBag.MemberName = await _clubHostService.GetMemberName(User.Identity?.Name);
            return View(rooms);
        }
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(ClubHostRoom room)
        {
           if (room == null) 
                return BadRequest("Room data is required.");
            var username = User.Identity!.Name!;
            await _clubHostService.CreateRoom(room, username);
            return RedirectToAction("Index");
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> JoinRoom(int roomId)
        {
            var memberName = await _clubHostService.JoinMember(roomId, User.Identity!.Name!);
            if (memberName == null)
                return BadRequest(new { success = false, message = "You can join only once, before the room starts." });
            return Ok(new { success = true, roomId, studentName = memberName });
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UploadFile(List<IFormFile> files, int roomId)
        {
            if (!await _clubHostService.CanUpload(roomId, User.Identity!.Name!))
                return StatusCode(403, new { success = false, message = "Only participants can attach files while the room is ongoing." });

            // check every file before saving any of them
            if (files.Any(f => !AllowedExtensions.Contains(Path.GetExtension(f.FileName)) || f.Length > MaxFileBytes))
                return BadRequest(new { success = false, message = "Only documents and images up to 10 MB can be attached." });

            var uploadedFiles = new List<object>();

            foreach (var file in files)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

                var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadDir);
                var path = Path.Combine(uploadDir, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var dbPath = "/uploads/" + fileName;

                var attachment = new ClubHostAttachment
                {
                    RoomId = roomId,
                    FilePath = dbPath,
                    FileName = file.FileName,
                    UploadedBy = User.Identity.Name!,
                    UploadedAt = DateTime.UtcNow
                };

                await _clubHostService.AddAttachment(attachment);

                uploadedFiles.Add(new
                {
                    filePath = dbPath,
                    fileName = file.FileName
                });
            }

            return Json(uploadedFiles);
        }
        //[HttpPost]
        //public async Task<IActionResult> UploadFile(List<IFormFile> files, int roomId)
        //{
        //    List<string> filePaths = new List<string>();

        //    foreach (var file in files)
        //    {
        //        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);

        //        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);

        //        using (var stream = new FileStream(path, FileMode.Create))
        //        {
        //            await file.CopyToAsync(stream);
        //        }

        //        var dbPath = "/uploads/" + fileName;
        //        filePaths.Add(dbPath);

        //        var attachment = new ClubHostAttachment
        //        {
        //            RoomId = roomId,
        //            FilePath = dbPath,
        //            FileName = file.FileName,
        //            UploadedBy = HttpContext.Session.GetString("UserName") ?? "Unknown",
        //            UploadedAt = DateTime.UtcNow

        //        };
        //       await _clubHostService.AddAttachment(attachment);
        //    }
        //    return Json(new { filePaths });
        //}
    }
}
