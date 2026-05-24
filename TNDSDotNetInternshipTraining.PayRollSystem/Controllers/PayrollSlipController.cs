using System;                                    
using System.Collections.Generic;                 
using System.Linq;                                
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels;
using TNDSDotNetInternshipTraining.PayRollSystem.Models;

namespace TNDSDotNetInternshipTraining.PayRollSystem.Controllers
{ 
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollSlipController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();

        
        [HttpGet]
        public IActionResult GetPayrollSlips()
        {
            List<PayrollSlip> slips = _db.PayrollSlips.ToList();
            return Ok(slips);
        }

        [HttpGet("{id}")]
        public IActionResult GetPayrollSlip(int id)
        {
            PayrollSlip slip = _db.PayrollSlips.Where(p => p.PayrollId == id).FirstOrDefault();
            if (slip is null)
            {
                return NotFound("Payroll slip not found.");
            }
            return Ok(slip);
        }

        
        [HttpPost]
        public IActionResult CreatePayrollSlip(PayrollCreateRequestModel request)
        {
            bool isDuplicate = _db.PayrollSlips.Any(p => p.EmployeeId == request.EmployeeId && p.PayrollMonth == request.PayrollMonth);
            if (isDuplicate)
            {
                return BadRequest("Payroll for this employee in this month has already been calculated.");
            }

            
            var employee = _db.Employees.Where(e => e.EmployeeId == request.EmployeeId).FirstOrDefault();
            if (employee is null) return NotFound("Employee not found.");

            var attendance = _db.Attendances.Where(a => a.EmployeeId == request.EmployeeId && a.PayrollMonth == request.PayrollMonth).FirstOrDefault();
            if (attendance is null) return BadRequest("Attendance record not found for this month. Please submit attendance first.");

            var adjustment = _db.AllowancesAndDeductions.Where(r => r.EmployeeId == request.EmployeeId && r.PayrollMonth == request.PayrollMonth).FirstOrDefault();
            decimal allowance = adjustment != null ? adjustment.AllowanceAmount : 0;
            decimal deduction = adjustment != null ? adjustment.DeductionAmount : 0;

            decimal basicSalary = employee.BasicSalary;
            int totalWorkingDays = attendance.TotalWorkingDays;
            int presentDays = attendance.PresentDays;

            
            decimal earnedSalary = totalWorkingDays > 0 ? (basicSalary / totalWorkingDays) * presentDays : 0;

            
            decimal netSalary = earnedSalary + allowance - deduction;

            
            PayrollSlip slip = new PayrollSlip()
            {
                EmployeeId = request.EmployeeId,
                PayrollMonth = request.PayrollMonth,
                BasicSalary = basicSalary,
                TotalWorkingDays = totalWorkingDays,
                PresentDays = presentDays,
                AbsentDays = attendance.AbsentDays,
                AllowanceAmount = allowance,
                DeductionAmount = deduction,
                NetSalary = Math.Round(netSalary, 2), 
                PaymentDate = DateTime.Now
            };

            _db.PayrollSlips.Add(slip);
            int result = _db.SaveChanges();

            return StatusCode(201, new PayrollCreateResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Payroll calculated and slip generated successfully." : "Failed to generate payroll slip.",
                CalculatedNetSalary = slip.NetSalary
            });
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeletePayrollSlip(int id)
        {
            PayrollSlip slip = _db.PayrollSlips.Where(p => p.PayrollId == id).FirstOrDefault();
            if (slip is null)
            {
                return NotFound("Payroll slip not found.");
            }

            _db.PayrollSlips.Remove(slip);
            int result = _db.SaveChanges();

            return StatusCode(200, new PayrollDeleteResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Payroll slip deleted successfully." : "Failed to delete payroll slip."
            });
        }
    }
}