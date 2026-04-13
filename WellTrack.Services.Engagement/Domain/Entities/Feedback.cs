using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Entities;

namespace WellTrack.Services.Engagement.Domain.Entities
{
	public class Feedback : AuditableEntity
	{
		public Guid ProgramID { get; set; }
		public Guid EmployeeID { get; set; }
		public int Rating { get; set; }
		public string? Comments { get; set; }
		public DateTime Date { get; set; } = DateTime.UtcNow;
	}
}
