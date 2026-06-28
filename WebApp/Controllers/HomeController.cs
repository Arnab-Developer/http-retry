using Microsoft.AspNetCore.Mvc;
using Polly.Registry;
using System.Diagnostics;
using WebApp.Models;

namespace WebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly HttpClient _httpClient;
    private readonly ResiliencePipelineProvider<string> _pipelineProvider;

    public HomeController(
        ILogger<HomeController> logger, 
        HttpClient httpClient,
        ResiliencePipelineProvider<string> pipelineProvider)
    {
        _logger = logger;
        _httpClient = httpClient;
        _pipelineProvider = pipelineProvider;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var pipeline = _pipelineProvider.GetPipeline("default");

        await pipeline
            .ExecuteAsync(async ct =>
            {
                Console.WriteLine("calling the api");
                var url = "http://localhost:5278/weatherforecast";
                using var response = await _httpClient.GetAsync(url, ct).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
            }, ct)
            .ConfigureAwait(false);

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
