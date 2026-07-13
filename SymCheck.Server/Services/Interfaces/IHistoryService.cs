using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Services.Interfaces
{
    public interface IHistoryService
    {
        Task AddEntryAsync(string userId, HistoryEntryDTO entry);
        Task<List<HistoryEntryDTO>> GetUserHistoryAsync(string userId);
        Task<byte[]> GeneratePdfForEntry(HistoryEntryDTO entry);
    }
}
