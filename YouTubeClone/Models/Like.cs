namespace YouTubeClone.Models
{
    public class Like
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string UserId { get; set; }
        public  ApplicationUser User { get; set; }
        public required string VideoId { get; set; }
        public  Video Video { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    }
}
