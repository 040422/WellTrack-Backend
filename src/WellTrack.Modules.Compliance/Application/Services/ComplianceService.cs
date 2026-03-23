using System;
using System.Collections.Generic;
using System.Text;
using WellTrack.Modules.Compliance.Repository;

namespace WellTrack.Modules.Compliance.Application.Services
{
	public class ComplianceService : IComplianceService
	{
		private readonly IComplianceRecordRepository _recordRepo;

		public ComplianceService(IComplianceRecordRepository recordRepo)
		{
			_recordRepo = recordRepo;
		}
	}
}
