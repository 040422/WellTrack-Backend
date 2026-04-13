using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Services.Wellness.Application.DTOs
{
	public class CreateSessionDto
	{
		public string Title { get; set; } = string.Empty;
		public Guid ProgramID { get; set; }
		public DateTime Date { get; set; }
		public int Duration { get; set; }
		public string Location { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public int MaxParticipants { get; set; } = 30;
	}
}
