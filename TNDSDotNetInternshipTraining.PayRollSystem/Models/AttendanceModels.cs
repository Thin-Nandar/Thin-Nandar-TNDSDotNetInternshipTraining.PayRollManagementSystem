using System;

namespace TNDSDotNetInternshipTraining.PayRollSystem.Models
{
    
    public class AttendanceCreateRequestModel
    {
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; } = null!;
        public int TotalWorkingDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
    }

   
    public class AttendanceCreateResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;

        public int CalculatedWorkingDays { get; set; } 
    }

    
    public class AttendanceUpdateRequestModel
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; } = null!;
        public int TotalWorkingDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
    }

    
    public class AttendanceUpdateResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
        public AttendanceModel? Attendance { get; set; }
    }

    
    public class AttendanceModel
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; } = null!;
        public int TotalWorkingDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
    }

    
    public class AttendanceDeleteResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
    }
}