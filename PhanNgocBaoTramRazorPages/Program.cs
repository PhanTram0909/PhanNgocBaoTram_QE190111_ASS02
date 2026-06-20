using FUNewsManagement.DAL;
using FUNewsManagement.Repositories.Implementations;
using FUNewsManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using PhanNgocBaoTramRazorPages.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Pages
builder.Services.AddRazorPages();

// Add DbContextFactory (required for Singleton repositories)
builder.Services.AddDbContextFactory<FUNewsManagementContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Repositories as Singleton (Singleton pattern)
builder.Services.AddSingleton<ISystemAccountRepository, SystemAccountRepository>();
builder.Services.AddSingleton<INewsArticleRepository, NewsArticleRepository>();
builder.Services.AddSingleton<ICategoryRepository, CategoryRepository>();
builder.Services.AddSingleton<ITagRepository, TagRepository>();

// Add Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Add SignalR
builder.Services.AddSignalR();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Map Razor Pages with Login as default
app.MapRazorPages();
app.MapGet("/", context => {
    context.Response.Redirect("/Login");
    return Task.CompletedTask;
});

// Map SignalR Hub
app.MapHub<NewsHub>("/newsHub");

app.Run();
