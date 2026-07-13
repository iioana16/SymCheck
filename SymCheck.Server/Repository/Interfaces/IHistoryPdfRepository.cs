using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Repository.Interfaces
{
    public interface IHistoryPdfRepository
    {
        Task<byte[]> GeneratePdfAsync(HistoryEntryDTO entry);
    }
}
