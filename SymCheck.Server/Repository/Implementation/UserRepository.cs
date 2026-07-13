using Google.Cloud.Firestore;
using Microsoft.Extensions.Logging;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using System;
using System.Threading.Tasks;

namespace SymCheck.Server.Repository.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly FirestoreDb _firestoreDb;
        private readonly ILogger<UserRepository> _logger;
        private const string USERS_COLLECTION = "users";

        public UserRepository(FirestoreDb firestoreDb, ILogger<UserRepository> logger)
        {
            _firestoreDb = firestoreDb;
            _logger = logger;
        }

        public async Task<User?> GetByIdAsync(string userId)
        {
            try
            {
                var doc = await _firestoreDb.Collection(USERS_COLLECTION).Document(userId).GetSnapshotAsync();
                if (!doc.Exists) return null;

                var user = doc.ConvertTo<User>();
                user.Id = doc.Id;
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user by ID {UserId}", userId);
                return null;
            }
        }

        public async Task<bool> CreateAsync(User user)
        {
            try
            {
                var docRef = _firestoreDb.Collection(USERS_COLLECTION).Document(user.Id);
                await docRef.SetAsync(user);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user with ID {UserId}", user.Id);
                return false;
            }
        }

        public async Task<bool> UpdateAsync(User user)
        {
            try
            {
                var docRef = _firestoreDb.Collection(USERS_COLLECTION).Document(user.Id);
                await docRef.UpdateAsync(new Dictionary<string, object>
                {
                    { "email", user.Email },
                    { "displayName", user.DisplayName },
                    { "createdAt", user.CreatedAt }
                });
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user with ID {UserId}", user.Id);
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string userId)
        {
            try
            {
                var docRef = _firestoreDb.Collection(USERS_COLLECTION).Document(userId);
                await docRef.DeleteAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user with ID {UserId}", userId);
                return false;
            }
        }
    }
}
