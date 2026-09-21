using EmployeeDep.Models;
using EmployeeDep.UnitOfWork;
using EmployeeDep.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDep.Controllers
{
    // [Authorize] replaces the old manual "check Session for a username"
    // guard from last lab - now backed by the real Identity auth cookie.
    [Authorize]
    public class EmployeeController : Controller
    {
        // Depends on the IUnitOfWork abstraction only (Dependency Inversion
        // Principle) - it has no idea AppDbContext, EF Core, or repositories
        // even exist. ASP.NET Core's DI container injects a concrete
        // UnitOfWork instance because of the registration in Program.cs.
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private const string SearchCookieKey = "EmployeeSearch";
        private const string PageSizeCookieKey = "PageSize";

        // Part 6: search box (by Employee Name) whose text survives a page refresh
        // via a Cookie. Bonus #6: page size (5/10/20) is also remembered in a Cookie.
        public async Task<IActionResult> Index(string? search, int? pageSize, int page = 1)
        {
            // --- Search text ---
            if (search != null)
            {
                Response.Cookies.Append(
                    SearchCookieKey,
                    search,
                    new CookieOptions { Expires = DateTimeOffset.Now.AddDays(7) });
            }
            else
            {
                search = Request.Cookies[SearchCookieKey];
            }

            // --- Page size ---
            if (pageSize.HasValue)
            {
                Response.Cookies.Append(
                    PageSizeCookieKey,
                    pageSize.Value.ToString(),
                    new CookieOptions { Expires = DateTimeOffset.Now.AddDays(30) });
            }
            else if (int.TryParse(Request.Cookies[PageSizeCookieKey], out var savedPageSize))
            {
                pageSize = savedPageSize;
            }
            else
            {
                pageSize = 10;
            }

            if (page < 1) page = 1;

            var (employees, totalCount) = await _unitOfWork.Employees.SearchAsync(search, page, pageSize.Value);

            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize.Value);

            var vm = new EmployeeIndexViewModel
            {
                Employees = employees.Select(e => new EmployeeWithDepartmentViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Age = e.Age,
                    Salary = e.Salary,
                    JobTitle = e.JobTitle,
                    DepartmentName = e.Department.Name
                }).ToList(),
                Search = search,
                PageSize = pageSize.Value,
                Page = page,
                TotalPages = totalPages
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> AddEmployee()
        {
            var vm = new EmployeeViewModel
            {
                Departments = await GetDepartmentOptionsAsync()
            };

            return View("AddEmployee", vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(EmployeeViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Departments = await GetDepartmentOptionsAsync();
                return View("AddEmployee", viewModel);
            }

            var employeeExists = await _unitOfWork.Employees.ExistsInDepartmentAsync(
                viewModel.Name, viewModel.DepartmentId);

            if (employeeExists)
            {
                ModelState.AddModelError(
                    "Name",
                    "An employee with the same name already exists in this department.");

                viewModel.Departments = await GetDepartmentOptionsAsync();
                return View("AddEmployee", viewModel);
            }

            var employee = new Employee
            {
                Name = viewModel.Name,
                Age = viewModel.Age,
                Salary = viewModel.Salary,
                JobTitle = viewModel.JobTitle,
                DepartmentId = viewModel.DepartmentId
            };

            await _unitOfWork.Employees.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditEmployee(int id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            var vm = new EmployeeViewModel
            {
                Name = employee.Name,
                Age = employee.Age,
                Salary = employee.Salary,
                JobTitle = employee.JobTitle,
                DepartmentId = employee.DepartmentId,
                Departments = await GetDepartmentOptionsAsync(employee.DepartmentId)
            };

            return View("EditEmployee", vm);
        }

        [HttpPost]
        public async Task<IActionResult> EditEmployee(int id, EmployeeViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.Departments = await GetDepartmentOptionsAsync(viewModel.DepartmentId);
                return View("EditEmployee", viewModel);
            }

            var employee = await _unitOfWork.Employees.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            var employeeExists = await _unitOfWork.Employees.ExistsInDepartmentAsync(
                viewModel.Name, viewModel.DepartmentId, excludeId: id);

            if (employeeExists)
            {
                ModelState.AddModelError(
                    "Name",
                    "An employee with the same name already exists in this department.");

                viewModel.Departments = await GetDepartmentOptionsAsync(viewModel.DepartmentId);
                return View("EditEmployee", viewModel);
            }

            employee.Name = viewModel.Name;
            employee.Age = viewModel.Age;
            employee.Salary = viewModel.Salary;
            employee.JobTitle = viewModel.JobTitle;
            employee.DepartmentId = viewModel.DepartmentId;

            _unitOfWork.Employees.Update(employee);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _unitOfWork.Employees.GetByIdAsync(id);

            if (employee == null)
                return NotFound();

            _unitOfWork.Employees.Remove(employee);
            await _unitOfWork.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetDepartmentOptionsAsync(int? selectedId = null)
        {
            var departments = await _unitOfWork.Departments.GetAllAsync();

            return departments.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name,
                Selected = selectedId.HasValue && d.Id == selectedId.Value
            }).ToList();
        }
    }
}
