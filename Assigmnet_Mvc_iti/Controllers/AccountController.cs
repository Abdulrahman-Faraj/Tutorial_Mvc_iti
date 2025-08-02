using System.Security.Claims;
using Assigmnet_Mvc_iti.Models;
using Assigmnet_Mvc_iti.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Assigmnet_Mvc_iti.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        public AccountController(
            UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;

        }
        [HttpGet]
        public IActionResult Register()
        {

            return View();
        }
        public async Task<IActionResult> SaveRegister(RegisterUserViewModel UserViewModel)
        {
            if (ModelState.IsValid)
            {
                //mapping
                ApplicationUser appUser = new ApplicationUser();
                appUser.Address = UserViewModel.Address;
                appUser.UserName = UserViewModel.UserName;
                appUser.PasswordHash = UserViewModel.Password;
                //savedatabase
                //UserManager<ApplicationUser> manager = new UserManager<ApplicationUser>();//inject
                IdentityResult result = await userManager.CreateAsync(appUser, UserViewModel.Password);
                if (result.Succeeded)
                {
                    //assign to role
                    await userManager.AddToRoleAsync(appUser, "Admin");//test
                    //cookie
                    //SignInManager<ApplicationUser> sign = new SignInManager<ApplicationUser>(); // inject
                    await signInManager.SignInAsync(appUser, false);
                    return RedirectToAction("Index", "Department");

                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

            }
            return View("Register", UserViewModel);
        }
        public IActionResult Login()
        {
            return View("Login");
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]//request.form[_RequestVerificationToken]
        public async Task<IActionResult> SaveLogin(LoginUserViewModel userViewModel)
        {

            if (ModelState.IsValid)
            {
                //check found
                ApplicationUser appUser = await userManager.FindByNameAsync(userViewModel.Name);
                if (appUser != null)
                {
                    bool found = await userManager.CheckPasswordAsync(appUser, userViewModel.Password);
                    if (found)
                    {
                        List<Claim> claims = new List<Claim>();
                        claims.Add(new Claim("userAddress",appUser.Address));
                        //cookie
                        //await signInManager.SignInAsync(appUser, userViewModel.RememberMe);
                        await signInManager.SignInWithClaimsAsync(appUser, userViewModel.RememberMe,claims);
                        return RedirectToAction("Index", "Department");
                    }
                }
                ModelState.AddModelError("", "UserName Or Password Wrong");
                //create cookie
            }
            return View("Login", userViewModel);
        }
        public async Task<IActionResult> SignOut()
        {
            await signInManager.SignOutAsync();
            //return View("Login");
            return RedirectToAction("Index", "Home");
        }
    }
}
