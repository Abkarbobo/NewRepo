using System.ComponentModel.DataAnnotations;

namespace TanwirWebsite.Models
{
    public class Testimonial
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string ClientName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ClientTitle { get; set; } = string.Empty;

        [Required]
        public string QuoteAr { get; set; } = string.Empty;

        [Required]
        public string QuoteEn { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? AvatarUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}