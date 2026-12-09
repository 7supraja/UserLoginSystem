using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserLoginSystem.Data;

namespace UserLoginSystem.Controllers;

[Authorize]
public class DashboardController : Controller
{
    public readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (User is null)
        {
            return Challenge();
        }

        return View(user);
    }
}