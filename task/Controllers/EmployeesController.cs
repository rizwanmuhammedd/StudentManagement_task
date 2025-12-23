using Microsoft.AspNetCore.Mvc;
using YourProject.Data;
using YourProject.Models;

namespace YourProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 Add new Employee
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return Ok(employee);
        }

        // 🔹 Fetch all employees
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(_context.Employees.ToList());
        }

        // 🔹 Fetch employee by Id
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // 🔹 Update employee
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            var existing = _context.Employees.Find(id);
            if (existing == null)
                return NotFound();

            existing.Name = employee.Name;
            existing.Salary = employee.Salary;
            existing.JoiningDate = employee.JoiningDate;

            _context.SaveChanges();
            return Ok(existing);
        }

        // 🔹 Delete employee
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
                return NotFound();

            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return Ok("Employee Deleted");
        }

        // 🔹 Filter employees by Salary
        [HttpGet("salary/{amount}")]
        public IActionResult FilterBySalary(decimal amount)
        {
            var employees = _context.Employees
                                    .Where(e => e.Salary >= amount)
                                    .ToList();

            return Ok(employees);
        }
    }
}
