using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Services.Wellness.Application.DTOs
{
	public class CreateSessionResourceDto
	{
		public string Title { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string? Description { get; set; }
	}
}
