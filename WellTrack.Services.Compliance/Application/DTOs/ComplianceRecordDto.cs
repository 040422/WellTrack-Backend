using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Services.Compliance.Application.DTOs
{
	public class ComplianceRecordDto
	{
		public Guid Id { get; set; }
		public Guid ProgramID { get; set; }
		public string ProgramName { get; set; } = string.Empty;
		public Guid? ActivityID { get; set; }
		public string ActivityName { get; set; } = string.Empty;
		public Guid PolicyID { get; set; }
		public string PolicyName { get; set; } = string.Empty;
		public string IssueType { get; set; } = string.Empty;
		public string Severity { get; set; } = string.Empty;
		public string Notes { get; set; } = string.Empty;
		public string Status { get; set; } = string.Empty;
		public string? AssignedTo { get; set; }
		public string? AssignedToId { get; set; }
		public string? ResolutionNotes { get; set; }
		public DateTime CreatedDate { get; set; }
		public DateTime CreatedAt { get; set; }
	}

	public class CreateComplianceRecordDto
	{
		public Guid ProgramID { get; set; }
		public Guid? ActivityID { get; set; }
		public Guid PolicyID { get; set; }
		public string IssueType { get; set; } = string.Empty;
		public string Severity { get; set; } = "Medium";
		public string Notes { get; set; } = string.Empty;
	}

	public class AssignRecordDto
	{
		public string AssignedTo { get; set; } = string.Empty;  // "HR" or "Coach"
		public string? AssignedToId { get; set; }
	}

	public class ResolveRecordDto
	{
		public string ResolutionNotes { get; set; } = string.Empty;
	}
}
