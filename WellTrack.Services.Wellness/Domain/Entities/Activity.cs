using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Entities;
using WellTrack.SharedKernel.Enum;

namespace WellTrack.Services.Wellness.Domain.Entities
{
	public class Activity : AuditableEntity
	{
		public Guid ProgramID { get; set; }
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

		public programs? Program { get; set; }
	}
}
