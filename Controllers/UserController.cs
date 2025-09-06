using EvaluaciónII.Services;
using Microsoft.AspNetCore.Mvc;

public class UserController : Controller
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    // Página principal con lista de usuarios
    public async Task<IActionResult> Index(int page = 1)
    {
        int resultsPerPage = 10;
        var usersResponse = await _userService.GetUsersAsync(page, resultsPerPage);

        if (usersResponse?.Results == null || usersResponse.Results.Length == 0)
        {
            ViewBag.ErrorMessage = "No se encontraron usuarios.";
            return View();
        }

        return View(usersResponse.Results);
    }

    // Página de detalles del usuario
    public async Task<IActionResult> Details(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            return NotFound();  // Si no hay ID, retornamos "Not Found"
        }

        var user = await _userService.GetUserDetailsAsync(email);

        if (user == null)
        {
            return NotFound();  // Si no se encuentra el usuario, retornamos "Not Found"
        }

        return View(user);
    }

}
