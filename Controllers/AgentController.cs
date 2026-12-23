using AgentDemo.Models;
using AgentDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.Text.Json;

namespace AgentDemo.Controllers;

public class AgentController(ProductAgent agent,
    ILogger<AgentController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new AgentPage());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        AgentInput input, CancellationToken ct)
    {
        var page = new AgentPage
        {
            Question = input.Question ?? ""
        };
        if (!ModelState.IsValid)
            return View(page);

        using var deadline =
            CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromMinutes(3));
        try
        {
            var result = await agent.AskAsync(
                page.Question.Trim(), deadline.Token);
            page.Answer = result.Answer;
            page.Evidence = result.Evidence;
        }
        catch (OperationCanceledException)
            when (!ct.IsCancellationRequested)
        {
            ModelState.AddModelError("",
                "The AI request timed out. Try again.");
        }
        catch (Exception ex) when (
            ex is HttpRequestException or JsonException
            or InvalidOperationException or SqliteException
            or KeyNotFoundException)
        {
            logger.LogWarning(ex, "Agent request failed.");
            ModelState.AddModelError("",
                "Could not complete the AI lookup. " +
                "Check Ollama and the database.");
        }
        return View(page);
    }
}

