using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using YouTubeClone.Data;
using YouTubeClone.Models;

namespace YouTubeClone.Controllers
{
    public class ViewingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ViewingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string videoId)
        {
            var video = await _context.Videos
                .Include(v => v.Likes)
                .Include(v => v.Views)
                .Include(v => v.Comments)
                .ThenInclude(c => c.User)
                .Include(v => v.User)
                .ThenInclude(u => u.Subscribers)
                .FirstOrDefaultAsync(v => v.Id == videoId);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _context.Users
                .Include(u => u.SubscribedTos)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (video == null || user == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrEmpty(userId))
            {
                var existingView = await _context.Views
                    .FirstOrDefaultAsync(v => v.UserId == userId && v.VideoId == videoId);

                if (existingView == null)
                {
                    _context.Views.Add(new View
                    {
                        UserId = userId,
                        VideoId = videoId,
                        CreatedAt = DateTime.UtcNow
                    });
                    await _context.SaveChangesAsync();
                }
            }

            var model = new CombinedViewingViewModel
            {
                User = user,
                Video = video,
            };

                return View(model);
        }
    }
}
