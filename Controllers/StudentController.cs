using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppStudentV2.Application.Common.Interfaces;
using WebAppStudentV2.Domain.Entities;
using WebAppStudentV2.ViewModels;

namespace WebAppStudentV2.Web.Controllers
{
    public class StudentController : Controller
    {
        private readonly IApplicationDbContext _context;

        public StudentController(IApplicationDbContext context)
        {
            _context = context;
        }

        // =======================
        // INDEX
        // =======================
        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .Select(s => new StudentCourseVM
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Age = s.Age,
                    CourseNames = s.StudentCourses
                        .Select(sc => sc.Course.CourseName)
                        .ToList()
                })
                .ToListAsync();

            return View(students);
        }

        // =======================
        // DETAILS
        // =======================
        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .Where(s => s.Id == id)
                .Select(s => new StudentCourseVM
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Age = s.Age,
                    CourseNames = s.StudentCourses
                        .Select(sc => sc.Course.CourseName)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (student == null)
                return NotFound();

            return View(student);
        }

        // =======================
        // CREATE (GET)
        // =======================
        public IActionResult Create()
        {
            ViewBag.AllCourses = _context.Courses.ToList();
            return View(new StudentCourseVM());
        }

        // =======================
        // CREATE (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCourseVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllCourses = _context.Courses.ToList();
                return View(model);
            }

            var student = new Student
            {
                Name = model.Name,
                Email = model.Email,
                Age = model.Age,
                StudentCourses = model.SelectedCourseIds
                    .Select(id => new StudentCourse
                    {
                        CourseId = id
                    })
                    .ToList()
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =======================
        // EDIT (GET)
        // =======================
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            var vm = new StudentCourseVM
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                SelectedCourseIds = student.StudentCourses
                    .Select(sc => sc.CourseId)
                    .ToList()
            };

            ViewBag.AllCourses = _context.Courses.ToList();
            return View(vm);
        }

        // =======================
        // EDIT (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentCourseVM model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewBag.AllCourses = _context.Courses.ToList();
                return View(model);
            }

            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            student.Name = model.Name;
            student.Email = model.Email;
            student.Age = model.Age;

            // reset relasi
            student.StudentCourses.Clear();
            student.StudentCourses = model.SelectedCourseIds
                .Select(cid => new StudentCourse
                {
                    StudentId = id,
                    CourseId = cid
                })
                .ToList();

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =======================
        // DELETE (GET)
        // =======================
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        // =======================
        // DELETE (POST)
        // =======================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
