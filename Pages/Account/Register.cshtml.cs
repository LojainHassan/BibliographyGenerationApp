using BibliographyGenerationApp.Contracts.Account;
using BibliographyGenerationApp.DTOs.Account;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Principal;

namespace BibliographyGenerationApp.Pages.Account;

public class RegisterModel : PageModel
{
    [BindProperty]
   public RegisterDto input { get; set; }
    private  readonly IIdentityService _identityService;
    public RegisterModel(IIdentityService identityService)
      {
                _identityService = identityService;
   }
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var result = await _identityService.RegisterAsync(input);
        if (result.Succeeded)
        {
            return RedirectToPage("/Account/Login");
        }
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return Page();
    }
}
