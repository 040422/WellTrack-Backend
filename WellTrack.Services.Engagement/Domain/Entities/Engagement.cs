using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using WellTrack.SharedKernel.Entities;

namespace WellTrack.Services.Engagement.Domain.Entities
{
	public class EngagementEntity : BaseEntity
	{
		public Guid EmployeeID { get; set; }
		public Guid ProgramID { get; set; }
		public Guid? ActivityID { get; set; }
		public decimal Score { get; set; }
		public DateTime Date { get; set; } = DateTime.UtcNow;
	}

}
