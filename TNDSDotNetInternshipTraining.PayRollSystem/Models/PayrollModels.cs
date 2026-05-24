using System;
namespace TNDSDotNetInternshipTraining.PayRollSystem.Models
{
    
    public class PayrollCreateRequestModel
    {
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; } = null!; 
    }

    
    public class PayrollCreateResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
        public decimal CalculatedNetSalary { get; set; } 
    }

    
    public class PayrollUpdateRequestModel
    {
        public int PayrollId { get; set; }
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; } = null!;
    }

    
    public class PayrollUpdateResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
        public PayrollModel Payroll { get; set; } = null!;
    }

    
    public class PayrollModel
    {
        public int PayrollId { get; set; }
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; } = null!;
        public decimal BasicSalary { get; set; }
        public int TotalWorkingDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public decimal AllowanceAmount { get; set; }
        public decimal DeductionAmount { get; set; }
        public decimal NetSalary { get; set; } 
        public DateTime PaymentDate { get; set; }
    }

    
    public class PayrollDeleteResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
    }
}