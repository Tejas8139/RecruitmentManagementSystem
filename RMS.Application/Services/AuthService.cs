using RMS.Application.DTOs.Auth;
using RMS.Application.Interfaces.Services;

namespace RMS.Application.Services;

public class AuthService : IAuthService
{
    private readonly IIdentityService _identityService;

    public AuthService(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var email = request.Email.Trim();

        var result = await _identityService.CreateCandidateAsync(request.FullName.Trim(),email,request.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors));
        }

        return new RegisterResponse
        {
            UserId = result.UserId!,
            FullName = request.FullName.Trim(),
            Email = email,
            Role = "Candidate"
        };
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var result = await _identityService.LoginAsync(request.Email.Trim(),request.Password);

        if (!result.Succeeded)
            return null;

        return new LoginResponse
        {
            AccessToken = result.AccessToken!,
            ExpiresAtUtc = result.ExpiresAtUtc!.Value
        };
    }
}