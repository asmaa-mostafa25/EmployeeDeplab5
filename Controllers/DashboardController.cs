using EmployeeDep.UnitOfWork;
using EmployeeDep.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDep.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            // Part 8: retrieve all statistics asynchronously.
            var totalEmployeesTask = _unitOfWork.Employees.CountAsync();
            var totalDepartmentsTask = _unitOfWork.Departments.CountAsync();

            await Task.WhenAll(totalEmployeesTask, totalDepartmentsTask);

            var vm = new DashboardViewModel
            {
                TotalEmployees = await totalEmployeesTask,
                TotalDepartments = await totalDepartmentsTask
            };

            if (vm.TotalEmployees > 0)
            {
                vm.AverageSalary = await _unitOfWork.Employees.AverageSalaryAsync();
                vm.HighestSalary = await _unitOfWork.Employees.MaxSalaryAsync();
                vm.LowestSalary = await _unitOfWork.Employees.MinSalaryAsync();
            }

            return View(vm);
        }
    }
}
