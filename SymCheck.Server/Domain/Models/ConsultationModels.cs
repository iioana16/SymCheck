using Google.Cloud.Firestore;
using SymCheck.Server.Domain.DTOs;
using System;
using System.Collections.Generic;

namespace SymCheck.Server.Domain.Models
{
    [FirestoreData]
    public class Consultation
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty]
        public string UserId { get; set; }

        [FirestoreProperty]
        public List<ConsultationStep> Steps { get; set; } = new();

        [FirestoreProperty]
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    public class CreateConsultationDto
    {
        public List<SymptomInput> Symptoms { get; set; } = new();
    }

    public class UpdateConsultationDto
    {
        public List<SymptomInput> Symptoms { get; set; } = new();
    }
}