using Demo.DataAccess.Models.IdentityModel;
using Demo.Presentation.Helper;
using Demo.Presentation.Utilities;
using Demo.Presentation.ViewModels.IdentityViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Demo.Presentation.Controllers
{
    public class AccountController(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager, IMailService _mailService, ISmsService _smsService) : Controller
    {
        #region Register

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterViewModel registerView)
        {
            if (!ModelState.IsValid) return View(registerView);
            var user = new ApplicationUser()
            {
                FirstName = registerView.FirstName,
                LastName = registerView.LastName,
                UserName = registerView.UserName,
                Email = registerView.Email
            };
            var result = _userManager.CreateAsync(user, registerView.Password).Result;
            if (result.Succeeded)
                return RedirectToAction("Login");
            else
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(registerView);
            }
        }
        #endregion Register

        #region Login

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(LoginViewModel loginView)
        {
            if (!ModelState.IsValid) return View();
            var user = _userManager.FindByEmailAsync(loginView.Email).Result;
            if (user is not null)
            {
                bool flag = _userManager.CheckPasswordAsync(user, loginView.Password).Result;
                if (flag)
                {
                    var result = _signInManager.PasswordSignInAsync(user, loginView.Password, loginView.RememberMe, false).Result;
                    if (result.IsNotAllowed)
                        ModelState.AddModelError(string.Empty, "Not Allowed To Login");
                    else if (result.IsLockedOut)
                        ModelState.AddModelError(string.Empty, "Your Acount is Locked");
                    else if (result.Succeeded)
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid Login");
            }
            return View(loginView);
        }

        public IActionResult GoogleLogin()
        {
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", Url.Action("GoogleResponse"));
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);

            #region كود السيشن
            //var prop = new AuthenticationProperties { RedirectUri = Url.Action("GoogleResponse") };
            //return Challenge(prop, GoogleDefaults.AuthenticationScheme);
            #endregion
        }

        public async Task<IActionResult> GoogleResponse()
        {
            #region كود محسن 
            var info = await _signInManager.GetExternalLoginInfoAsync();

            if (info == null)
                return RedirectToAction(nameof(Login));

            var signInResult = await _signInManager.ExternalLoginSignInAsync(
                info.LoginProvider,
                info.ProviderKey,
                isPersistent: false);

            if (signInResult.Succeeded)
                return RedirectToAction(nameof(HomeController.Index), "Home");

            var email = info.Principal.FindFirstValue(ClaimTypes.Email)
                     ?? info.Principal.FindFirstValue("email");

            if (email == null)
                return RedirectToAction(nameof(Login));

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                // 🧠 نجيب الاسم من Google
                var firstName = info.Principal.FindFirstValue(ClaimTypes.GivenName);
                var lastName = info.Principal.FindFirstValue(ClaimTypes.Surname);

                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName ?? "Google",
                    LastName = lastName ?? "User"
                };

                var createResult = await _userManager.CreateAsync(user);

                if (!createResult.Succeeded)
                    return RedirectToAction(nameof(Login));

                // 🔥 مهم جدًا
                await _userManager.AddLoginAsync(user, info);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            return RedirectToAction(nameof(HomeController.Index), "Home");
            #endregion

            #region كود السيشن
            //var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

            //var claims = result.Principal.Identities.FirstOrDefault().Claims.Select(c => new
            //{
            //    c.Issuer,
            //    c.OriginalIssuer,
            //    c.Type,
            //    c.Value
            //});

            //return RedirectToAction("Index", "Home");
            #endregion

        }

        #endregion Login

        //Logout
        [HttpGet]
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult ForgetPassword() => View();

        [HttpPost]
        public async Task<IActionResult> SendResetPasswordLink(ForgetPasswordViewModel forgetPassword)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(forgetPassword.Email);
                if (user is not null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var ResetPasseordLink = Url.Action("ResetPassword", "Account", new { email = forgetPassword.Email, token }, Request.Scheme);
                    var email = new Email()
                    {
                        To = forgetPassword.Email,
                        Subject = "Reset Password",
                        Body = ResetPasseordLink?.ToString() ?? string.Empty
                    };
                    await _mailService.Send(email);
                    return RedirectToAction(nameof(CheckYourInbox));
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid Email Address");
            return View("ForgetPassword", forgetPassword);
        }




        [HttpPost]
        public async Task<IActionResult> SendResetPasswordLinkSMS(ForgetPasswordViewModel forgetPassword)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(forgetPassword.Email);
                if (user is not null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var ResetPasseordLink = Url.Action("ResetPassword", "Account", new { email = forgetPassword.Email, token }, Request.Scheme);
                    var SmsMessage = new SmsMessage()
                    {
                        PhoneNumber = user.PhoneNumber ?? string.Empty,
                        Body = ResetPasseordLink?.ToString() ?? string.Empty
                    };
                    await _smsService.SendSms(SmsMessage);
                    return Ok("SMS sent successfully.");
                }
            }
            ModelState.AddModelError(string.Empty, "Invalid Email Address");
            return View("ForgetPassword", forgetPassword);
        }





        [HttpGet]
        public IActionResult CheckYourInbox() => View();

        [HttpGet]
        public IActionResult ResetPassword(string email, string Token)
        {
            TempData["email"] = email;
            TempData["token"] = Token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM resetPassword)
        {
            if (!ModelState.IsValid) return View(resetPassword);
            string email = TempData["email"] as string ?? string.Empty;
            string token = TempData["token"] as string ?? string.Empty;
            var User = await _userManager.FindByEmailAsync(email);
            if (User is not null)
            {
                var result = await _userManager.ResetPasswordAsync(User, token, resetPassword.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("Login");
                }
                else
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(nameof(ResetPassword), resetPassword);
        }
    }
}