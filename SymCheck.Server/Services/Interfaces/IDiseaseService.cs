using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Services.Interfaces
{
    public interface IDiseaseService
    {
        Task<List<string>> GetAllDiseasesAsync();
        Task<List<string>> GetAllSymptomsAsync();
        Task<DiseaseInfo?> GetDiseaseInfoAsync(string diseaseName);
        Task<DiseaseDetails?> GetDiseaseDetailsAsync(string diseaseName);
        Task<List<DiseaseDetails>> GetAllDiseaseDetailsAsync();
    }
}
