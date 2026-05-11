using Microsoft.EntityFrameworkCore;
using MusicPlatform.Data;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("MusicPlatformConnection")
    ?? throw new InvalidOperationException("Connection string 'MusicPlatformConnection' not found.");

builder.Services.AddDbContext<MusicPlatformDbContext>(options => options.UseSqlServer(cs));
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Songs}/{action=Index}/{id?}");

app.Run();