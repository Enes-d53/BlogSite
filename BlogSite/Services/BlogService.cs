using BlogSite.Models;

namespace BlogSite.Services;

public class BlogService
{
    private static List<Category> _categories = new()
    {
        new Category 
        { 
            Id = 1, 
            Name = "Teknoloji", 
            Description = "Teknoloji haberleri, yenilikler ve güncel gelişmeler. Yapay zeka, IoT, bulut bilişim ve daha fazlası.",
            ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?w=800&h=400&fit=crop"
        },
        new Category 
        { 
            Id = 2, 
            Name = "Yazılım", 
            Description = "Yazılım geliştirme, programlama dilleri, framework'ler ve best practice'ler. .NET, C#, web geliştirme ve daha fazlası.",
            ImageUrl = "https://images.unsplash.com/photo-1461749280684-dccba630e2f6?w=800&h=400&fit=crop"
        },
        new Category 
        { 
            Id = 3, 
            Name = "Yaşam", 
            Description = "Günlük yaşam, kişisel gelişim, motivasyon ve ilham verici hikayeler. Hayatın her alanından deneyimler.",
            ImageUrl = "https://images.unsplash.com/photo-1522202176988-66273c2fd55f?w=800&h=400&fit=crop"
        },
        new Category 
        { 
            Id = 4, 
            Name = "Eğitim", 
            Description = "Eğitim içerikleri, öğrenme yöntemleri, online kurslar ve eğitim teknolojileri. Sürekli öğrenme ve gelişim.",
            ImageUrl = "https://images.unsplash.com/photo-1503676260728-1c00da094a0b?w=800&h=400&fit=crop"
        }
    };

