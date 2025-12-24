using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppStudentV2.Application.Common.Interfaces;
using WebAppStudentV2.Domain.Entities;

namespace WebAppStudentV2.Web.Controllers
{
    public class CourseController : Controller
    {
        private readonly IApplicationDbContext _context;

        public CourseController(IApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // INDEX
        // =========================
        public IActionResult Index()
        {
            var courses = _context.Courses
                .Include(c => c.StudentCourses)
                .ThenInclude(sc => sc.Student)
                .OrderBy(c => c.CourseName)
                .ToList();

            return View(courses);
        }

        // =========================
        // DETAILS
        // =========================
        public IActionResult Details(int id)
        {
            var course = _context.Courses
                .Include(c => c.StudentCourses)
                .ThenInclude(sc => sc.Student)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // =========================
        // CREATE
        // =========================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course)
        {
            if (!ModelState.IsValid)
                return View(course);

            _context.Courses.Add(course);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EDIT
        // =========================
        public IActionResult Edit(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Course course)
        {
            if (id != course.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(course);

            _context.Courses.Update(course);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DELETE
        // =========================
        public IActionResult Delete(int id)
        {
            var course = _context.Courses
                .Include(c => c.StudentCourses)
                .ThenInclude(sc => sc.Student)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = _context.Courses
                .Include(c => c.StudentCourses)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound();

            if (course.StudentCourses.Any())
            {
                ModelState.AddModelError("", "Course masih digunakan oleh student.");
                return View(course);
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
