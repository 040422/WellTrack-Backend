using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.SharedKernel.Entities;

namespace WellTrack.Services.Participation.Domain.Entities
{
	public enum RecommendationStatus { Pending, Approved, Rejected }

	public class Recommendation : AuditableEntity
	{
		public Guid CoachID { get; set; }
		public string CoachName { get; set; } = string.Empty;
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public Guid? TargetProgramID { get; set; }
		public string? TargetProgramName { get; set; }
		public Guid? TargetActivityID { get; set; }
		public string? TargetActivityName { get; set; }
		public RecommendationStatus Status { get; set; } = RecommendationStatus.Pending;
		public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
		public string? ReviewedBy { get; set; }
		public DateTime? ReviewedAt { get; set; }
	}

}
