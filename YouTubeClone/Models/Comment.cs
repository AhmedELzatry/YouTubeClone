namespace YouTubeClone.Models
{
    public class Comment
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Content { get; set; }
        public required string UserId { get; set; }
        public  ApplicationUser User { get; set; }
        public required string VideoId { get; set; }
        public  Video Video { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}