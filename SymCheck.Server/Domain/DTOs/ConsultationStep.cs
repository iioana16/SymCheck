using Google.Cloud.Firestore;
using SymCheck.Server.Domain.DTOs;
using SymCheck.Server.Domain.Models;

namespace SymCheck.Server.Domain.DTOs
{
    [FirestoreData]
    public class ConsultationStep
    {
        [FirestoreProperty]
        public List<SymptomInput> Symptoms { get; set; } = new();

        [FirestoreProperty]
        public List<DiseasePredictionDTO> Predictions { get; set; } = new();

        [FirestoreProperty]
        public string? Message { get; set; }

        [FirestoreProperty]
        public UrgencyDTO? Urgency { get; set; }

        [FirestoreProperty]
        public FollowUpQuestionDTO? FollowUpQuestion { get; set; }

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}