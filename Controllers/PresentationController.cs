using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using task6.Models;
using SurrealDb.Net;
using Microsoft.AspNetCore.Components.Web;

namespace task6.Controllers;

public class PresentationController : Controller
{
    private readonly ILogger<PresentationController> _logger;
    private readonly ISurrealDbClient _client;

    public PresentationController(ILogger<PresentationController> logger, ISurrealDbClient client)
    {
        _logger = logger;
        _client = client;
    }

    public async Task<IActionResult> List()
    {
        Request.Cookies.TryGetValue("user", out string? user);
        ViewBag.user = user;
        var pres = await _client.Select<Presentation>("pres");
        return View("List", pres.OrderByDescending(p => p.CreatedAt));
    }

    [HttpPost]
    public async Task<IActionResult> AddPresentation(string presentationTitle)
    {
        Request.Cookies.TryGetValue("user", out string? user);
        Console.WriteLine(user + "@" + presentationTitle);

        var presentation = new Presentation
        {
            Title = presentationTitle,
            User = user,
            CreatedAt = DateTime.Now.ToUniversalTime()
        };
        var presentationCreated = await _client.Create("pres", presentation);
        presentationCreated.PId = presentationCreated.Id?.DeserializeId<string>();
        await _client.Update(presentationCreated);

        return RedirectToAction("List");
    }

    public async Task<IActionResult> Detail(string id)
    {
        Request.Cookies.TryGetValue("slide", out string? currentSlide);
        var pres = await _client.Select<Presentation>(("pres", id));
        pres.TextElements = pres.TextElements.Where(p => p.Slide.ToString() == currentSlide).ToList();
        return View(pres);
    }

    [HttpPost]
    public async Task<IActionResult> AddText(string id)
    {
        Request.Cookies.TryGetValue("slide", out var slide);
        var presentation = await _client.Select<Presentation>(("pres", id));

        var textElement = new TextElement
        {
            Slide = int.Parse(slide!),
            X = 200,
            Y = 300,
            Text = "hello"
        };

        presentation?.TextElements.Add(textElement);

        await _client.Update(presentation!);

        return PartialView("_Text", textElement);
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePosition(string id, string TId, float x, float y)
    {
        var presentation = await _client.Select<Presentation>(("pres", id));

        Console.WriteLine(TId);

        for (int i = 0; i < presentation?.TextElements.Count; i++)
        {
            if (presentation.TextElements[i].TId == TId)
            {
                Console.WriteLine(presentation.TextElements[i].TId);
                presentation.TextElements[i].X = x;
                presentation.TextElements[i].Y = y;
                break;
            }
        }

        await _client.Update(presentation!);
        Console.WriteLine($"Element {TId} moved to X: {x}, Y: {y}");
        return Json(new { success = true });
    }


    [HttpPost]
    public async Task<IActionResult> AddSlide(string id)
    {
        var presentation = await _client.Select<Presentation>(("pres", id));
        presentation!.slides += 1;
        await _client.Update(presentation!);
        return Json(new { success = true });
    }

    [HttpPost]
    public IActionResult ChangeSlide(string id, string slide)
    {
        Response.Cookies.Append("slide", slide);
        return Json(new { success = true });
    }
}