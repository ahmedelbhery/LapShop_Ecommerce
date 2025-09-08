using BL;
using LapShop.Models;
using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Mvc;

namespace LapShop.Controllers
{
    public class UsersController : Controller
    {
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        public UsersController(UserManager<ApplicationUser> userManager,
                               SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        public IActionResult Login(string returnUrl)
        {
            UserModel model = new UserModel()
            {
                ReturnUrl = returnUrl
            };
            return View(model);
        }


        public async Task<IActionResult> LoginOut()
        {
           await _signInManager.SignOutAsync();
            return Redirect("~/");
        }


        public IActionResult Register()
        {
            return View(new UserModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", model);
            }
            ApplicationUser user = new ApplicationUser()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email =model.Email,
                UserName = model.Email,
            };

            try
            {
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                   var loginResult = await _signInManager.PasswordSignInAsync(user,model.Password,true,true);
                    var myUser = await _userManager.FindByEmailAsync(user.Email);
                    await _userManager.AddToRoleAsync(myUser, "Customer");
                    if (loginResult.Succeeded)
                    {
                        return Redirect("/Order/OrderSuccess");
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return View(new UserModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserModel model)
        {

            try
            {
                var myUser = await _userManager.FindByEmailAsync(model.Email);
                if (myUser == null)
                {
                    ModelState.AddModelError(string.Empty, "UserName or password is wrong");
                    return View(model);
                }

                var validPassword = await _userManager.CheckPasswordAsync(myUser, model.Password);
                if (!validPassword)
                {
                    ModelState.AddModelError(string.Empty, "password is wrong");
                    return View(model);
                }

                var loginResult = await _signInManager.PasswordSignInAsync(myUser, model.Password, true, true);
                if (loginResult.Succeeded)
                {
                    if (string.IsNullOrEmpty(model.ReturnUrl))
                    {
                        return Redirect("~/");
                    }
                    else
                    {
                        return Redirect(model.ReturnUrl);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return View(new UserModel());
        }


        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
