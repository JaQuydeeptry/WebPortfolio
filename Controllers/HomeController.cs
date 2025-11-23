using Microsoft.AspNetCore.Mvc;
using WebPortfolio.Models;
using System.Collections.Generic;

namespace WebPortfolio.Controllers
{
    public class HomeController : Controller
    {
        // GET: /Home/Index
        public IActionResult Index()
        {
            return View();
        }

        // GET: /Home/Skills
        public IActionResult Skills()
        {
            // Tạo danh sách kỹ năng demo
            var skills = new List<Skill>
            {
                new Skill { Id = 1, Name = "C#", Proficiency = 90, Category = "Programming" },
                new Skill { Id = 2, Name = "ASP.NET Core", Proficiency = 85, Category = "Web Development" },
                new Skill { Id = 3, Name = "JavaScript", Proficiency = 80, Category = "Frontend" },
                new Skill { Id = 4, Name = "React", Proficiency = 70, Category = "Frontend" },
                new Skill { Id = 5, Name = "SQL", Proficiency = 75, Category = "Database" }
            };

            return View(skills);
        }

        // GET: /Home/About
        public IActionResult About()
        {
            return View();
        }

        // GET: /Home/Contact
        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactMessage());
        }

        // POST: /Home/Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                // Xử lý dữ liệu ở đây (ví dụ: lưu database hoặc gửi email)
                TempData["Success"] = "Cảm ơn bạn đã gửi thông điệp!";

                // Redirect để tránh gửi lại khi refresh
                return RedirectToAction("Contact");
            }

            // Nếu có lỗi validation, hiển thị lại form với thông tin cũ
            return View(model);
        }

        // GET: /Home/Privacy
        public IActionResult Privacy()
        {
            return View();
        }

        // Error page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel 
            { 
                RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier 
            });
        }
    }
}
