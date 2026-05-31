namespace TanwirWebsite.Models
{
    public class HomeViewModel
    {
        // الخدمات مع بنودها
        public List<Service> Services { get; set; } = new List<Service>();

        // شهادات العملاء
        public List<Testimonial> Testimonials { get; set; } = new List<Testimonial>();

        // إعدادات الموقع (الهاتف، العنوان...)
        public Dictionary<string, string> Settings { get; set; } = new Dictionary<string, string>();
    }
}