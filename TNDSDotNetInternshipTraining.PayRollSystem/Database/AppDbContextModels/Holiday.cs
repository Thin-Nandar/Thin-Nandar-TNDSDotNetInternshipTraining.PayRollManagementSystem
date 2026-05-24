using System;
namespace TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels
{
    public class Holiday
    {
        public int HolidayId { get; set; }
        public DateTime HolidayDate { get; set; }
        public string Description { get; set; } = null!;

        public string HolidayName { get; set; } = null!;
    }
}
