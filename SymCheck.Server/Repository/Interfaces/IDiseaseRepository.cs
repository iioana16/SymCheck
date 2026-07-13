using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Repository.Interfaces
{
    public interface IDiseaseRepository
    {
        Task<List<DiseaseSymptom>> GetAllSymptomsAsync();
        Task<List<DiseaseInfo>> GetAllInfoAsync();
        Task<List<string>> GetAllUniqueSymptomsAsync();
        Task<DiseaseInfo?> GetDiseaseInfoAsync(string diseaseName);
        Task<DiseaseDetails?> GetDiseaseDetailsAsync(string diseaseName);
        Task<List<DiseaseDetails>> GetAllDiseaseDetailsAsync();

    }
}
