using System.ComponentModel.DataAnnotations.Schema;

namespace YouTubeClone.Models
{
    [NotMapped]
    public class CombinedProfileViewModel
    {
        public ApplicationUser User { get; set; }
        public List<Video> MyVideos { get; set; }
        public int SubscribersCount { get; set; }
        public int SubscribedTosCount { get; set; }
        public bool IsSub { get; set; }
    }
}

