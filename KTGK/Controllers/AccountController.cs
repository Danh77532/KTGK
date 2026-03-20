using System.Security.Claims;
using System.Text.RegularExpressions;
using KTGK.Constants;
using KTGK.Models;
using KTGK.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KTGK.Controllers;

[Route("account")]
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [AllowAnonymous]
    [HttpGet("register")]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Username.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, RoleNames.Student);
            await _signInManager.SignInAsync(user, isPersistent: false);

            TempData["StatusMessage"] = "Dang ky tai khoan thanh cong.";
            return RedirectToAction("Index", "Home");
        }

        AddErrors(result);
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet("login")]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        return View(await BuildLoginViewModelAsync(returnUrl));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        model.ExternalProviders = await GetExternalProvidersAsync();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var loginValue = model.Username.Trim();
        var user = await _userManager.FindByNameAsync(loginValue)
            ?? await _userManager.FindByEmailAsync(loginValue);

        if (user is null || string.IsNullOrWhiteSpace(user.UserName))
        {
            ModelState.AddModelError(string.Empty, "Ten dang nhap hoac mat khau khong dung.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user.UserName,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            TempData["StatusMessage"] = "Dang nhap thanh cong.";
            return Redirect("~/");
        }

        ModelState.AddModelError(string.Empty, "Ten dang nhap hoac mat khau khong dung.");
        return View(model);
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["StatusMessage"] = "Da dang xuat.";
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpPost("external-login")]
    [ValidateAntiForgeryToken]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
        var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return Challenge(properties, provider);
    }

    [AllowAnonymous]
    [HttpGet("external-login-callback")]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        returnUrl ??= Url.Action("Index", "Home");

        if (!string.IsNullOrWhiteSpace(remoteError))
        {
            ModelState.AddModelError(string.Empty, $"Google authentication failed: {remoteError}");
            return View("Login", await BuildLoginViewModelAsync(returnUrl));
        }

        var info = await _signInManager.GetExternalLoginInfoAsync();

        if (info is null)
        {
            ModelState.AddModelError(string.Empty, "Khong the tai thong tin dang nhap ngoai.");
            return View("Login", await BuildLoginViewModelAsync(returnUrl));
        }

        var signInResult = await _signInManager.ExternalLoginSignInAsync(
            info.LoginProvider,
            info.ProviderKey,
            isPersistent: false,
            bypassTwoFactor: true);

        if (signInResult.Succeeded)
        {
            return RedirectToLocal(returnUrl);
        }

        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        var user = string.IsNullOrWhiteSpace(email)
            ? null
            : await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            var userNameSeed = email?.Split('@')[0] ?? info.Principal.Identity?.Name ?? "googleuser";
            var uniqueUserName = await GenerateUniqueUserNameAsync(userNameSeed);

            user = new ApplicationUser
            {
                UserName = uniqueUserName,
                Email = email,
                EmailConfirmed = !string.IsNullOrWhiteSpace(email)
            };

            var createResult = await _userManager.CreateAsync(user);

            if (!createResult.Succeeded)
            {
                AddErrors(createResult);
                return View("Login", await BuildLoginViewModelAsync(returnUrl));
            }
        }

        var addLoginResult = await _userManager.AddLoginAsync(user, info);

        if (!addLoginResult.Succeeded)
        {
            AddErrors(addLoginResult);
            return View("Login", await BuildLoginViewModelAsync(returnUrl));
        }

        if (!await _userManager.IsInRoleAsync(user, RoleNames.Student))
        {
            await _userManager.AddToRoleAsync(user, RoleNames.Student);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        TempData["StatusMessage"] = "Dang nhap bang Google thanh cong.";
        return RedirectToLocal(returnUrl);
    }

    [HttpGet("access-denied")]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private async Task<LoginViewModel> BuildLoginViewModelAsync(string? returnUrl)
    {
        return new LoginViewModel
        {
            ReturnUrl = returnUrl ?? string.Empty,
            ExternalProviders = await GetExternalProvidersAsync()
        };
    }

    private async Task<IReadOnlyCollection<ExternalLoginProviderViewModel>> GetExternalProvidersAsync()
    {
        var providers = await _signInManager.GetExternalAuthenticationSchemesAsync();

        return providers
            .Select(provider => new ExternalLoginProviderViewModel
            {
                Name = provider.Name,
                DisplayName = provider.DisplayName ?? provider.Name
            })
            .ToList();
    }

    private async Task<string> GenerateUniqueUserNameAsync(string seed)
    {
        var baseName = Regex.Replace(seed.Trim().ToLowerInvariant(), "[^a-z0-9]", string.Empty);
        baseName = string.IsNullOrWhiteSpace(baseName) ? "student" : baseName;

        var candidate = baseName;
        var suffix = 1;

        while (await _userManager.FindByNameAsync(candidate) is not null)
        {
            candidate = $"{baseName}{suffix++}";
        }

        return candidate;
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
