using Microsoft.AspNetCore.Mvc;

namespace BlogSite.Controllers;

public class ContactController : Controller
{
    private readonly ILogger<ContactController> _logger;

    public ContactController(ILogger<ContactController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(string name, string email, string message)
    {
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(message))
        {
            ViewBag.Error = "Tüm alanlar doldurulmalıdır.";
            return View();
        }

        ViewBag.Success = "Mesajınız başarıyla gönderildi!";
        return View();
    }
}



