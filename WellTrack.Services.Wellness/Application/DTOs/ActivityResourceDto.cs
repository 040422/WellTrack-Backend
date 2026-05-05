using System;

namespace WellTrack.Services.Wellness.Application.DTOs
{
	public class ActivityResourceDto
	{
		public Guid Id { get; set; }
		public Guid ActivityID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string? Description { get; set; }
		public Guid UploadedBy { get; set; }
		public DateTime CreatedAt { get; set; }
	}

	public class CreateActivityResourceDto
	{
		public string Title { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string? Description { get; set; }
	}
}
