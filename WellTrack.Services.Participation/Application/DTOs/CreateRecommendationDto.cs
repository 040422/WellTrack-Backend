using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Services.Participation.Application.DTOs
{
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
