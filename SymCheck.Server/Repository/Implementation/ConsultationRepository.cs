using Google.Cloud.Firestore;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SymCheck.Server.Repository.Implementation
{

    public class ConsultationRepository : IConsultationRepository
    {
        private readonly FirestoreDb _firestoreDb;
        public ConsultationRepository(FirestoreDb firestoreDb)
        {
            _firestoreDb = firestoreDb;
        }

        private CollectionReference UserCollection(string userId)
            => _firestoreDb.Collection("consultations").Document(userId).Collection("sessions");

        public async Task<Consultation> CreateAsync(Consultation consultation)
        {
            var doc = UserCollection(consultation.UserId).Document();
            consultation.Id = doc.Id;
            consultation.LastUpdated = DateTime.UtcNow;
            await doc.SetAsync(consultation);
            return consultation;
        }

        public async Task<Consultation> UpdateAsync(string userId, string consultationId, Consultation consultation)
        {
            var docRef = UserCollection(userId).Document(consultationId);
            consultation.LastUpdated = DateTime.UtcNow;
            await docRef.SetAsync(consultation);
            return consultation;
        }

        public async Task<Consultation> GetAsync(string userId, string consultationId)
        {
            var doc = await UserCollection(userId).Document(consultationId).GetSnapshotAsync();
            if (!doc.Exists) return null;
            return doc.ConvertTo<Consultation>();
        }

        public async Task DeleteAsync(string userId, string consultationId)
        {
            var docRef = UserCollection(userId).Document(consultationId);
            await docRef.DeleteAsync();
        }

        public async Task<List<Consultation>> ListForUserAsync(string userId)
        {
            var snapshot = await UserCollection(userId).GetSnapshotAsync();
            var list = new List<Consultation>();
            foreach (var doc in snapshot.Documents)
                list.Add(doc.ConvertTo<Consultation>());
            return list;
        }
    }
}