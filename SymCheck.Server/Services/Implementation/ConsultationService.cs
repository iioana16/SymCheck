using SymCheck.Server.Domain.DTOs;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Implementation;
using SymCheck.Server.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SymCheck.Server.Services.Implementation
{
    public class ConsultationService : IConsultationService
    {
        private readonly IConsultationRepository _repo;
        private readonly IHttpClientFactory _httpFactory;
        private readonly string _predictUrl;

        public ConsultationService(IConsultationRepository repo, IHttpClientFactory httpFactory, IConfiguration config)
        {
            _repo = repo;
            _httpFactory = httpFactory;
            _predictUrl = config.GetValue<string>("PredictApi:BaseUrl")?.TrimEnd('/') ?? "http://127.0.0.1:8001";
        }

        private async Task<PredictionResponseDTO> CallPredictApiAsync(List<SymptomInput> symptoms)
        {
            var client = _httpFactory.CreateClient();

            var req = new
            {
                symptoms = symptoms.Select(s => new
                {
                    name = s.Name,
                    severity = s.Severity
                })
            };

            var response = await client.PostAsJsonAsync(
                $"{_predictUrl}/predict",
                req
            );

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PredictionResponseDTO>();

            return result ?? new PredictionResponseDTO
            {
                Predictions = new List<DiseasePredictionDTO>(),
                FollowUpQuestions = new List<FollowUpQuestionDTO>(),
                Urgency = null,
                Message = null
            };
        }

        public async Task<Consultation> CreateAndPredictAsync(string userId, List<SymptomInput> symptoms)
        {
            var result = await CallPredictApiAsync(symptoms);

            var consultation = new Consultation
            {
                UserId = userId,
                LastUpdated = DateTime.UtcNow
            };

            consultation.Steps.Add(new ConsultationStep
            {
                Symptoms = symptoms,
                Predictions = result.Predictions,
                Urgency = result.Urgency,
                FollowUpQuestion = result.FollowUpQuestions?.FirstOrDefault(),
                Message = result.Message,
                CreatedAt = DateTime.UtcNow
            });

            return await _repo.CreateAsync(consultation);
        }

        public async Task<Consultation> UpdateSymptomsAndPredictAsync(string userId, string consultationId, List<SymptomInput> symptoms)
        {
            var consultation = await _repo.GetAsync(userId, consultationId);
            if (consultation == null)
                throw new Exception("Consultation not found");

            var result = await CallPredictApiAsync(symptoms);

            consultation.Steps.Add(new ConsultationStep
            {
                Symptoms = symptoms,
                Predictions = result.Predictions,
                Urgency = result.Urgency,
                FollowUpQuestion = result.FollowUpQuestions?.FirstOrDefault(),
                Message = result.Message,
                CreatedAt = DateTime.UtcNow
            });

            consultation.LastUpdated = DateTime.UtcNow;

            await _repo.UpdateAsync(userId, consultationId, consultation);

            return consultation;
        }

        public async Task DeleteAsync(string userId, string consultationId)
        {
            var consultation = await _repo.GetAsync(userId, consultationId);

            if (consultation == null)
                throw new Exception("Consultation not found");

            await _repo.DeleteAsync(userId, consultationId);
        }

        public Task<Consultation> GetAsync(string userId, string consultationId)
            => _repo.GetAsync(userId, consultationId);

        public Task<List<Consultation>> ListForUserAsync(string userId)
            => _repo.ListForUserAsync(userId);
    }
}