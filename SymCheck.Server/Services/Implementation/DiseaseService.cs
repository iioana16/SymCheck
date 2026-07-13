using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using SymCheck.Server.Services.Interfaces;

namespace SymCheck.Server.Services.Implementation
{
    public class DiseaseService : IDiseaseService
    {
        private readonly IDiseaseRepository _repository;

        public DiseaseService(IDiseaseRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<string>> GetAllDiseasesAsync()
        {
            var symptoms = await _repository.GetAllSymptomsAsync();
            var info = await _repository.GetAllInfoAsync();

            var allDiseases = symptoms
                .Select(d => d.Disease)
                .Concat(info.Select(i => i.Disease))
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            return allDiseases;
        }

        public async Task<List<string>> GetAllSymptomsAsync()
        {
            return await _repository.GetAllUniqueSymptomsAsync();
        }

        public async Task<DiseaseInfo> GetDiseaseInfoAsync(string diseaseName)
        {
            return await _repository.GetDiseaseInfoAsync(diseaseName);
        }

        public async Task<DiseaseDetails?> GetDiseaseDetailsAsync(string diseaseName)
        {
            return await _repository.GetDiseaseDetailsAsync(diseaseName);
        }

        public async Task<List<DiseaseDetails>> GetAllDiseaseDetailsAsync()
        {
            return await _repository.GetAllDiseaseDetailsAsync();
        }
    }
}
