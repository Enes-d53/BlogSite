using Microsoft.AspNetCore.Mvc;
using BlogSite.Models;
using BlogSite.Services;

namespace BlogSite.Controllers;

public class BlogController : Controller
{
    private readonly BlogService _blogService;
    private readonly ILogger<BlogController> _logger;

    public BlogController(BlogService blogService, ILogger<BlogController> logger)
    {
        _blogService = blogService;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var viewModel = new BlogViewModel
        {
            Posts = _blogService.GetAllPosts(),
            Categories = _blogService.GetAllCategories()
        };
        return View(viewModel);
    }

    [Route("blog/yazi/{id:int}")]
    public IActionResult Details(int id)
    {
        var post = _blogService.GetPostById(id);
        if (post == null)
        {
            return NotFound();
        }

        var category = _blogService.GetCategoryById(post.CategoryId);
        post.Category = category;

        var viewModel = new BlogViewModel
        {
            SelectedPost = post,
            Categories = _blogService.GetAllCategories()
        };

        return View(viewModel);
    }

    [Route("blog/kategori/{categoryId:int}")]
    public IActionResult Category(int categoryId)
    {
        var category = _blogService.GetCategoryById(categoryId);
        if (category == null)
        {
            return NotFound();
        }

        var posts = _blogService.GetPostsByCategory(categoryId);
        foreach (var post in posts)
        {
            post.Category = category;
        }

        var viewModel = new BlogViewModel
        {
            Posts = posts,
            SelectedCategory = category,
            Categories = _blogService.GetAllCategories()
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var viewModel = new PostCreateViewModel();
        ViewBag.Categories = _blogService.GetAllCategories();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PostCreateViewModel model)
    {
        if (model.CategoryId <= 0)
        {
            ModelState.AddModelError("CategoryId", "Lütfen bir kategori seçiniz");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _blogService.GetAllCategories();
            return View(model);
        }

        
        ViewBag.SuccessMessage = "Kontrol Amacıyla Gönderilmiştir";
        ViewBag.Categories = _blogService.GetAllCategories();
        
        
        model = new PostCreateViewModel();
        
        return View(model);
    }

    [HttpGet]
    [Route("arama")]
    public IActionResult Search(string q)
    {
        var searchTerm = q ?? string.Empty;
        var posts = new List<Post>();
        
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            posts = _blogService.SearchPosts(searchTerm);
        }

        var viewModel = new BlogViewModel
        {
            Posts = posts,
            Categories = _blogService.GetAllCategories()
        };

        ViewBag.SearchTerm = searchTerm;
        ViewBag.ResultCount = posts.Count;

        return View(viewModel);
    }
}

