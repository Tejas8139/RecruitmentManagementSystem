using Microsoft.AspNetCore.Identity;
using RMS.Application.Interfaces.Services;

namespace RMS.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public IdentityService(UserManager<ApplicationUser> userManager, JwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }


    public async Task<(bool Succeeded, string? UserId, string[] Errors)>
        CreateCandidateAsync(string fullName,string email,string password)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser != null)
        {
            return (false,null,["Email is already registered."]);
        }

        var user = new ApplicationUser
        {
            FullName = fullName,
            UserName = email,
            Email = email
        };

        var result = await _userManager.CreateAsync(user,password);

        if (!result.Succeeded)
        {
            return (false,null,result.Errors.Select(x => x.Description).ToArray()
            );
        }

        var roleResult =await _userManager.AddToRoleAsync(user,"Candidate");

        if (!roleResult.Succeeded)
        {
            // Best-effort cleanup for this initial implementation.
            await _userManager.DeleteAsync(user);

            return (false,null,roleResult.Errors.Select(x => x.Description).ToArray());
        }
        return (true, user.Id, []);
    }

    public async Task<
    (bool Succeeded, string? AccessToken, DateTime? ExpiresAtUtc)>
    LoginAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return (false, null, null);

        if (await _userManager.IsLockedOutAsync(user))
            return (false, null, null);

        var passwordValid = await _userManager.CheckPasswordAsync(
            user,
            password);

        if (!passwordValid)
        {
            var failureResult = await _userManager.AccessFailedAsync(user);

            if (!failureResult.Succeeded)
                return (false, null, null);

            return (false, null, null);
        }

        var resetResult =
            await _userManager.ResetAccessFailedCountAsync(user);

        if (!resetResult.Succeeded)
            return (false, null, null);

        var roles = await _userManager.GetRolesAsync(user);

        var token = _jwtTokenGenerator.GenerateToken(
            user,
            roles);

        return (true, token.Token, token.ExpiresAtUtc);
    }
}