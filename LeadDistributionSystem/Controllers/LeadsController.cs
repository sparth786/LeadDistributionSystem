using LeadDistribution.Application.Contracts.Leads;
using LeadDistribution.Application.Exceptions;
using LeadDistribution.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeadDistribution.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class LeadsController : ControllerBase
	{
		private readonly LeadProcessorService _processor;

		public LeadsController(LeadProcessorService processor)
		{
			_processor = processor;
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreateLeadRequest request, CancellationToken cancellationToken)
		{
			try
			{
				var response = await _processor.CreateLeadAsync(request, cancellationToken);
				return Created($"/api/leads/{response.LeadId}", response);
			}
			catch (LeadValidationException ex)
			{
				return BadRequest(new { errors = ex.Errors });
			}
		}

		[HttpPost("process")]
		public async Task<IActionResult> Process(CancellationToken cancellationToken)
		{
			var result = await _processor.ProcessLeadsAsync(cancellationToken);
			return Ok(result);
		}
	}
}
