using System.ComponentModel.DataAnnotations;

namespace EventEase1.Models
{
    public class Venue
    {
        [Key]
        public int VenueId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Range(1, 10000)]
        public int Capacity { get; set; }

        public string? ImageUrl { get; set; }
    }
}