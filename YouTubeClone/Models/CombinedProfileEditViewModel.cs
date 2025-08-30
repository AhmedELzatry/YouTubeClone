namespace YouTubeClone.Models
{
    public class CombinedProfileEditViewModel
    {
        public ApplicationUser User { get; set; }
        public List<Video>? MyVideos { get; set; }
    }
}
