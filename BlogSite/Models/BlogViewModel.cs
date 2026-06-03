namespace BlogSite.Models;

public class BlogViewModel
{
    public List<Post> Posts { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public Post? SelectedPost { get; set; }
    public Category? SelectedCategory { get; set; }
}



