using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BlogSite.Models;
using BlogSite.Services;

namespace BlogSite.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly BlogService _blogService;

    public HomeController(ILogger<HomeController> logger, BlogService blogService)
    {
        _logger = logger;
        _blogService = blogService;
    }

    public IActionResult Index()
    {
        var recentPosts = _blogService.GetAllPosts().Take(3).ToList();
        var categories = _blogService.GetAllCategories();
        
        var viewModel = new BlogViewModel
        {
            Posts = recentPosts,
            Categories = categories
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
