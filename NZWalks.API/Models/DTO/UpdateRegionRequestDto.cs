using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
    public class UpdateRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Minimum lenght of 3 is required")]
        [MaxLength(3, ErrorMessage = "Maximum lenght of 3 is required")]
        public string Code { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
