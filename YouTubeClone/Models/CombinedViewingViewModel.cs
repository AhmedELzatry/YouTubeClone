using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations.Schema;
using System.Composition.Convention;

namespace YouTubeClone.Models
{
    [NotMapped]
    public class CombinedViewingViewModel
    {
        public ApplicationUser User { get; set; }
        public Video Video { get; set; }

    }
}
