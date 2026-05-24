
using System;
namespace TNDSDotNetInternshipTraining.PayRollSystem.Models
{
	
	public class AllowanceAndDeductionCreateRequestModel
	{
		public int EmployeeId { get; set; }
		public string PayrollMonth { get; set; } = null!; 
		public decimal AllowanceAmount { get; set; }
		public decimal DeductionAmount { get; set; }
		public string? Description { get; set; }
	}

	
	public class AllowanceAndDeductionCreateResponseModel
	{
		public bool isSuccess { get; set; }
		public string Message { get; set; } = null!;
	}

	
	public class AllowanceAndDeductionUpdateRequestModel
	{
		public int AdjustmentId { get; set; } 
		public int EmployeeId { get; set; }
		public string PayrollMonth { get; set; } = null!;
		public decimal AllowanceAmount { get; set; }
		public decimal DeductionAmount { get; set; }
		public string? Description { get; set; }
	}

	
	public class AllowanceAndDeductionUpdateResponseModel
	{
		public bool isSuccess { get; set; }
		public string Message { get; set; } = null!;
		public AllowanceAndDeductionModel AllowanceAndDeduction { get; set; } = null!;
	}

	
	public class AllowanceAndDeductionModel
	{
		public int AdjustmentId { get; set; }
		public int EmployeeId { get; set; }
		public string PayrollMonth { get; set; } = null!;
		public decimal AllowanceAmount { get; set; }
		public decimal DeductionAmount { get; set; }
		public string? Description { get; set; }
	}

	
	public class AllowanceAndDeductionDeleteResponseModel
	{
		public bool isSuccess { get; set; }
		public string Message { get; set; } = null!;
	}
}