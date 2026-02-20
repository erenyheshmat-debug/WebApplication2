using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Authorize]
    public class VaccinesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VaccinesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض التطعيمات
        public IActionResult Index()
        {
            var vaccines = _context.Vaccines.ToList();
            return View(vaccines);
        }

        // صفحة اضافة تطعيم
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(VaccinesModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Vaccines.Add(model);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // QR Scan
        public IActionResult ScanQR()
        {
            return View();
        }

        // حذف
        public IActionResult Delete(int id)
        {
            var vaccine = _context.Vaccines.Find(id);

            if (vaccine != null)
            {
                _context.Vaccines.Remove(vaccine);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var vaccine = _context.Vaccines.Find(id);

            if (vaccine == null)
                return NotFound();

            return View(vaccine);
        }
        [HttpPost]
        public IActionResult Edit(VaccinesModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Vaccines.Update(model);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }


    }
}
