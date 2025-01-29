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

    public async Task<IActionResult> Index()
    {
        IEnumerable<TextElement> elements = await _client.Select<TextElement>("test_table");
        return View(elements);
    }

    [HttpPost]
    public async Task<IActionResult> AddText()
    {

        var element = new TextElement
        {
            X = 200,
            Y = 300,
            Text = "hello"
        };

        var elm = await _client.Create("test_table", element);
        var recordId = elm.Id?.DeserializeId<string>();
        elm.ItemId = recordId;
        await _client.Update(elm);
        Console.WriteLine(recordId);
        return PartialView("_Text", elm);
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePosition(string id, float x, float y)
    {
        var elm = await _client.Select<TextElement>(("test_table", id));
        elm!.X = x;
        elm!.Y = y;
        await _client.Update(elm);
        Console.WriteLine($"Element {id} moved to X: {x}, Y: {y}");
        return Json(new { success = true });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
