using Microsoft.AspNetCore.Mvc;
using Shop.Core.DTO;
using ShopApi.Services.Interfaces;

namespace ShopApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanRegistrationController : ControllerBase
    {
        private readonly IPlanRegistrationService _service;
        private readonly ILogger<PlanRegistrationController> _logger;

        public PlanRegistrationController(IPlanRegistrationService service, ILogger<PlanRegistrationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] PlanRegistrationDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var saved = await _service.CreateAsync(dto, cancellationToken);
            _logger.LogInformation("New plan registration: {Email} / {Plan}", saved.Email, saved.Plan);

            return CreatedAtAction(nameof(GetAll), new { id = saved.Id }, saved);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var list = await _service.GetAllAsync(cancellationToken);
            return Ok(list);
        }
    }
}
