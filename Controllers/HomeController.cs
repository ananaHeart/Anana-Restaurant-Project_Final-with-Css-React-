using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Anana_Restaurant.Models;


namespace Anana_Restaurant.Controllers;

public class HomeController : Controller
{
    private static List<string> _activities = new List<string>();
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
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

    [HttpGet("api/activity")]
    public JsonResult GetRecentActivity()
    {
        return Json(_activities);
    }
    
     public static void AddActivity(string message)
    {
        _activities.Insert(0, message); // Add to the top
        if (_activities.Count > 5) // Keep only the last 5
        {
            _activities = _activities.Take(5).ToList();
        }
    }
}
