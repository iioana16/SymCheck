using Google.Cloud.Firestore;

namespace SymCheck.Server.Infrastructure
{
    public static class FirebaseInitializer
    {
        public static void AddFirebase(this IServiceCollection services, IConfiguration configuration)
        {
            var credentialsRelativePath = configuration["Firebase:CredentialsPath"];
            var credentialsFullPath = Path.Combine(AppContext.BaseDirectory, credentialsRelativePath);

            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialsFullPath);

            var firestoreDb = FirestoreDb.Create(configuration["Firebase:ProjectId"]);
            services.AddSingleton(firestoreDb);
        }
    }
}
