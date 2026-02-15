using Microsoft.AspNetCore.Mvc;
using Student_Management_System_UI.Models.Department;
using Student_Management_System_UI.Services;

namespace Student_Management_System_UI.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        // GET: Departments
        public async Task<IActionResult> Index()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            return View(departments);
        }

        // GET: Departments/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
                return NotFound();

            return View(department);
        }

        // GET: Departments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Departments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddDepartmentDto departmentDto)
        {
            if (!ModelState.IsValid)
                return View(departmentDto);

            var createdDepartment = await _departmentService.AddDepartmentAsync(departmentDto);
            return RedirectToAction(nameof(Index));
        }

        // GET: Departments/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
                return NotFound();

            var updateDto = new UpdateDepartmentDto
            {
                DeptName = department.DeptName?.ToString(),
                DeptHeadName = department.DeptHeadName?.ToString()
            };

            return View(updateDto);
        }

        // POST: Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateDepartmentDto departmentDto)
        {
            if (!ModelState.IsValid)
                return View(departmentDto);

            var updatedDepartment = await _departmentService.UpdateDepartmentAsync(id, departmentDto);
            if (updatedDepartment == null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // GET: Departments/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
                return NotFound();

            return View(department); // Show confirmation page
        }

        // POST: Departments/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var deletedDepartment = await _departmentService.DeleteDepartmentAsync(id);
            if (deletedDepartment == null)
                return NotFound();

            return RedirectToAction(nameof(Index)); // Navigate back to Index
        }

    }
}
