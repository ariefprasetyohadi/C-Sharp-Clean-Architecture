using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppStudentV2.Domain.Entities;
using WebAppStudentV2.ViewModels;
using WebAppStudentV2.Infrastructure.Persistence.Context;

namespace WebAppStudentV2.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // INDEX - LIST STUDENT + COURSE
        // =========================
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

        // =========================
        // DETAILS
        // =========================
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

        // =========================
        // CREATE (GET)
        // =========================
        public async Task<IActionResult> Create()
        {
            ViewBag.AllCourses = await _context.Courses.ToListAsync();
            return View(new StudentCourseVM());
        }

        // =========================
        // CREATE (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCourseVM vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllCourses = await _context.Courses.ToListAsync();
                return View(vm);
            }

            var student = new Student
            {
                Name = vm.Name,
                Email = vm.Email,
                Age = vm.Age
            };

            foreach (var courseId in vm.SelectedCourseIds)
            {
                student.StudentCourses.Add(new StudentCourse
                {
                    CourseId = courseId
                });
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EDIT (GET)
        // =========================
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

            ViewBag.AllCourses = await _context.Courses.ToListAsync();
            return View(vm);
        }

        // =========================
        // EDIT (POST) 🔥 PIVOT UPDATE
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentCourseVM vm)
        {
            if (id != vm.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.AllCourses = await _context.Courses.ToListAsync();
                return View(vm);
            }

            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            student.Name = vm.Name;
            student.Email = vm.Email;
            student.Age = vm.Age;

            // 🔥 CLEAR OLD RELATION
            student.StudentCourses.Clear();

            // 🔥 INSERT NEW RELATION
            foreach (var courseId in vm.SelectedCourseIds)
            {
                student.StudentCourses.Add(new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = courseId
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DELETE (GET)
        // =========================
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // =========================
        // DELETE (POST)
        // =========================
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
