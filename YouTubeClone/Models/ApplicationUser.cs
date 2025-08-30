using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace YouTubeClone.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string? Name { get; set; }

        [NotMapped]
        public IFormFile? ProfilePicture { get; set; }
        public string? ProfilePictureUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Subscription> Subscribers { get; set; } = new List<Subscription>();
        public ICollection<Subscription> SubscribedTos { get; set; } = new List<Subscription>();
        public ICollection<Like> Likes { get; set; } = new List<Like>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Video> Videos { get; set; } = new List<Video>();
        public ICollection<View> Views { get; set; } = new List<View>();


    }
}
