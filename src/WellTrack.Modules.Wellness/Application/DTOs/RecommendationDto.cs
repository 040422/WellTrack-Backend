using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Modules.Wellness.Application.DTOs
{
	public class RecommendationDto
	{


		public Guid Id { get; set; }
		public Guid CoachID { get; set; }
		public string CoachName { get; set; } = string.Empty;
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public Guid? TargetProgramID { get; set; }
		public string? TargetProgramName { get; set; }
		public Guid? TargetActivityID { get; set; }
		public string? TargetActivityName { get; set; }
		public string Status { get; set; } = "Pending";
		public DateTime CreatedDate { get; set; }
		public string? ReviewedBy { get; set; }
		public DateTime? ReviewedAt { get; set; }
	}
	public class CreateRecommendationDto
	{
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public Guid? TargetProgramID { get; set; }
		public string? TargetProgramName { get; set; }
		public Guid? TargetActivityID { get; set; }
		public string? TargetActivityName { get; set; }
	}
}
