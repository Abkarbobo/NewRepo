using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TanwirWebsite.Models;

namespace TanwirWebsite.Data
{
    // غيّرنا DbContext إلى IdentityDbContext
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceItem> ServiceItems { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data — نفس الكود السابق
            modelBuilder.Entity<Service>().HasData(
                new Service { Id = 1, TitleAr = "تخليص المعاملات الحكومية", TitleEn = "Government Transactions", DescriptionAr = "نتولى كافة معاملاتك الحكومية", DescriptionEn = "We handle all government transactions", Icon = "fas fa-file-signature", DisplayOrder = 1, IsActive = true },
                new Service { Id = 2, TitleAr = "التأشيرات والزيارات الدولية", TitleEn = "International Visas", DescriptionAr = "نقدم خدمات التأشيرات لجميع الجنسيات", DescriptionEn = "Visa services for all nationalities", Icon = "fas fa-passport", DisplayOrder = 2, IsActive = true },
                new Service { Id = 3, TitleAr = "السفر والسياحة", TitleEn = "Travel & Tourism", DescriptionAr = "باقات سياحية متكاملة", DescriptionEn = "Integrated tourism packages", Icon = "fas fa-plane-departure", DisplayOrder = 3, IsActive = true }
            );

            modelBuilder.Entity<ServiceItem>().HasData(
                new ServiceItem { Id = 1, ServiceId = 1, TextAr = "خدمات الشركات ورجال الأعمال (تسهيل)", TextEn = "Corporate & Business Services (Tashil)", DisplayOrder = 1 },
                new ServiceItem { Id = 2, ServiceId = 1, TextAr = "العمالة المساعدة (تدبير)", TextEn = "Domestic Helper (Tadbeer)", DisplayOrder = 2 },
                new ServiceItem { Id = 3, ServiceId = 1, TextAr = "الهوية والجنسية والجمارك", TextEn = "Identity, Citizenship & Customs", DisplayOrder = 3 },
                new ServiceItem { Id = 4, ServiceId = 1, TextAr = "إصدار وتجديد الرخص التجارية", TextEn = "Trade License Issuance & Renewal", DisplayOrder = 4 },
                new ServiceItem { Id = 5, ServiceId = 2, TextAr = "تأشيرات الأشقاء السودانيين", TextEn = "Sudanese Brothers Visas", DisplayOrder = 1 },
                new ServiceItem { Id = 6, ServiceId = 2, TextAr = "تأشيرات المملكة العربية السعودية", TextEn = "Saudi Arabia Visas", DisplayOrder = 2 },
                new ServiceItem { Id = 7, ServiceId = 2, TextAr = "تأشيرات دولية متعددة", TextEn = "Multiple International Visas", DisplayOrder = 3 },
                new ServiceItem { Id = 8, ServiceId = 3, TextAr = "حجوزات الطيران والفنادق", TextEn = "Flight & Hotel Bookings", DisplayOrder = 1 },
                new ServiceItem { Id = 9, ServiceId = 3, TextAr = "باقات شهر العسل", TextEn = "Honeymoon Packages", DisplayOrder = 2 },
                new ServiceItem { Id = 10, ServiceId = 3, TextAr = "رحلات الحج والعمرة", TextEn = "Hajj & Umrah Trips", DisplayOrder = 3 }
            );

            modelBuilder.Entity<Testimonial>().HasData(
                new Testimonial { Id = 1, ClientName = "أحمد محمد", ClientTitle = "رجل أعمال", QuoteAr = "خدمة ممتازة وسريعة في إنهاء معاملات الإقامة.", QuoteEn = "Excellent and fast service.", AvatarUrl = "https://i.pravatar.cc/150?img=12", IsActive = true },
                new Testimonial { Id = 2, ClientName = "سارة علي", ClientTitle = "سائحة", QuoteAr = "أفضل باقات شهر العسل. الأسعار تنافسية.", QuoteEn = "Best honeymoon packages.", AvatarUrl = "https://i.pravatar.cc/150?img=5", IsActive = true },
                new Testimonial { Id = 3, ClientName = "خالد سالم", ClientTitle = "مدير شركة", QuoteAr = "تعامل راقي واحترافية عالية.", QuoteEn = "High-class and professional.", AvatarUrl = "https://i.pravatar.cc/150?img=60", IsActive = true }
            );

            modelBuilder.Entity<SiteSetting>().HasData(
                new SiteSetting { Id = 1, Key = "phone1", Value = "03 736 0315", Description = "رقم الهاتف الأول" },
                new SiteSetting { Id = 2, Key = "phone2", Value = "055 480 2877", Description = "رقم الهاتف الثاني" },
                new SiteSetting { Id = 3, Key = "phone3", Value = "052 608 0446", Description = "رقم الهاتف الثالث" },
                new SiteSetting { Id = 4, Key = "email", Value = "info@tanwir-travel.com", Description = "البريد الإلكتروني" },
                new SiteSetting { Id = 5, Key = "address_ar", Value = "دولة الإمارات - العين - وسط المدينة", Description = "العنوان بالعربية" },
                new SiteSetting { Id = 6, Key = "address_en", Value = "UAE, Al Ain - City Center", Description = "العنوان بالإنجليزية" }
            );
        }
    }
}