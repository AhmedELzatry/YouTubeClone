using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using YouTubeClone.Data;
using YouTubeClone.Models;

namespace YouTubeClone.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SearchController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            if (!string.IsNullOrEmpty(searchString))
            {
                var users = await _context.Users
                    .Where(u => u.Name.ToLower().Contains(searchString.ToLower())
                             || u.UserName.ToLower().Contains(searchString.ToLower()))
                    .Include(u => u.Subscribers)
                    .ToListAsync();

                
                var videos = await _context.Videos
                    .Where(v => v.Title.ToLower().Contains(searchString.ToLower())
                             || v.Description.ToLower().Contains(searchString.ToLower()))
                    .Include(v => v.User)
                    .Include(v => v.Views)
                    .ToListAsync();


                var model = new CombinedSearchViewModel {
                    Users = users,
                    Videos = videos
                };

                return View(model);
            }
            return View(new List<object>());
        }
    }
}
