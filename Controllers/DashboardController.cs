using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TanwirWebsite.Data;
using TanwirWebsite.Models;


namespace TanwirWebsite.Controllers


{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "لوحة التحكم";
            ViewBag.MessagesCount = await _context.ContactMessages.CountAsync();
            ViewBag.NewMessages = await _context.ContactMessages.Where(m => !m.IsRead).CountAsync();
            ViewBag.ServicesCount = await _context.Services.CountAsync();
            ViewBag.TestimonialsCount = await _context.Testimonials.CountAsync();
            return View();
        }

        public async Task<IActionResult> Messages(string filter = "all")
        {
            ViewData["Title"] = "الرسائل الواردة";

            var query = _context.ContactMessages.AsQueryable();

            if (filter == "new")
                query = query.Where(m => !m.IsRead);

            var messages = await query
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Messages");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message != null)
            {
                _context.ContactMessages.Remove(message);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Messages");
        }

        public async Task<IActionResult> Services()
        {
            ViewData["Title"] = "إدارة الخدمات";
            var services = await _context.Services
                .Include(s => s.Items)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();
            return View(services);
        }

        public async Task<IActionResult> Testimonials()
        {
            ViewData["Title"] = "آراء العملاء";
            var testimonials = await _context.Testimonials
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            return View(testimonials);
        }

        public async Task<IActionResult> Settings()
        {
            ViewData["Title"] = "إعدادات الموقع";
            var settings = await _context.SiteSettings.ToListAsync();
            return View(settings);
        }

        [HttpPost]
        public async Task<IActionResult> SaveSettings(List<SiteSetting> settings)
        {
            foreach (var setting in settings)
            {
                var existing = await _context.SiteSettings.FindAsync(setting.Id);
                if (existing != null)
                {
                    existing.Value = setting.Value;
                }
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم حفظ الإعدادات بنجاح";
            return RedirectToAction("Settings");
        }
        // ===== إدارة الخدمات =====

        // إضافة خدمة جديدة - GET
        public IActionResult CreateService()
        {
            ViewData["Title"] = "إضافة خدمة جديدة";
            return View();
        }

        // إضافة خدمة جديدة - POST
        [HttpPost]
        public async Task<IActionResult> CreateService(Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة الخدمة بنجاح";
                return RedirectToAction("Services");
            }
            return View(service);
        }

        // تعديل خدمة - GET
        public async Task<IActionResult> EditService(int id)
        {
            ViewData["Title"] = "تعديل الخدمة";
            var service = await _context.Services
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
                return NotFound();

            return View(service);
        }

        // تعديل خدمة - POST
        [HttpPost]
        public async Task<IActionResult> EditService(Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Services.Update(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تعديل الخدمة بنجاح";
                return RedirectToAction("Services");
            }
            return View(service);
        }

        // حذف خدمة
        [HttpPost]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.Services
                .Include(s => s.Items)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (service != null)
            {
                _context.ServiceItems.RemoveRange(service.Items);
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف الخدمة بنجاح";
            }
            return RedirectToAction("Services");
        }

        // ===== إدارة بنود الخدمة =====

        // إضافة بند جديد
        [HttpPost]
        public async Task<IActionResult> AddServiceItem(int serviceId, string textAr, string textEn)
        {
            var item = new ServiceItem
            {
                ServiceId = serviceId,
                TextAr = textAr,
                TextEn = textEn,
                DisplayOrder = await _context.ServiceItems
                                    .Where(i => i.ServiceId == serviceId)
                                    .CountAsync() + 1
            };
            _context.ServiceItems.Add(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم إضافة البند بنجاح";
            return RedirectToAction("EditService", new { id = serviceId });
        }

        // ===== إدارة آراء العملاء =====

        // إضافة رأي جديد - GET
        public IActionResult CreateTestimonial()
        {
            ViewData["Title"] = "إضافة رأي عميل";
            return View();
        }

        // إضافة رأي جديد - POST
        [HttpPost]
        public async Task<IActionResult> CreateTestimonial(Testimonial testimonial)
        {
            if (ModelState.IsValid)
            {
                testimonial.CreatedAt = DateTime.Now;
                _context.Testimonials.Add(testimonial);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم إضافة الرأي بنجاح";
                return RedirectToAction("Testimonials");
            }
            return View(testimonial);
        }

        // تعديل رأي - GET
        public async Task<IActionResult> EditTestimonial(int id)
        {
            ViewData["Title"] = "تعديل رأي العميل";
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial == null) return NotFound();
            return View(testimonial);
        }

        // تعديل رأي - POST
        [HttpPost]
        public async Task<IActionResult> EditTestimonial(Testimonial testimonial)
        {
            if (ModelState.IsValid)
            {
                _context.Testimonials.Update(testimonial);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم تعديل الرأي بنجاح";
                return RedirectToAction("Testimonials");
            }
            return View(testimonial);
        }

        // حذف رأي
        [HttpPost]
        public async Task<IActionResult> DeleteTestimonial(int id)
        {
            var testimonial = await _context.Testimonials.FindAsync(id);
            if (testimonial != null)
            {
                _context.Testimonials.Remove(testimonial);
                await _context.SaveChangesAsync();
                TempData["Success"] = "تم حذف الرأي بنجاح";
            }
            return RedirectToAction("Testimonials");
        }
        // حذف بند
        [HttpPost]
        public async Task<IActionResult> DeleteServiceItem(int id, int serviceId)
        {
            var item = await _context.ServiceItems.FindAsync(id);
            if (item != null)
            {
                _context.ServiceItems.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("EditService", new { id = serviceId });
      
        }
     
    }
}