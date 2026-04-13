using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Services.Wellness.Application.DTOs
{
	public  class CreateActivityDto
	{
		public Guid ProgramID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public DateTime Date { get; set; }
		public int Duration { get; set; }
		public Guid? AssignedCoachID { get; set; }
		public string? AssignedCoachName { get; set; }
		public Guid? SessionID { get; set; }
		public string? SessionTitle { get; set; }
	}

	public class AssignCoachDto
	{
		public Guid? CoachID { get; set; }
		public string? CoachName { get; set; }
	}
}
