using BibliographyGenerationApp.Contracts.Account;
using BibliographyGenerationApp.DTOs.Account;
using Microsoft.AspNetCore.Identity;

namespace BibliographyGenerationApp.Services.Account;

public class IdentityService : IIdentityService
{
    private readonly UserManager<IdentityUser> _userManager;

    public IdentityService(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }
    public async Task<IdentityResult> RegisterAsync(RegisterDto input)
    {
        var existingUser = await _userManager.FindByEmailAsync(input.Email);

        if (existingUser != null)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "DuplicateEmail",
                Description = "This email address is already registered."
            });
        }

        var user = new IdentityUser
        {
            UserName = input.UserName,
            Email = input.Email
        };

        return await _userManager.CreateAsync(user, input.Password);
    }
}
