using System.ComponentModel.DataAnnotations;

namespace BlogSite.Models;

public class PostCreateViewModel
{
    [Required(ErrorMessage = "Başlık gereklidir")]
    [Display(Name = "Başlık")]
    [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "İçerik gereklidir")]
    [Display(Name = "İçerik")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar adı gereklidir")]
    [Display(Name = "Yazar")]
    [StringLength(100, ErrorMessage = "Yazar adı en fazla 100 karakter olabilir")]
    public string Author { get; set; } = string.Empty;

    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    [Display(Name = "Görsel URL")]
    [Url(ErrorMessage = "Geçerli bir URL giriniz")]
    public string? ImageUrl { get; set; }
}

