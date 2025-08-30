using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations.Schema;
using System.Composition.Convention;

namespace YouTubeClone.Models
{
    [NotMapped]
    public class CombinedHomeViewModel
    {
        public ApplicationUser User { get; set; }
        public List<Video> videos { get; set; }

    }
}
