using System.ComponentModel.DataAnnotations.Schema;

namespace YouTubeClone.Models
{
    public class Video
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Title { get; set; }
        public  string? Description { get; set; }
        public TimeSpan? Duration { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        [NotMapped]
        public IFormFile? Thumbnail { get; set; }
        public string? ThumbnailUrl { get; set; }


        [NotMapped]
        public IFormFile? VideoSource { get; set; }
        public required string VideoSourceUrl { get; set; }

        public required string UserId { get; set; }
        public  ApplicationUser User { get; set; }
        // Navigation properties for Entity Framework
        public ICollection<Like> Likes { get; set; } = new List<Like>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<View> Views { get; set; } = new List<View>();
    }
}