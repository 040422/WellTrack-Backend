using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Enum;

namespace WellTrack.Services.Wellness.Application.DTOs
{
	public class ActivityDto
	{
		public Guid Id { get; set; }
		public Guid ProgramID { get; set; }
		public string ProgramName { get; set; } = string.Empty;
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Type { get; set; } = string.Empty;
		public DateTime Date { get; set; }
		public int Duration { get; set; }
		public StatusType Status { get; set; } = StatusType.Active;
		public Guid? AssignedCoachID { get; set; }
		public string? AssignedCoachName { get; set; }
		public Guid? SessionID { get; set; }
		public string? SessionTitle { get; set; }

		public DateTime CreatedAt { get; set; }
	}
}
