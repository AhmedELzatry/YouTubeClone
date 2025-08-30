using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;
using YouTubeClone.Data;
using YouTubeClone.Models;
using YouTubeClone.Models.Dtos;

namespace YouTubeClone.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(ApplicationDbContext context,
                                 UserManager<ApplicationUser> userManager,
                                 IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Show current user's profile
            }

            var user = await _context.Users
                 .Include(u => u.Subscribers)
                     .ThenInclude(s => s.Subscriber)      // load the Subscriber user
                 .Include(u => u.SubscribedTos)
                     .ThenInclude(s => s.SubscribedTo)    // load the SubscribedTo user
                 .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            var myVideos = await _context.Videos
                .Where(v => v.UserId == userId)
                .Include(v => v.Likes)
                .Include(v => v.Comments)
                .Include(v => v.Views)
                .ToListAsync();

            var model = new CombinedProfileViewModel
            {
                User = user,
                MyVideos = myVideos,
                SubscribersCount = user.Subscribers.Count(),
                SubscribedTosCount = user.SubscribedTos.Count(),
                IsSub = user.Subscribers?.Any(s => s.SubscriberId == userId) ?? false
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FindAsync(currentUserId);
            var videos = await _context.Videos.Where(v => v.UserId == currentUserId).ToListAsync();

            if (user == null)
            {
                return NotFound();
            }
            var model = new CombinedProfileEditViewModel
            {
                User = user,
                MyVideos = videos
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ApplicationUser user)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Verify the edited user matches the current user
            if (user.Id != currentUserId)
            {
                return Forbid(); // Or handle unauthorized edit attempt
            }

            ViewBag.User = await _context.Users.ToListAsync();
            if (ModelState.IsValid)
            {

                var existingUser = await _context.Users.FindAsync(user.Id);
                if (existingUser == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    ViewBag.User = await _context.Users.ToListAsync();

                    return View(user);
                }



                if (user.ProfilePicture != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + user.ProfilePicture.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await user.ProfilePicture.CopyToAsync(fileStream);
                    }
                    user.ProfilePictureUrl = uniqueFileName;
                }
                else
                {
                    // If no new image was uploaded, keep the existing profile picture URL
                    user.ProfilePictureUrl = existingUser.ProfilePictureUrl;
                }

                existingUser.Name = user.Name;
                existingUser.ProfilePictureUrl = user.ProfilePictureUrl;

                try
                {
                    _context.Users.Update(existingUser);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "Profile", new { userId = existingUser.Id });

                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error: {ex.GetBaseException().Message}");
                    Console.WriteLine("\n\n\n\nAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA\n\n\n\n");
                    ViewBag.User = await _context.Users.ToListAsync();

                    return View(user);
                }
            }
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe([FromBody] SubscribeRequest request)
        {
            string userId = request.UserId;

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if(currentUserId == userId)
            {
                return BadRequest("You cant Subscribe to your self");
            }


            var existingSubscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.SubscriberId == currentUserId && s.SubscribedToId == userId);

            if ( existingSubscription != null)
            {
                return BadRequest("You are already Subscribed to this user.");
            }

            var subscription = new Subscription
            {
                SubscriberId = currentUserId,
                SubscribedToId = userId
            };

            _context.Subscriptions.Add(subscription);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Subscribed successfully" });
        }

        [HttpPost]
        public async Task<IActionResult> UnSubscribe([FromBody] SubscribeRequest request)
        {

            string userId = request.UserId;

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (currentUserId == userId)
            {
                return BadRequest("You cant Subscribe to your self");
            }


            var existingSubscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.SubscriberId == currentUserId && s.SubscribedToId == userId);

            if (existingSubscription == null)
            {
                return BadRequest("You are not Subscribed to this user.");
            }

           

            _context.Subscriptions.Remove(existingSubscription);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Unsubscribed successfully" });
        }

    }
}
