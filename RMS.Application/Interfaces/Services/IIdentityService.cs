namespace RMS.Application.Interfaces.Services;

public interface IIdentityService
{
    Task<(bool Succeeded, string? UserId, string[] Errors)>
    CreateCandidateAsync(string fullName,string email,string password);


    Task<(bool Succeeded, string? AccessToken, DateTime? ExpiresAtUtc)>
    LoginAsync(string email, string password);
}