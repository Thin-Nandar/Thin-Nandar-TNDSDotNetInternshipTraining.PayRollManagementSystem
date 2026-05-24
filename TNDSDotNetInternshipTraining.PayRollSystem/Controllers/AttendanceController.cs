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
    public class AttendanceController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();

        
        [HttpGet]
        public IActionResult GetAttendances()
        {
            List<Attendance> attendances = _db.Attendances.ToList();
            return Ok(attendances);
        }
        [HttpGet("{id}")]
        public IActionResult GetAttendance(int id)
        {
            Attendance attendance = _db.Attendances.Where(a => a.AttendanceId == id).FirstOrDefault();
            if (attendance is null)
            {
                return NotFound("Attendance record not found");
            }
            return Ok(attendance);
        }

        [HttpPost]
        public IActionResult CreateAttendance(AttendanceCreateRequestModel request)
        {
            bool isDuplicate = _db.Attendances.Any(a => a.EmployeeId == request.EmployeeId && a.PayrollMonth == request.PayrollMonth);
            if (isDuplicate)
            {
                return BadRequest("Attendance for this employee in this month already exists.");
            }

            int totalWorkingDays = CalculateWorkingDays(request.PayrollMonth);

            Attendance attendance = new Attendance()
            {
                EmployeeId = request.EmployeeId,
                PayrollMonth = request.PayrollMonth,
                TotalWorkingDays = totalWorkingDays, 
                PresentDays = request.PresentDays,
                AbsentDays = request.AbsentDays
            };

            _db.Attendances.Add(attendance);
            int result = _db.SaveChanges();

            return StatusCode(201, new AttendanceCreateResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Attendance created and calculated successfully" : "Failed to create attendance",
                CalculatedWorkingDays = totalWorkingDays
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAttendance(int id, AttendanceUpdateRequestModel request)
        {
            Attendance att = _db.Attendances.Where(a => a.AttendanceId == id).FirstOrDefault();
            if (att is null)
            {
                return NotFound("Attendance record not found");
            }

            
            int totalWorkingDays = CalculateWorkingDays(request.PayrollMonth);

            att.EmployeeId = request.EmployeeId;
            att.PayrollMonth = request.PayrollMonth;
            att.TotalWorkingDays = totalWorkingDays;
            att.PresentDays = request.PresentDays;
            att.AbsentDays = request.AbsentDays;

            int result = _db.SaveChanges();
            return StatusCode(200, new AttendanceUpdateResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Attendance updated successfully" : "Failed to update attendance",
                Attendance = new AttendanceModel
                {
                    AttendanceId = att.AttendanceId,
                    EmployeeId = att.EmployeeId,
                    PayrollMonth = att.PayrollMonth,
                    TotalWorkingDays = att.TotalWorkingDays,
                    PresentDays = att.PresentDays,
                    AbsentDays = att.AbsentDays
                }
            });
        }

        
        [HttpDelete("{id}")]
        public IActionResult DeleteAttendance(int id)
        {
            Attendance att = _db.Attendances.Where(a => a.AttendanceId == id).FirstOrDefault();
            if (att is null)
            {
                return NotFound("Attendance record not found");
            }

            _db.Attendances.Remove(att);
            int result = _db.SaveChanges();

            return StatusCode(200, new AttendanceDeleteResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Attendance deleted successfully" : "Failed to delete attendance"
            });
        }

        private int CalculateWorkingDays(string payrollMonth)
        {
            var parsedDate = DateTime.ParseExact(payrollMonth, "yyyy-MM", null);
            int year = parsedDate.Year;
            int month = parsedDate.Month;

            int daysInMonth = DateTime.DaysInMonth(year, month);
            int workingDays = 0;

            var holidays = _db.Holidays
                .Where(h => h.HolidayDate.Year == year && h.HolidayDate.Month == month)
                .Select(h => h.HolidayDate.Date)
                .ToHashSet();

            for (int day = 1; day <= daysInMonth; day++)
            {
                var currentDate = new DateTime(year, month, day);

                bool isWeekend = currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday;
                bool isHoliday = holidays.Contains(currentDate.Date);

                if (!isWeekend && !isHoliday)
                {
                    workingDays++;
                }
            }

            return workingDays;
        }
    }
}