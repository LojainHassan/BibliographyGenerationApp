using BibliographyGenerationApp.Contracts.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BibliographyGenerationApp.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginDto LoginDto { get; set; }
        private readonly UserManager<IdentityUser> _userManager;
        public LoginModel( UserManager<IdentityUser> userManager)
         {
            _userManager = userManager;
         }
        public async Task<IActionResult> OnGet()
        {
            return Page();
        }
        public async Task<IActionResult> OnPost()
        {
            var newUser = LoginDto;

            var entityUser = new IdentityUser
            {
                UserName = newUser.UserName,
                Email = newUser.UserName
            };
            var result = await _userManager.CreateAsync(
                entityUser,
                newUser.Password
            );

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return Page();
            }
            return Page();
        }
    }
}
