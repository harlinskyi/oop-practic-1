using Microsoft.AspNetCore.Mvc;

public class ProfileController : Controller
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    // Завдання 4: Список усіх користувачів
    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllUsersAsync();
        return View(users);
    }

    // Завдання 5: Деталі за ID
    public async Task<IActionResult> Details(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null) return NotFound();
        return View(user);
    }

    // Завдання 6: Використання ViewModel
    public async Task<IActionResult> Summary(int id)
    {
        var userVm = await _userService.GetUserViewModelByIdAsync(id);
        if (userVm == null) return NotFound();
        return View(userVm);
    }
}