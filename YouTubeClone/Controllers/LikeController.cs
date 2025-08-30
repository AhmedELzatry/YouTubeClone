using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using YouTubeClone.Data;
using YouTubeClone.Models;

namespace YouTubeClone.Controllers
{
    public class LikeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LikeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Like(string videoId)
        {
            try
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return Json(new { success = false, message = "User not authenticated" });
                }

                var existingLike = await _context.Likes
                    .FirstOrDefaultAsync(l => l.UserId == currentUserId && l.VideoId == videoId);

                if (existingLike == null)
                {
                    // Add new like
                    _context.Likes.Add(new Like
                    {
                        UserId = currentUserId,
                        VideoId = videoId,
                        CreatedAt = DateTime.UtcNow
                    });

                    await _context.SaveChangesAsync();

                    // Get updated like count
                    var likeCount = await _context.Likes.CountAsync(l => l.VideoId == videoId);

                    return Json(new
                    {
                        success = true,
                        action = "like",
                        likeCount,
                        isLiked = true
                    });
                }
                else
                {
                    // Remove existing like
                    _context.Likes.Remove(existingLike);
                    await _context.SaveChangesAsync();

                    // Get updated like count
                    var likeCount = await _context.Likes.CountAsync(l => l.VideoId == videoId);

                    return Json(new
                    {
                        success = true,
                        action = "unlike",
                        likeCount,
                        isLiked = false
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
