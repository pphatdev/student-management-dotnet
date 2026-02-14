using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Data.Entities;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchTerm)
        {
            var query = _context.Students
                .Where(s => s.IsActive);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(s =>
                    s.FirstName.ToLower().Contains(searchTerm) ||
                    s.LastName.ToLower().Contains(searchTerm) ||
                    s.StudentCode.ToLower().Contains(searchTerm) ||
                    (s.Email != null && s.Email.ToLower().Contains(searchTerm)));
            }

            var students = await query.OrderBy(s => s.FirstName).ToListAsync();
            var viewModels = students.Select(StudentMapper.ToViewModel).ToList();

            ViewBag.SearchTerm = searchTerm;
            return View(viewModels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            var viewModel = StudentMapper.ToViewModel(student);
            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View(new Models.Student());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Models.Student student)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var entity = StudentMapper.ToEntity(student);

                    _context.Students.Add(entity);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Student {student.FirstName} {student.LastName} has been created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating student: {ex.Message}");
                }
            }
            return View(student);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            var viewModel = StudentMapper.ToViewModel(student);
            return View("Create", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Models.Student student)
        {
            if (id != student.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existingStudent = await _context.Students.FindAsync(id);
                    if (existingStudent == null)
                        return NotFound();

                    StudentMapper.UpdateEntity(existingStudent, student);

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Student {student.FirstName} {student.LastName} has been updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await StudentExists(id))
                        return NotFound();
                    throw;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating student: {ex.Message}");
                }
            }
            return View("Create", student);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            var viewModel = StudentMapper.ToViewModel(student);
            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                var studentName = $"{student.FirstName} {student.LastName}";
                
                // Soft delete - just mark as inactive
                student.IsActive = false;
                student.UpdatedAt = TimeZoneHelper.GetPhnomPenhTime();
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Student {studentName} has been deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> StudentExists(int id)
        {
            return await _context.Students.AnyAsync(e => e.StudentID == id);
        }
    }
}
