using BlogSite.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<BlogService>();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();


app.MapControllerRoute(
    name: "search",
    pattern: "arama",
    defaults: new { controller = "Blog", action = "Search" });

app.MapControllerRoute(
    name: "blogPost",
    pattern: "blog/yazi/{id:int}",
    defaults: new { controller = "Blog", action = "Details" });

app.MapControllerRoute(
    name: "blogCategory",
    pattern: "blog/kategori/{categoryId:int}",
    defaults: new { controller = "Blog", action = "Category" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
