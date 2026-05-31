using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TanwirWebsite.Data;
using TanwirWebsite.Models;

namespace TanwirWebsite.Controllers
{
    public class HomeController : Controller
    {
        // الـ DbContext — للتواصل مع قاعدة البيانات
        private readonly AppDbContext _context;

        // Dependency Injection — ASP.NET يعطينا الـ DbContext تلقائياً
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // الصفحة الرئيسية
        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                // جلب الخدمات مع بنودها من قاعدة البيانات
                Services = await _context.Services
                    .Where(s => s.IsActive)
                    .Include(s => s.Items)  // جلب ServiceItems معها
                    .OrderBy(s => s.DisplayOrder)
                    .ToListAsync(),

                // جلب شهادات العملاء
                Testimonials = await _context.Testimonials
                    .Where(t => t.IsActive)
                    .ToListAsync(),

                // جلب إعدادات الموقع وتحويلها لـ Dictionary
                Settings = await _context.SiteSettings
                    .ToDictionaryAsync(s => s.Key, s => s.Value)
            };

            return View(viewModel);
        }

        // صفحة الخطأ
        public IActionResult Error()
        {
            return View();
        }
        public IActionResult Errorxx()
        {
            return View();
        }



        // استقبال نموذج التواصل وحفظه في قاعدة البيانات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(ContactMessage contactMessage)
        {
            if (ModelState.IsValid)
            {
                contactMessage.CreatedAt = DateTime.Now;
                contactMessage.IsRead = false;
                _context.ContactMessages.Add(contactMessage);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }


}

