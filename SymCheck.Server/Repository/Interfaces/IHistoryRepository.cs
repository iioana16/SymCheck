using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Repository.Interfaces
{
    public interface IHistoryRepository
    {
        Task AddHistoryAsync(string userId, HistoryEntryDTO entry);
        Task<List<HistoryEntryDTO>> GetHistoryAsync(string userId);
    }
}
