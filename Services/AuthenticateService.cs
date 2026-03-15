using Microsoft.AspNetCore.Identity;

namespace AlunosApi.Services
{
    public class AuthenticateService : IAuthenticate
    {
        private readonly SignInManager<IdentityUser> _SignInManager;

        private readonly UserManager<IdentityUser> _UserManager;

        public AuthenticateService(SignInManager<IdentityUser> SignInManager, 
            UserManager<IdentityUser> UserManager)
        {
            _SignInManager = SignInManager;
            _UserManager = UserManager;
        }

        public async Task<bool> Authenticate(string email, string password)
        {
            var result= await _SignInManager.PasswordSignInAsync(email, password, false, lockoutOnFailure: false);
            return result.Succeeded;
        }

        public async Task<bool> RegisterUser(string email, string password)
        {
            var user = new IdentityUser { UserName = email, Email = email };
            var result = await _UserManager.CreateAsync(user, password);
            if(result.Succeeded)
            {
                await _SignInManager.SignInAsync(user, isPersistent: false);
            }
            return result.Succeeded;
        }   

        public async Task Logout()
        {
            await _SignInManager.SignOutAsync();
        }
    }
}
