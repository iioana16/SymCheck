using Google.Cloud.Firestore;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using SymCheck.Server.Services.Interfaces;

public class HistoryService : IHistoryService
{
    private readonly IHistoryRepository _historyRepository;
    private readonly IHistoryPdfRepository _pdfRepository;

    private readonly IDiseaseService _diseaseService;
    public HistoryService(
        IHistoryRepository historyRepository,
        IHistoryPdfRepository pdfRepository,
        IDiseaseService diseaseService)
    {
        _historyRepository = historyRepository;
        _pdfRepository = pdfRepository;
        _diseaseService = diseaseService;
    }

    public async Task AddEntryAsync(string userId, HistoryEntryDTO entry)
    {
        await _historyRepository.AddHistoryAsync(userId, entry);
    }

    public async Task<List<HistoryEntryDTO>> GetUserHistoryAsync(string userId)
    {
        return await _historyRepository.GetHistoryAsync(userId);
    }
    public async Task<byte[]> GeneratePdfForEntry(HistoryEntryDTO entry)
    {
        foreach (var pred in entry.Predictions)
        {
            var info = await _diseaseService.GetDiseaseInfoAsync(pred.Disease);

            if (info != null)
            {
                pred.Description = info.Description;
                pred.Precautions = info.Precautions;
            }
        }

        return await _pdfRepository.GeneratePdfAsync(entry);
    }
}
