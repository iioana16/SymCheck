using Google.Cloud.Firestore;

namespace SymCheck.Server.Domain.Models
{
    [FirestoreData]
    public class SymptomInput
    {
        [FirestoreProperty]
        public string Name { get; set; }

        [FirestoreProperty]
        public int Severity { get; set; } = 2;
    }

    public class PredictionRequest
    {
        public List<SymptomInput> Symptoms { get; set; }
    }
}