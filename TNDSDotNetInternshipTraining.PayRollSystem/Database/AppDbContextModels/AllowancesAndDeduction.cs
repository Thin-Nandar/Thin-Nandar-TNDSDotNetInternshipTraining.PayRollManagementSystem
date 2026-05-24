using System; 
namespace TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels
{
    public class AllowancesAndDeduction
    {
        public int AdjustmentId { get; set; }
        public int EmployeeId { get; set; }
        public string PayrollMonth { get; set; }
        public decimal AllowanceAmount { get; set; }
        public decimal DeductionAmount { get; set; }
    
}
}
