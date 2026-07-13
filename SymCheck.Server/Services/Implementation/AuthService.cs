using System.Net.Http.Json;
using FirebaseAdmin.Auth;
using SymCheck.Server.Domain.DTOs;
using SymCheck.Server.Domain.Models;
using SymCheck.Server.Repository.Interfaces;
using SymCheck.Server.Services.Interfaces;
using System.Text.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;
using System;
using System.Linq;

public class AuthService : IAuthService
{
    private readonly FirebaseAuth _firebaseAuth;
    private readonly IUserRepository _userRepository;
    private readonly HttpClient _httpClient;

    public AuthService(
        FirebaseAuth firebaseAuth,
        IUserRepository userRepository,
        IHttpClientFactory httpClientFactory)
    {
        _firebaseAuth = firebaseAuth;
        _userRepository = userRepository;
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Email and password are required.");

        try
        {
            var userRecord = await _firebaseAuth.CreateUserAsync(new UserRecordArgs
            {
                Email = dto.Email,
                Password = dto.Password,
                DisplayName = dto.Name
            });

            var user = new User
            {
                Id = userRecord.Uid,
                Email = userRecord.Email,
                DisplayName = userRecord.DisplayName,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.CreateAsync(user);

            return new AuthResponseDTO
            {
                Id = user.Id,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = await _firebaseAuth.CreateCustomTokenAsync(user.Id)
            };
        }
        catch (FirebaseAuthException ex)
        {
            throw new InvalidOperationException("Failed to register user: " + ex.Message);
        }
    }

    public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Email and password are required.");

        var apiKey = JsonDocument
            .Parse(await File.ReadAllTextAsync("Keys/firebaseApiKey.json"))
            .RootElement.GetProperty("apiKey").GetString();

        var response = await _httpClient.PostAsJsonAsync(
            $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={apiKey}",
            new
            {
                email = dto.Email,
                password = dto.Password,
                returnSecureToken = true
            });

        if (!response.IsSuccessStatusCode)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();

        var localId = json.GetProperty("localId").GetString();
        var idToken = json.GetProperty("idToken").GetString();
        var displayName = json.TryGetProperty("displayName", out var nameProp) ? nameProp.GetString() : dto.Email;

        var user = await _userRepository.GetByIdAsync(localId);

        if (user == null)
        {
            user = new User
            {
                Id = localId,
                Email = dto.Email,
                DisplayName = displayName,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.CreateAsync(user);
        }

        return new AuthResponseDTO
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Token = idToken
        };
    }

    public async Task<AuthResponseDTO> LoginWithGoogleAsync(GoogleLoginDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.IdToken))
            throw new ArgumentException("Missing Google ID token.");

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(dto.IdToken);

        var uid = jwt.Claims.FirstOrDefault(c => c.Type == "user_id")?.Value;
        var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
        var name = jwt.Claims.FirstOrDefault(c => c.Type == "name")?.Value ?? email;

        if (string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(email))
            throw new UnauthorizedAccessException("Invalid Google token: missing user_id or email.");

        var user = await _userRepository.GetByIdAsync(uid);

        if (user == null)
        {
            user = new User
            {
                Id = uid,
                Email = email,
                DisplayName = name,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.CreateAsync(user);
        }

        return new AuthResponseDTO
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            Token = dto.IdToken
        };
    }
}