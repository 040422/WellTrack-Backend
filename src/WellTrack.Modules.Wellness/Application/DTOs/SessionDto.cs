using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Wellness.Domain.Entities;
using WellTrack.Modules.Wellness.Application.DTOs;

namespace WellTrack.Modules.Wellness.Application.DTOs
{
	public class SessionDto
	{
		
			public Guid Id { get; set; }
			public string Title { get; set; } = string.Empty;
			public Guid ProgramID { get; set; }
			public string ProgramName { get; set; } = string.Empty;
			public Guid CoachID { get; set; }
			public string CoachName { get; set; } = string.Empty;
			public DateTime Date { get; set; }
			public int Duration { get; set; }
			public string Location { get; set; } = string.Empty;
			public string Description { get; set; } = string.Empty;
			public string Status { get; set; } = string.Empty;
			public int MaxParticipants { get; set; }
			public int EnrolledCount { get; set; }
			public DateTime CreatedAt { get; set; }
		}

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

