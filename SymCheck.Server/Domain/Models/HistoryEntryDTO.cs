using Google.Cloud.Firestore;
using SymCheck.Server.Domain.DTOs;

namespace SymCheck.Server.Domain.Models
{
    [FirestoreData]
    public class HistoryEntryDTO
    {

        [FirestoreProperty("symptoms")]
        public List<string> Symptoms { get; set; }

        [FirestoreProperty("predictions")]
        public List<DiseasePredictionDTO> Predictions { get; set; }

        [FirestoreProperty("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    }

}
