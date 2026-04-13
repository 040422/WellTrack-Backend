using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Entities;

namespace WellTrack.Services.Wellness.Domain.Entities
{
	public class SessionResource : AuditableEntity
	{
		public Guid SessionID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty; // PDF, Video, Audio, Link
		public string Url { get; set; } = string.Empty;
		public string? Description { get; set; }
		public Guid UploadedBy { get; set; }
	}
}
