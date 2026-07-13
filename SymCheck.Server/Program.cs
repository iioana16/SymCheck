//using Google.Cloud.Firestore;
//using SymCheck.Server.Infrastructure;
//using SymCheck.Server.Repository.Interfaces;
//using SymCheck.Server.Services.Interfaces;
//using FirebaseAdmin;
//using Google.Apis.Auth.OAuth2;
//using FirebaseAdmin.Auth;
//using SymCheck.Server.Repository.Implementation;
//using SymCheck.Server.Middleware;
//using SymCheck.Server.Services.Implementation;
//using System.Diagnostics;
//using SymCheck.Server.Controllers;
//using Google.Api;
//using QuestPDF.Infrastructure;

//var builder = WebApplication.CreateBuilder(args);

//// --- Firebase Initialization ---
//builder.Services.AddFirebase(builder.Configuration);

//QuestPDF.Settings.License = LicenseType.Community;

//FirebaseApp firebaseApp;
//if (FirebaseApp.DefaultInstance == null)
//{
//    firebaseApp = FirebaseApp.Create(new AppOptions()
//    {
//        Credential = GoogleCredential.FromFile("Keys/firebaseKey.json"),
//        ProjectId = "symcheck-96ed8"
//    });
//}
//else
//{
//    firebaseApp = FirebaseApp.DefaultInstance;
//}
//builder.Services.AddSingleton(FirebaseAuth.GetAuth(firebaseApp));

//// --- Register Application Services ---
//builder.Services.AddScoped<IUserRepository, UserRepository>();
//builder.Services.AddScoped<IAuthService, AuthService>();
//builder.Services.AddScoped<IDiseaseRepository, DiseaseRepository>();
//builder.Services.AddScoped<IDiseaseService, DiseaseService>();
//builder.Services.AddHttpClient<PredictionController>();
//builder.Services.AddScoped<IHistoryRepository, HistoryRepository>();
//builder.Services.AddScoped<IHistoryService, HistoryService>();
//builder.Services.AddScoped<IHistoryPdfRepository, HistoryPdfRepository>();
//builder.Services.AddHttpClient();

//// --- CORS ---
//builder.Services.AddCors(options =>
//{
//    options.AddDefaultPolicy(policy =>
//    {
//        policy.WithOrigins("http://localhost:61809")
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});


//// --- Add Controllers & Swagger ---
//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//// === PORNEȘTE SERVERUL FASTAPI ===
//StartFastApiServer();

//// --- Static files for SPA ---
//app.UseDefaultFiles();
//app.UseStaticFiles();

//// --- Swagger UI ---
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseCors();
//app.UseMiddleware<ErrorHandlingMiddleware>();
//app.UseAuthorization();
//app.MapControllers();
//app.MapFallbackToFile("/index.html");

//app.Run();


//// === FUNCȚIE CARE PORNEȘTE FASTAPI ===
//void StartFastApiServer()
//{
//    var startInfo = new ProcessStartInfo
//    {
//        FileName = @"D:\STUDII\DISERTATIE\SymCheck\SymCheck.Server\ModelPython\start_fastapi.bat",
//        UseShellExecute = true,
//        CreateNoWindow = false
//    };

//    try
//    {
//        Process.Start(startInfo);
//        Console.WriteLine("✅ FastAPI server started (bat script).");
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine($"❌ Failed to start FastAPI: {ex.Message}");
//    }
//}




//google din Chrome
using Google.Cloud.Firestore;
using SymCheck.Server.Infrastructure;
using SymCheck.Server.Repository.Interfaces;
using SymCheck.Server.Services.Interfaces;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using FirebaseAdmin.Auth;
using SymCheck.Server.Repository.Implementation;
using SymCheck.Server.Middleware;
using SymCheck.Server.Services.Implementation;
using System.Diagnostics;
using SymCheck.Server.Controllers;
using Google.Api;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// --- Firebase Initialization ---
builder.Services.AddFirebase(builder.Configuration);

QuestPDF.Settings.License = LicenseType.Community;

FirebaseApp firebaseApp;
if (FirebaseApp.DefaultInstance == null)
{
    firebaseApp = FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile("Keys/firebaseKey.json"),
        ProjectId = "symcheck-96ed8"
    });
}
else
{
    firebaseApp = FirebaseApp.DefaultInstance;
}
builder.Services.AddSingleton(FirebaseAuth.GetAuth(firebaseApp));

// --- Register Application Services ---
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDiseaseRepository, DiseaseRepository>();
builder.Services.AddScoped<IDiseaseService, DiseaseService>();
builder.Services.AddHttpClient<PredictionController>();
builder.Services.AddScoped<IHistoryRepository, HistoryRepository>();
builder.Services.AddScoped<IHistoryService, HistoryService>();
builder.Services.AddScoped<IHistoryPdfRepository, HistoryPdfRepository>();
builder.Services.AddScoped<IConsultationRepository, ConsultationRepository>();
builder.Services.AddScoped<IConsultationService, ConsultationService>();
builder.Services.AddHttpClient();

// --- CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("https://localhost:61809")
             .AllowAnyHeader()
             .AllowAnyMethod()
             .AllowCredentials();
    });
});


// --- Add Controllers & Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// === PORNEȘTE SERVERUL FASTAPI ===
StartFastApiServer();

// --- Static files for SPA ---
app.UseDefaultFiles();
app.UseStaticFiles();

// --- Swagger UI ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//app.UseCors();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();


// === FUNCȚIE CARE PORNEȘTE FASTAPI ===
void StartFastApiServer()
{
    var startInfo = new ProcessStartInfo
    {
        FileName = @"D:\STUDII\DISERTATIE\SymCheck\SymCheck.Server\ModelPython\start_fastapi.bat",
        UseShellExecute = true,
        CreateNoWindow = false
    };

    try
    {
        Process.Start(startInfo);
        Console.WriteLine("✅ FastAPI server started (bat script).");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Failed to start FastAPI: {ex.Message}");
    }
}



