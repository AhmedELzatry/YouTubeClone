using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Security.Claims;
using System.Threading.Tasks;
using YouTubeClone.Data;
using YouTubeClone.Models;

namespace YouTubeClone.Controllers
{
    public class CommentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> GetComments(string videoId)
        {
            var comments = await _context.Comments
                .Where(c => c.VideoId == videoId)
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(comments);
            }

            return View(comments);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string content,  string videoId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request data",
                    errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }

            // 2. Get current user
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "User not authenticated"
                });
            }

            var videoExists = await _context.Videos.AnyAsync(v => v.Id == videoId);

            if (!videoExists)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Video not found"
                });
            }

            try
            {
                var comment = new Comment
                {
                    Content = content,
                    VideoId = videoId,
                    UserId = currentUserId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                var user = await _userManager.FindByIdAsync(currentUserId);

                return Ok(new
                {
                    success = true,
                    comment = new
                    {
                        comment.Id,
                        comment.Content,
                        comment.CreatedAt,
                        User = new
                        {
                            user.Id,
                            user.UserName,
                            user.Name,
                            user.ProfilePictureUrl
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while creating comment",
                    error = ex.Message
                });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(string commentId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId))
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "User not authenticated"
                });
            }
            var comment = await _context.Comments.FindAsync(commentId);
            if (comment == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Comment not found"
                });
            }
            if (comment.UserId != currentUserId)
            {
                return Forbid("YOU CAN NOT DELETE A COMMENT THAT IS NOT YOURS !!!");
            }
            try
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    success = true,
                    message = "Comment deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "An error occurred while deleting the comment",
                    error = ex.Message
                });
            }
        }
    }
}
