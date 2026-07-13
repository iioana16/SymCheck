using Google.Cloud.Firestore;

namespace SymCheck.Server.Domain.DTOs
{
    [FirestoreData]
    public class PredictionResponseDTO
    {
        [FirestoreProperty("predictions")]
        public List<DiseasePredictionDTO> Predictions { get; set; }

        [FirestoreProperty("urgency")]
        public UrgencyDTO Urgency { get; set; }

        [FirestoreProperty("followUpQuestions")]
        public List<FollowUpQuestionDTO> FollowUpQuestions { get; set; }


        [FirestoreProperty("message")]
        public string? Message { get; set; }
    }

    [FirestoreData]
    public class DiseasePredictionDTO
    {
        [FirestoreProperty("disease")]
        public string Disease { get; set; }

        [FirestoreProperty("confidence")]
        public double Confidence { get; set; }

        [FirestoreProperty("explanation")]
        public ExplanationDTO Explanation { get; set; }

        public string? Description { get; set; }

        public List<string>? Precautions { get; set; }
    }

    [FirestoreData]
    public class ExplanationDTO
    {
        [FirestoreProperty("matchedSymptoms")]
        public List<string> MatchedSymptoms { get; set; }

        [FirestoreProperty("missingSymptoms")]
        public List<string> MissingSymptoms { get; set; }
    }

    [FirestoreData]
    public class UrgencyDTO
    {
        [FirestoreProperty("level")]
        public string Level { get; set; }

        [FirestoreProperty("messageUrgency")]
        public string Message { get; set; }
    }

    [FirestoreData]
    public class FollowUpQuestionDTO
    {
        [FirestoreProperty("symptom")]
        public string Symptom { get; set; }

        [FirestoreProperty("weight")]
        public double Weight { get; set; }
    }
}