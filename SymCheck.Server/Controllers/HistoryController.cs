using Microsoft.AspNetCore.Mvc;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Services.Interfaces;

namespace SymCheck.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : ControllerBase
    {
        private readonly IHistoryService _historyService;

        public HistoryController(IHistoryService historyService)
        {
            _historyService = historyService;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> AddHistory(string userId, [FromBody] HistoryEntryDTO entry)
        {
            await _historyService.AddEntryAsync(userId, entry);
            return Ok(new { message = "History saved." });
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetHistory(string userId)
        {
            var history = await _historyService.GetUserHistoryAsync(userId);
            return Ok(history);
        }

        [HttpGet("{userId}/pdf/{entryIndex}")]
        public async Task<IActionResult> GetHistoryEntryPdf(string userId, int entryIndex)
        {
            var history = await _historyService.GetUserHistoryAsync(userId);
            if (entryIndex < 0 || entryIndex >= history.Count)
                return NotFound();

            var pdfBytes = await _historyService.GeneratePdfForEntry(history[entryIndex]);
            return File(pdfBytes, "application/pdf", $"SymCheck_History_{entryIndex}.pdf");
        }
    }
}
