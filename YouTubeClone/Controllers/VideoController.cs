using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YouTubeClone.Data;
using YouTubeClone.Models;

namespace YouTubeClone.Controllers
{
    public class VideoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public VideoController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // GET: /Video/Upload
        public IActionResult Upload()
        {
            return View();
        }

        // POST: /Video/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(Video model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if (model.VideoSource == null || model.Thumbnail == null)
            {
                ModelState.AddModelError("", "Video file and thumbnail are required.");
                return View(model);
            }

            // Save video file
            string videoFolder = Path.Combine(_env.WebRootPath, "videos");
            string videoFileName = Guid.NewGuid().ToString() + "_" + model.VideoSource.FileName;
            string videoPath = Path.Combine(videoFolder, videoFileName);
            using (var stream = new FileStream(videoPath, FileMode.Create))
            {
                await model.VideoSource.CopyToAsync(stream);
            }

            // Save thumbnail
            string thumbFolder = Path.Combine(_env.WebRootPath, "thumbnails");
            string thumbFileName = Guid.NewGuid().ToString() + "_" + model.Thumbnail.FileName;
            string thumbPath = Path.Combine(thumbFolder, thumbFileName);
            using (var stream = new FileStream(thumbPath, FileMode.Create))
            {
                await model.Thumbnail.CopyToAsync(stream);
            }

            // Create new video
            var video = new Video
            {
                Title = model.Title,
                Description = model.Description,
                VideoSourceUrl = "/videos/" + videoFileName,
                ThumbnailUrl =  thumbFileName,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home", new { id = video.Id });
        }

       

       

        // POST: /Video/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video == null) return NotFound();

            var likes = await _context.Likes.Where(l => l.VideoId == id).ToListAsync();

            var comments = await _context.Comments.Where(c => c.VideoId == id).ToListAsync();

            var views = await _context.Views.Where(v => v.VideoId == id).ToListAsync();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (video.UserId != currentUserId) return Forbid();

            _context.Likes.RemoveRange(likes);
            _context.Comments.RemoveRange(comments);
            _context.Views.RemoveRange(views);
            _context.Videos.Remove(video);
            await _context.SaveChangesAsync();

            return RedirectToAction("Edit", "Profile");
        }
    }
}
