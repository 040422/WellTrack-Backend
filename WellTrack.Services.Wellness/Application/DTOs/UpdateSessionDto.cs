using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Services.Wellness.Application.DTOs
{
	public class UpdateSessionDto
	{
		public string Title { get; set; } = string.Empty;
		public DateTime Date { get; set; }
		public int Duration { get; set; }
		public string Location { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
	}
}
