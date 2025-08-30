using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;
using YouTubeClone.Data;
using YouTubeClone.Models;

namespace YouTubeClone.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }



        [Authorize]
        public async Task<IActionResult> Index(string userId, int skip = 0, int take = 12)
        {
            if(string.IsNullOrEmpty(userId))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }

            if (userId == null)
            {
                return NotFound();
            }

            //var user = await _userManager.FindByIdAsync(userId);
            var user = await _context.Users
                .Include(u => u.SubscribedTos)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                 user = await _userManager.FindByIdAsync(userId);

            }

            if (user == null) 
            {
                return NotFound();
            }

            var videos = await _context.Videos
                .Include(vid => vid.User)
                .Include(vid => vid.Views)
                .OrderByDescending(v => v.CreatedAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            var model = new CombinedHomeViewModel
            {
                User = user,
                videos = videos
            };


            return View(model);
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
