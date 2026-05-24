using System; 
namespace TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; }
        public int TotalWorkingDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
    }
}
