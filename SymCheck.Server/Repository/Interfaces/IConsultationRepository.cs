using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Repository.Interfaces
{
    public interface IConsultationRepository
    {
        Task<Consultation> CreateAsync(Consultation consultation);
        Task<Consultation> UpdateAsync(string userId, string consultationId, Consultation consultation);
        Task<Consultation> GetAsync(string userId, string consultationId);
        Task DeleteAsync(string userId, string consultationId);
        Task<List<Consultation>> ListForUserAsync(string userId);
    }
}