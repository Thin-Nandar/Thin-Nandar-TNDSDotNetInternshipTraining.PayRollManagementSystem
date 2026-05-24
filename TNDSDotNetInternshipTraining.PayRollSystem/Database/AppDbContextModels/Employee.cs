using System; 

namespace TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels
{
    public class Employee
    {
        
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = null!;
        public string Department { get; set; } = null!;
        public decimal BasicSalary { get; set; }

        public string Position { get; set; } = null!;
        public DateTime HireDate { get; set; }
    }


}


