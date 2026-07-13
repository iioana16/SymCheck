using Newtonsoft.Json;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using System.Text.Json;

namespace SymCheck.Server.Repository.Implementation
{
    public class DiseaseRepository : IDiseaseRepository
    {
        private readonly string _symptomsPath = "Data/diseases_symptoms_EN.json";
        private readonly string _infoPath = "Data/diseases_info_EN.json";

        public async Task<List<DiseaseSymptom>> GetAllSymptomsAsync()
        {
            if (!File.Exists(_symptomsPath)) return new();
            var json = await File.ReadAllTextAsync(_symptomsPath);
            return JsonConvert.DeserializeObject<List<DiseaseSymptom>>(json) ?? new();
        }

        public async Task<List<DiseaseInfo>> GetAllInfoAsync()
        {
            if (!File.Exists(_infoPath)) return new();
            var json = await File.ReadAllTextAsync(_infoPath);
            return JsonConvert.DeserializeObject<List<DiseaseInfo>>(json) ?? new();
        }

        public async Task<List<string>> GetAllUniqueSymptomsAsync()
        {
            var all = await GetAllSymptomsAsync();

            return all
                .SelectMany(d => d.Symptoms)
                .Select(s => s.Trim().ToLowerInvariant())
                .Distinct()
                .OrderBy(s => s)
                .ToList();
        }

        public async Task<DiseaseInfo> GetDiseaseInfoAsync(string diseaseName)
        {
            if (!File.Exists(_infoPath)) return null;

            var json = await File.ReadAllTextAsync(_infoPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var all = System.Text.Json.JsonSerializer.Deserialize<List<DiseaseInfo>>(json, options);

            return all?.FirstOrDefault(d =>
                d.Disease.Equals(diseaseName, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<DiseaseDetails?> GetDiseaseDetailsAsync(string diseaseName)
        {
            var symptomsData = await GetAllSymptomsAsync();
            var infoData = await GetAllInfoAsync();

            var symptomEntry = symptomsData.FirstOrDefault(d =>
                d.Disease.Equals(diseaseName, StringComparison.OrdinalIgnoreCase));

            if (symptomEntry == null)
                return null;

            var infoEntry = infoData.FirstOrDefault(i =>
                i.Disease.Equals(diseaseName, StringComparison.OrdinalIgnoreCase));

            return new DiseaseDetails
            {
                Disease = symptomEntry.Disease,

                Symptoms = symptomEntry.Symptoms ?? new List<string>(),

                Description = infoEntry?.Description ?? "",

                Precautions = infoEntry?.Precautions ?? new List<string>()
            };
        }

        public async Task<List<DiseaseDetails>> GetAllDiseaseDetailsAsync()
        {
            var symptomsData = await GetAllSymptomsAsync();
            var infoData = await GetAllInfoAsync();

            var result = symptomsData.Select(symptomEntry =>
            {
                var infoEntry = infoData.FirstOrDefault(i =>
                    i.Disease.Equals(symptomEntry.Disease, StringComparison.OrdinalIgnoreCase));

                return new DiseaseDetails
                {
                    Disease = symptomEntry.Disease,

                    Symptoms = symptomEntry.Symptoms ?? new List<string>(),

                    Description = infoEntry?.Description ?? "",

                    Precautions = infoEntry?.Precautions ?? new List<string>()
                };
            })
            .OrderBy(d => d.Disease)
            .ToList();

            return result;
        }

    }
}
