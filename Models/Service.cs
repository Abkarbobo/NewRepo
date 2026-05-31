using System.ComponentModel.DataAnnotations;

namespace TanwirWebsite.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string TitleAr { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string TitleEn { get; set; } = string.Empty;

        [Required]
        public string DescriptionAr { get; set; } = string.Empty;

        [Required]
        public string DescriptionEn { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Icon { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // علاقة One-to-Many
        public ICollection<ServiceItem> Items { get; set; } = new List<ServiceItem>();
    }
}