using BibliographyGenerationApp.DTOs.Account;
using Microsoft.AspNetCore.Identity;

namespace BibliographyGenerationApp.Contracts.Account;

public interface IIdentityService
{
    Task<IdentityResult> RegisterAsync(RegisterDto dto);
}
