using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using WellTrack.SharedKernel.Entities;

namespace WellTrack.Modules.Engagement.Domain.Entities
{
	public class EngagementEntity : BaseEntity
	{
		public Guid EmployeeID { get; set; }
		public Guid ProgramID { get; set; }
		public Guid? ActivityID { get; set; }
		[Column(TypeName = "decimal(18,2)")]
		public decimal Score { get; set; }
		public DateTime Date { get; set; } = DateTime.UtcNow;
	}

}
