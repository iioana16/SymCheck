using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Repository.Interfaces
{
    public interface IConsultationService
    {
        Task<Consultation> CreateAndPredictAsync(string userId, List<SymptomInput> symptoms);
        Task<Consultation> UpdateSymptomsAndPredictAsync(string userId, string consultationId, List<SymptomInput> symptoms);
        Task<Consultation> GetAsync(string userId, string consultationId);
        Task DeleteAsync(string userId, string consultationId);
        Task<List<Consultation>> ListForUserAsync(string userId);
    }
}