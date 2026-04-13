using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Entities;

namespace WellTrack.Services.Wellness.Domain.Entities
{
	public class Session : AuditableEntity
	{
		public string Title { get; set; } = string.Empty;
		public Guid ProgramID { get; set; }
		public Guid CoachID { get; set; }
		public DateTime Date { get; set; }
		public int Duration { get; set; } // minutes
		public string Location { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public SessionStatus Status { get; set; } = SessionStatus.Scheduled;
		public int MaxParticipants { get; set; } = 30;
	}

	public enum SessionStatus
	{
		Scheduled = 1,
		InProgress = 2,
		Completed = 3,
		Cancelled = 4
	}

}
