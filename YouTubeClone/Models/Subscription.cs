namespace YouTubeClone.Models
{
    public class Subscription
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string SubscriberId { get; set; }
        public  ApplicationUser Subscriber { get; set; }
        public required string SubscribedToId { get; set; }
        public  ApplicationUser SubscribedTo { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    }
}
