using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ChildController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChildController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // صفحة إضافة طفل
        // =========================

        public IActionResult Create()
        {
            return View();
        }

        // =========================
        // حفظ الطفل
        // =========================

        /*[HttpPost]
        public async Task<IActionResult> Create(ChildModel child)
        {
            if (!ModelState.IsValid)
                return View(child);

            // 👇 نجيب id ال parent اللي عامل login
            var parentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            child.ParentId = parentId;

            _context.Child.Add(child);
            await _context.SaveChangesAsync();*/
        [HttpPost]
        public async Task<IActionResult> Create(ChildModel child)
        {
            Console.WriteLine("وصل هنا");

            if (!ModelState.IsValid)
                return View(child);


            // 👇 توليد جدول التطعيمات تلقائي
            await GenerateChildVaccines(child);

            // 👇 تحويل لصفحة بروفايل الطفل
            return RedirectToAction("Profile", new { id = child.ChildId });
        }

        // =========================
        // توليد جدول التطعيمات
        // =========================

        private async Task GenerateChildVaccines(ChildModel child)
        {
            var vaccines = await _context.Vaccines.ToListAsync();

            foreach (var v in vaccines)
            {
                var schedule = new ChildVaccineScheduleModel
                {
                    ChildId = child.ChildId,
                    VaccineId = v.VaccineId
                };

                _context.ChildVaccineSchedule.Add(schedule);
            }

            await _context.SaveChangesAsync();
        }

        // =========================
        // صفحة بروفايل الطفل
        // =========================

        public IActionResult Profile(int id)
        {
            var child = _context.Child
                .Include(c => c.VaccineSchedules)
                .ThenInclude(v => v.Vaccine)
                .FirstOrDefault(c => c.ChildId == id);

            return View(child);
        }
    }
}
