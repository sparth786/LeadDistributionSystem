using LeadDistribution.Application.Contracts.Clients;
using LeadDistribution.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeadDistribution.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ClientsController : ControllerBase
	{
		private readonly ClientManagementService _clientManagementService;

		public ClientsController(ClientManagementService clientManagementService)
		{
			_clientManagementService = clientManagementService;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
		{
			var clients = await _clientManagementService.GetAllAsync(cancellationToken);
			return Ok(clients);
		}

		[HttpGet("{clientId:int}")]
		public async Task<IActionResult> GetById(int clientId, CancellationToken cancellationToken)
		{
			var client = await _clientManagementService.GetByIdAsync(clientId, cancellationToken);
			if (client is null)
			{
				return NotFound();
			}

			return Ok(client);
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] UpsertClientRequest request, CancellationToken cancellationToken)
		{
			var client = await _clientManagementService.CreateAsync(request, cancellationToken);
			return CreatedAtAction(nameof(GetById), new { clientId = client.ClientId }, client);
		}

		[HttpPut("{clientId:int}")]
		public async Task<IActionResult> Update(int clientId, [FromBody] UpsertClientRequest request, CancellationToken cancellationToken)
		{
			var client = await _clientManagementService.UpdateAsync(clientId, request, cancellationToken);
			if (client is null)
			{
				return NotFound();
			}

			return Ok(client);
		}
	}
}
