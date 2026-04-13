using System;
using System.Collections.Generic;
using System.Text;

namespace WellTrack.Services.Wellness.Application.DTOs
{
	public class FeedBackDto
	{
		public Guid Id { get; set; }
		public string EmployeeName { get; set; } = string.Empty;
		public int Rating { get; set; }
		public string Comments { get; set; } = string.Empty;
		public DateTime Date { get; set; }
	}
}
