namespace WellTrack.Services.Engagement.Application.ExternalDTOs
{
	/// <summary>
	/// Minimal models that mirror the Wellness service (port 5002) API response shapes.
	/// Only the fields we actually use for engagement calculation are mapped.
	/// </summary>

	internal class ExternalApiResponse<T>
	{
		public bool Succeeded { get; set; }
		public T? Data { get; set; }
	}

	internal class SessionResponse
	{
		public Guid Id { get; set; }
		public Guid ProgramID { get; set; }

		/// <summary>Matches Wellness SessionStatus: "Scheduled","InProgress","Completed","Cancelled"</summary>
		public string Status { get; set; } = string.Empty;

		public DateTime Date { get; set; }
	}

	internal class AttendanceResponse
	{
		public Guid EmployeeID { get; set; }
		public bool IsPresent { get; set; }
		public DateTime? JoinTime { get; set; }
		public DateTime? LeaveTime { get; set; }
	}

	internal class ActivityResponse
	{
		public Guid Id { get; set; }
		public Guid ProgramID { get; set; }
		public string Status { get; set; } = string.Empty;
	}
}
