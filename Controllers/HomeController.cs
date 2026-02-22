using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using task6.Models;
using SurrealDb.Net;

namespace task6.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ISurrealDbClient _client;

    public HomeController(ILogger<HomeController> logger, ISurrealDbClient client)
    {
        _logger = logger;
        _client = client;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SetPseudo(string pseudo)
    {
        if (string.IsNullOrWhiteSpace(pseudo) || pseudo.Contains('@'))
        {
            ViewBag.ErrorMessage = "Pseudo should have only lowercase english letters";
            return View("Index");
        }

        Response.Cookies.Append("user", pseudo);
        Response.Cookies.Append("slide", "1");

        return RedirectToAction("List", "Presentation");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}