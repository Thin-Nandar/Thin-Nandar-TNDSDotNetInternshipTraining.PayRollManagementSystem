using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels;
using TNDSDotNetInternshipTraining.PayRollSystem.Models;


using TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels;
using TNDSDotNetInternshipTraining.PayRollSystem.Models;

namespace TNDSDotNetInternshipTraining.PayRollSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();

        
        [HttpGet]
        public IActionResult GetEmployees()
        {
            
            List<Employee> employees = _db.Employees.ToList();
            return Ok(employees);
        }

        
        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            Employee employee = _db.Employees.Where(e => e.EmployeeId == id).FirstOrDefault();
            if (employee is null)
            {
                return NotFound("Employee not found");
            }
            return Ok(employee);
        }

        
        [HttpPost]
        public IActionResult CreateEmployee(EmployeeCreateRequestModel request)
        {
            Employee employee = new Employee()
            {
                FullName = request.FullName,
                Position = request.Position,
                BasicSalary = request.BasicSalary,
                HireDate = request.HireDate == default ? DateTime.Now : request.HireDate
            };

            _db.Employees.Add(employee);
            int result = _db.SaveChanges();

            return StatusCode(201, new EmployeeCreateResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Employee created successfully" : "Failed to create employee"
            });
        }

        
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, EmployeeUpdateRequestModel request)
        {
            Employee emp = _db.Employees.Where(e => e.EmployeeId == id).FirstOrDefault();
            if (emp is null)
            {
                return NotFound("Employee not found");
            }

            emp.FullName = request.FullName;
            emp.Position = request.Position;
            emp.BasicSalary = request.BasicSalary;
            emp.HireDate = request.HireDate;

            int result = _db.SaveChanges();
            return StatusCode(200, new EmployeeUpdateResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Employee updated successfully" : "Failed to update employee",
                Employee = new EmployeeModel
                {
                    EmployeeId = emp.EmployeeId,
                    FullName = emp.FullName,
                    Position = emp.Position,
                    BasicSalary = emp.BasicSalary,
                    HireDate = emp.HireDate
                }
            });
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            Employee emp = _db.Employees.Where(e => e.EmployeeId == id).FirstOrDefault();
            if (emp is null)
            {
                return NotFound("Employee not found");
            }

            _db.Employees.Remove(emp);
            int result = _db.SaveChanges();

            return StatusCode(200, new EmployeeDeleteResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Employee deleted successfully" : "Failed to delete employee"
            });
        }
    }
}