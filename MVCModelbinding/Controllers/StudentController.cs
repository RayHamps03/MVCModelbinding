using Microsoft.AspNetCore.Mvc;

namespace MVCModelbinding.Controllers;

public class StudentController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult NewStudent()
    {
        return View();
    }
}
