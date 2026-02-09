using System.ComponentModel.DataAnnotations;

namespace SampleNo.Models
{
    public class ProfileImageViewModel
    {
        public string? ExistingImageUrl { get; set; }

        [Required]
        public IFormFile ImageFile { get; set; }
    }
}
