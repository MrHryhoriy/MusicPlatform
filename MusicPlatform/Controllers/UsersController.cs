using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPlatform.Data;

namespace MusicPlatform.Controllers;

public class UsersController : Controller
{
    private readonly MusicPlatformDbContext _context;
    public UsersController(MusicPlatformDbContext context) => _context = context;

    public IActionResult Index()
    {
        return View(_context.Users.OrderBy(u => u.Id).ToList());
    }

    public IActionResult Details(int id)
    {
        var user = _context.Users
            .Include(u => u.Playlists)
            .FirstOrDefault(u => u.Id == id);

        if (user == null) return NotFound();
        return View(user);
    }
}