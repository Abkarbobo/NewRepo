using System.ComponentModel.DataAnnotations;

namespace TanwirWebsite.Models
{
    public class ServiceItem
    {
        public int Id { get; set; }

        [Required]
        public string TextAr { get; set; } = string.Empty;

        [Required]
        public string TextEn { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        // Foreign Key — ربط مع جدول Services
        public int ServiceId { get; set; }
        public Service Service { get; set; } = null!;
    }
}