    private static List<Post> _posts = new()
    {
        new Post
        {
            Id = 1,
            Title = ".NET Core MVC ile Blog Sitesi Geliştirme",
            Content = "Bu yazıda .NET Core MVC kullanarak nasıl bir blog sitesi geliştirebileceğinizi öğreneceksiniz. MVC mimarisi, routing sistemi ve view yapılandırması hakkında detaylı bilgiler bulacaksınız.",
            Author = "Ahmet Yılmaz",
            CreatedDate = DateTime.Now.AddDays(-5),
            CategoryId = 2,
            ImageUrl = "https://images.unsplash.com/photo-1555066931-4365d14bab8c?w=800&h=400&fit=crop"
        },
        new Post
        {
            Id = 2,
            Title = "Bootstrap ile Responsive Tasarım",
            Content = "Bootstrap kullanarak modern ve responsive web siteleri nasıl tasarlanır? Grid sistemi, component'ler ve utility class'ları hakkında pratik örnekler.",
            Author = "Mehmet Demir",
            CreatedDate = DateTime.Now.AddDays(-3),
            CategoryId = 1,
            ImageUrl = "https://images.unsplash.com/photo-1551650975-87deedd944c3?w=800&h=400&fit=crop"
        },
        new Post
        {
            Id = 3,
            Title = "C# Programlama Dili Temelleri",
            Content = "C# programlama dilinin temel kavramları, syntax yapısı ve object-oriented programming prensipleri. Başlangıç seviyesinden ileri seviyeye kadar kapsamlı bir rehber.",
            Author = "Ayşe Kaya",
            CreatedDate = DateTime.Now.AddDays(-1),
            CategoryId = 2,
            ImageUrl = "https://images.unsplash.com/photo-1461749280684-dccba630e2f6?w=800&h=400&fit=crop"
        },
        new Post
        {
            Id = 4,
            Title = "Web Geliştirme İçin İpuçları",
            Content = "Web geliştirme sürecinde dikkat edilmesi gereken önemli noktalar, best practice'ler ve yaygın hatalardan kaçınma yöntemleri.",
            Author = "Fatma Şahin",
            CreatedDate = DateTime.Now.AddHours(-12),
            CategoryId = 1,
            ImageUrl = "https://images.unsplash.com/photo-1498050108023-c5249f4df085?w=800&h=400&fit=crop"
        },
        new Post
        {
            Id = 5,
            Title = "Verimli Çalışma Alışkanlıkları",
            Content = "Günlük hayatta verimliliği artırmak için uygulanabilecek pratik yöntemler. Zaman yönetimi, odaklanma teknikleri ve iş-yaşam dengesi hakkında ipuçları. Daha üretken bir yaşam için öneriler.",
            Author = "Zeynep Arslan",
            CreatedDate = DateTime.Now.AddDays(-2),
            CategoryId = 3,
            ImageUrl = "https://images.unsplash.com/photo-1521791136064-7986c2920216?w=800&h=400&fit=crop"
        },
        new Post
        {
            Id = 6,
            Title = "Kişisel Gelişim ve Motivasyon",
            Content = "Kendinizi geliştirmek ve hedeflerinize ulaşmak için motivasyon teknikleri. Başarı hikayeleri, kişisel gelişim kitapları ve pratik öneriler. Hayatınızda pozitif değişiklikler yapmak için rehber.",
            Author = "Can Öztürk",
            CreatedDate = DateTime.Now.AddDays(-4),
            CategoryId = 3,
            ImageUrl = "https://images.unsplash.com/photo-1506126613408-eca07ce68773?w=800&h=400&fit=crop"
        },
        new Post
        {
            Id = 7,
            Title = "Online Eğitim Platformları ve Kaynaklar",
            Content = "En iyi online eğitim platformları, ücretsiz kurslar ve öğrenme kaynakları. Yazılım geliştirmeden kişisel gelişime kadar geniş bir yelpazede eğitim fırsatları. Kendinizi geliştirmek için doğru kaynakları bulma rehberi.",
            Author = "Elif Yıldız",
            CreatedDate = DateTime.Now.AddDays(-6),
            CategoryId = 4,
            ImageUrl = "https://images.unsplash.com/photo-1434030216411-0b793f4b4173?w=800&h=400&fit=crop"
        },
        new Post
        {
            Id = 8,
            Title = "Etkili Öğrenme Teknikleri",
            Content = "Bilimsel olarak kanıtlanmış öğrenme yöntemleri ve hafıza teknikleri. Yeni bir beceri öğrenirken kullanabileceğiniz pratik stratejiler. Spaced repetition, active recall ve diğer etkili öğrenme teknikleri hakkında detaylı bilgiler.",
            Author = "Burak Kaya",
            CreatedDate = DateTime.Now.AddDays(-7),
            CategoryId = 4,
            ImageUrl = "https://images.unsplash.com/photo-1522202176988-66273c2fd55f?w=800&h=400&fit=crop"
        }
    };

    public List<Post> GetAllPosts()
    {
        return _posts.OrderByDescending(p => p.CreatedDate).ToList();
    }

    public Post? GetPostById(int id)
    {
        return _posts.FirstOrDefault(p => p.Id == id);
    }

    public List<Category> GetAllCategories()
    {
        return _categories;
    }

    public Category? GetCategoryById(int id)
    {
        return _categories.FirstOrDefault(c => c.Id == id);
    }

    public List<Post> GetPostsByCategory(int categoryId)
    {
        return _posts.Where(p => p.CategoryId == categoryId)
                    .OrderByDescending(p => p.CreatedDate)
                    .ToList();
    }

    public int GetPostCountByCategory(int categoryId)
    {
        return _posts.Count(p => p.CategoryId == categoryId);
    }

    public void AddPost(Post post)
    {
        post.Id = _posts.Count > 0 ? _posts.Max(p => p.Id) + 1 : 1;
        post.CreatedDate = DateTime.Now;
        _posts.Add(post);
    }

    public List<Post> SearchPosts(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return new List<Post>();
        }

        var term = searchTerm.ToLowerInvariant().Trim();
        
        var results = _posts.Where(p =>
            p.Title.ToLowerInvariant().Contains(term) ||
            p.Content.ToLowerInvariant().Contains(term) ||
            p.Author.ToLowerInvariant().Contains(term)
        ).ToList();

        foreach (var post in results)
        {
            if (post.Category == null)
            {
                post.Category = GetCategoryById(post.CategoryId);
            }
        }

        return results.OrderByDescending(p => p.CreatedDate).ToList();
    }
}

