using Microsoft.AspNetCore.Mvc;
using HMS.Rates.API.Services.Interfaces;

namespace HMS.Rates.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RatesController : ControllerBase
    {
        private readonly IRatesService _ratesService;

        public RatesController(IRatesService ratesService)
        {
            _ratesService = ratesService;
        }

        [HttpGet]
        public async Task<ActionResult<object>> Get([FromQuery] string roomType, [FromQuery] int nights)
        {
            if (string.IsNullOrWhiteSpace(roomType))
            {
                return BadRequest("roomType is required");
            }
            try
            {
                var price = await _ratesService.GetPriceAsync(roomType, nights);
                return Ok(new { price });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Unknown roomType");
            }
        }
    }
}

