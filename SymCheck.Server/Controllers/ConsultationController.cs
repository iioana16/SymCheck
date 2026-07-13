using Microsoft.AspNetCore.Mvc;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using SymCheck.Server.Services.Implementation;
using System;
using System.Threading.Tasks;

namespace SymCheck.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultationsController : ControllerBase
    {
        private readonly IConsultationService _service;
        public ConsultationsController(IConsultationService service)
        {
            _service = service;
        }

        // Create new consultation and run prediction
        [HttpPost("{userId}")]
        public async Task<IActionResult> Create(string userId, [FromBody] CreateConsultationDto dto)
        {
            if (dto == null || dto.Symptoms == null)
                return BadRequest();

            var consultation = await _service.CreateAndPredictAsync(userId, dto.Symptoms);
            return Ok(consultation);
        }

        // Update symptoms for an existing consultation and re-predict
        [HttpPost("{userId}/{consultationId}")]
        public async Task<IActionResult> Update(string userId, string consultationId, [FromBody] UpdateConsultationDto dto)
        {
            if (dto == null || dto.Symptoms == null)
                return BadRequest();

            try
            {
                var consultation = await _service.UpdateSymptomsAndPredictAsync(userId, consultationId, dto.Symptoms);
                return Ok(consultation);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{userId}/{consultationId}")]
        public async Task<IActionResult> Get(string userId, string consultationId)
        {
            var consultation = await _service.GetAsync(userId, consultationId);
            if (consultation == null) return NotFound();
            return Ok(consultation);
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> ListForUser(string userId)
        {
            var list = await _service.ListForUserAsync(userId);
            return Ok(list);
        }

        [HttpDelete("{userId}/{consultationId}")]
        public async Task<IActionResult> Delete(string userId, string consultationId)
        {
            try
            {
                await _service.DeleteAsync(userId, consultationId);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}