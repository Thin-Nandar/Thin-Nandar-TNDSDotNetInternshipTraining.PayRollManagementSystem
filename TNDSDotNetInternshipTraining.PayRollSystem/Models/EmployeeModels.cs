using System;
namespace TNDSDotNetInternshipTraining.PayRollSystem.Models
{
    public class EmployeeCreateRequestModel
    {
        public int Id { get; set; } 
        public string FullName { get; set; } = null!;
        public string Position { get; set; } = null!;
        public decimal BasicSalary { get; set; }
        public DateTime HireDate { get; set; }
    }

    public class EmployeeCreateResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
    }
    

    public class EmployeeUpdateRequestModel
    {
        public int Id { get; set; } 
        public string FullName { get; set; } = null!;
        public string Position { get; set; } = null!;
        public decimal BasicSalary { get; set; }
        public DateTime HireDate { get; set; }
    }
     
     
    public class EmployeeUpdateResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
        public EmployeeModel Employee { get; set; } = null!;
    }

    public class EmployeeModel
    {
        public int EmployeeId { get; set; } 
        public string FullName { get; set; } = null!;
        public string Position { get; set; } = null!;
        public decimal BasicSalary { get; set; }
        public DateTime HireDate { get; set; }
    }

    public class EmployeeDeleteResponseModel 
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
    }

    public class EmployeeListResponseModel
    {
        public bool isSuccess { get; set; }
        public string Message { get; set; } = null!;
        
    }
}
