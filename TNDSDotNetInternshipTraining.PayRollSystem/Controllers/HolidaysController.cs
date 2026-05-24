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
    public class HolidaysController : ControllerBase
    {
        private readonly AppDbContext _db = new AppDbContext();

        
        [HttpGet]
        public IActionResult GetHolidays()
        {
            
            List<Holiday> holidays = _db.Holidays.ToList();
            return Ok(holidays);
        }

        [HttpGet("{id}")]
        public IActionResult GetHoliday(int id)
        {
            Holiday holiday = _db.Holidays.Where(h => h.HolidayId == id).FirstOrDefault();
            if (holiday is null)
            {
                return NotFound("Holiday not found");
            }
            return Ok(holiday);
        }

        
        [HttpPost]
        public IActionResult CreateHoliday(HolidayCreateRequestModel request)
        {
            
            bool isDuplicate = _db.Holidays.Any(h => h.HolidayDate == request.HolidayDate);
            if (isDuplicate)
            {
                return BadRequest("This holiday date already exists.");
            }

            Holiday holiday = new Holiday()
            {
                HolidayDate = request.HolidayDate,
                HolidayName = request.HolidayName
            };

            _db.Holidays.Add(holiday);
            int result = _db.SaveChanges();

            return StatusCode(201, new HolidayCreateResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Holiday created successfully" : "Failed to create holiday"
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateHoliday(int id, HolidayUpdateRequestModel request)
        {
            Holiday hol = _db.Holidays.Where(h => h.HolidayId == id).FirstOrDefault();
            if (hol is null)
            {
                return NotFound("Holiday not found");
            }

            hol.HolidayDate = request.HolidayDate;
            hol.HolidayName = request.HolidayName;

            int result = _db.SaveChanges();
            return StatusCode(200, new HolidayUpdateResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Holiday updated successfully" : "Failed to update holiday",
                Holiday = new HolidayModel
                {
                    HolidayId = hol.HolidayId,
                    HolidayDate = hol.HolidayDate,
                    HolidayName = hol.HolidayName
                }
            });
        }

        // 5. DELETE: api/Holidays/{id} (ရုံးပိတ်ရက် ဖျက်ခြင်း)
        [HttpDelete("{id}")]
        public IActionResult DeleteHoliday(int id)
        {
            Holiday hol = _db.Holidays.Where(h => h.HolidayId == id).FirstOrDefault();
            if (hol is null)
            {
                return NotFound("Holiday not found");
            }

            _db.Holidays.Remove(hol);
            int result = _db.SaveChanges();

            return StatusCode(200, new HolidayDeleteResponseModel
            {
                isSuccess = result > 0,
                Message = result > 0 ? "Holiday deleted successfully" : "Failed to delete holiday"
            });
        }
    }
}