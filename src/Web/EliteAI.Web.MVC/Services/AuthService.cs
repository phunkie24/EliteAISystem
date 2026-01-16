using EliteAI.Web.MVC.Models;

namespace EliteAI.Web.MVC.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginViewModel model);
    Task<RegisterResponseDto> RegisterAsync(RegisterViewModel model);
    Task LogoutAsync();
    Task<bool> ForgotPasswordAsync(string email);
    Task<bool> ResetPasswordAsync(ResetPasswordViewModel model);
    Task<UserProfileViewModel?> GetCurrentUserAsync();
}

public class AuthService : IAuthService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AuthService> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(
        IHttpClientFactory httpClientFactory,
        ILogger<AuthService> logger,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginViewModel model)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ApiGateway");
            var response = await client.PostAsJsonAsync("/api/v1/auth/login", new
            {
                email = model.Email,
                password = model.Password
            });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                return result ?? new LoginResponseDto { Success = false };
            }

            _logger.LogWarning("Login failed for {Email}. Status: {Status}", model.Email, response.StatusCode);
            return new LoginResponseDto { Success = false, ErrorMessage = "Invalid credentials" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for {Email}", model.Email);
            return new LoginResponseDto { Success = false, ErrorMessage = "An error occurred" };
        }
    }

    public async Task<RegisterResponseDto> RegisterAsync(RegisterViewModel model)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ApiGateway");
            var response = await client.PostAsJsonAsync("/api/v1/auth/register", new
            {
                firstName = model.FirstName,
                lastName = model.LastName,
                email = model.Email,
                password = model.Password
            });

            if (response.IsSuccessStatusCode)
            {
                return new RegisterResponseDto { Success = true };
            }

            var error = await response.Content.ReadAsStringAsync();
            return new RegisterResponseDto { Success = false, ErrorMessage = error };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return new RegisterResponseDto { Success = false, ErrorMessage = "An error occurred" };
        }
    }

    public async Task LogoutAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            await httpContext.SignOutAsync("Cookies");
        }
    }

    public async Task<bool> ForgotPasswordAsync(string email)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ApiGateway");
            var response = await client.PostAsJsonAsync("/api/v1/auth/forgot-password", new { email });
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during forgot password");
            return false;
        }
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordViewModel model)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("ApiGateway");
            var response = await client.PostAsJsonAsync("/api/v1/auth/reset-password", new
            {
                email = model.Email,
                token = model.Token,
                newPassword = model.Password
            });
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset");
            return false;
        }
    }

    public async Task<UserProfileViewModel?> GetCurrentUserAsync()
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.User?.Identity?.IsAuthenticated != true)
                return null;

            var userId = httpContext.User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
                return null;

            var client = _httpClientFactory.CreateClient("ApiGateway");
            var response = await client.GetAsync($"/api/v1/users/{userId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UserProfileViewModel>();
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user");
            return null;
        }
    }
}

// DTOs
public class LoginResponseDto
{
    public bool Success { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public string? ErrorMessage { get; set; }
}

public class RegisterResponseDto
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}
