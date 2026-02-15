using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Student_Management_System_UI.Models.Student;
using Student_Management_System_UI.Services;

namespace Student_Management_System_UI.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentsService _studentsService;

        private readonly IDepartmentService _departmentService;

        public StudentsController(IStudentsService studentsService, IDepartmentService departmentService)
        {
            _studentsService = studentsService;
            _departmentService = departmentService;
        }


        // GET: Students
        // GET: Students
        public async Task<IActionResult> Index(Guid? departmentId)
        {
            List<StudentDto> students;

            // Get students filtered by department if selected
            if (departmentId.HasValue)
            {
                students = await _studentsService.GetStudentsByDepartmentIdAsync(departmentId.Value);
            }
            else
            {
                students = await _studentsService.GetAllAsync();
            }

            // Populate departments for dropdown
            var departments = await _departmentService.GetAllDepartmentsAsync();
            ViewBag.Departments = departments.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.DeptName
            }).ToList();

            ViewBag.SelectedDepartmentId = departmentId;

            return View(students);
        }


        // GET: Students/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var student = await _studentsService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // GET: Students/Create
        public async Task<IActionResult> Create()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            ViewBag.Departments = new SelectList(departments, "Id", "DeptName"); // Correct property names
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddStudentDto studentDto)
        {
            if (! ModelState.IsValid)
            {
                var departments = await _departmentService.GetAllDepartmentsAsync();
                ViewBag.Departments = new SelectList(departments, "Id", "DeptName");
                return View(studentDto);
            }

            await _studentsService.AddStudentAsync(studentDto);
            return RedirectToAction(nameof(Index));
        }

        // GET: Students/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var student = await _studentsService.GetStudentByIdAsync(id);
            if (student == null)
                return NotFound();

            var updateDto = new UpdateStudentDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                ContactNo = student.ContactNo,
                Email = student.Email,
                DepartmentId = student.DepartmentId
            };

            var departments = await _departmentService.GetAllDepartmentsAsync();
            ViewBag.Departments = new SelectList(departments, "Id", "DeptName", student.DepartmentId); // selected value

            return View(updateDto);
        }

        // POST: Students/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateStudentDto studentDto)
        {
            if (id != studentDto.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                var departments = await _departmentService.GetAllDepartmentsAsync();
                ViewBag.Departments = new SelectList(departments, "Id", "DeptName", studentDto.DepartmentId);
                return View(studentDto);
            }

            await _studentsService.UpdateStudentAsync(id, studentDto);
            return RedirectToAction(nameof(Index));
        }


        // GET: Students/Delete/{id}
        public async Task<IActionResult> Delete(Guid id)
        {
            var student = await _studentsService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // POST: Students/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _studentsService.RemoveStudentByIdAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
