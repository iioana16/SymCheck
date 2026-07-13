using Google.Api;
using Microsoft.AspNetCore.Mvc;
using SymCheck.Server.Services.Interfaces;

namespace SymCheck.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiseaseController : ControllerBase
    {
        private readonly IDiseaseService _diseaseService;

        public DiseaseController(IDiseaseService diseaseService)
        {
            _diseaseService = diseaseService;
        }

        [HttpGet("diseases")]
        public async Task<IActionResult> GetAllDiseases()
        {
            var diseases = await _diseaseService.GetAllDiseasesAsync();
            return Ok(diseases);
        }

        [HttpGet("symptoms")]
        public async Task<IActionResult> GetAllSymptoms()
        {
            var symptoms = await _diseaseService.GetAllSymptomsAsync();
            return Ok(symptoms);
        }

        [HttpGet("{diseaseName}")]
        public async Task<IActionResult> GetDiseaseInfo(string diseaseName)
        {
            var info = await _diseaseService.GetDiseaseInfoAsync(diseaseName);
            if (info == null) return NotFound("Disease not found");

            return Ok(info);
        }

        [HttpGet("details/{diseaseName}")]
        public async Task<IActionResult> GetDiseaseDetails(string diseaseName)
        {
            var result = await _diseaseService.GetDiseaseDetailsAsync(diseaseName);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("details")]
        public async Task<IActionResult> GetAllDiseaseDetails()
        {
            var result = await _diseaseService.GetAllDiseaseDetailsAsync();
            return Ok(result);
        }

    }
}
