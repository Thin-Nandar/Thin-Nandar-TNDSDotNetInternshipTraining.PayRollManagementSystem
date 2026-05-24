using System; 
namespace TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels
{
    public class PayrollSlip
    {
        public int PayrollId { get; set; }
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; }
        public decimal BasicSalary { get; set; }
        public int TotalWorkingDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public decimal AllowanceAmount { get; set; }
        public decimal DeductionAmount { get; set; }
        public decimal NetSalary { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
