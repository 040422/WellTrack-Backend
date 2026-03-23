using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WellTrack.Modules.Compliance.Application.Services;

namespace WellTrack.Modules.Compliance.Controllers
{
	[ApiController]
	[Route("api/v1/compliance-records")]
	//[Authorize]
	public class ComplianceController : ControllerBase
	{
		private readonly IComplianceService _complianceService;

		public ComplianceController(IComplianceService complianceService)
		{
			_complianceService = complianceService;
		}
	}
}
