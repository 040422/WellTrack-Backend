using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Modules.Wellness.Application.DTOs
{
	public class SessionResourceDto
	{
		public Guid Id { get; set; }
		public Guid SessionID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string? Description { get; set; }
		public Guid UploadedBy { get; set; }
		public DateTime CreatedAt { get; set; }
	}
	public class CreateSessionResourceDto
	{
		public string Title { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string? Description { get; set; }
	}
}
