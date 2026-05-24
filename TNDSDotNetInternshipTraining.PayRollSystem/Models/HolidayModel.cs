using System;
namespace TNDSDotNetInternshipTraining.PayRollSystem.Models
{
	
	public class HolidayCreateRequestModel
	{
		public DateTime HolidayDate { get; set; }
		public string HolidayName { get; set; } = null!;
	}

	
	public class HolidayCreateResponseModel
	{
		public bool isSuccess { get; set; }
		public string Message { get; set; } = null!;
	}

	
	public class HolidayUpdateRequestModel
	{
		public int HolidayId { get; set; }
		public DateTime HolidayDate { get; set; }
		public string HolidayName { get; set; } = null!;
	}

	
	public class HolidayUpdateResponseModel
	{
		public bool isSuccess { get; set; }
		public string Message { get; set; } = null!;
		public HolidayModel Holiday { get; set; } = null!;
	}

	
	public class HolidayModel
	{
		public int HolidayId { get; set; }
		public DateTime HolidayDate { get; set; }
		public string HolidayName { get; set; } = null!;
	}

	
	public class HolidayDeleteResponseModel
	{
		public bool isSuccess { get; set; }
		public string Message { get; set; } = null!;
	}
}