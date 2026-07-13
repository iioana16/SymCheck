using Microsoft.AspNetCore.Mvc;
using SymCheck.Server.Domain.DTOs;
using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionController : ControllerBase
    {
        [HttpPost("predict")]
        public async Task<IActionResult> PredictDisease([FromBody] PredictionRequest request)
        {
            var httpClient = new HttpClient();
            var response = await httpClient.PostAsJsonAsync("http://127.0.0.1:8001/predict", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { message = error });
            }

            var result = await response.Content.ReadFromJsonAsync<PredictionResponseDTO>();
            return Ok(result);
        }
    }
}