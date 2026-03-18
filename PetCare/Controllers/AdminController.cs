using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class AdminController : Controller
{
    [Authorize(Roles = "Admin")]
    // GET: /Admin
    public IActionResult Index()
    {
        return RedirectToAction("Dashboard");
    }
    // GET: /Admin/Dashboard
    public IActionResult Dashboard()
    {
        return View();
    }
}