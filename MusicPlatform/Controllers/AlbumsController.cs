using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPlatform.Data;

namespace MusicPlatform.Controllers;

public class AlbumsController : Controller
{
    private readonly MusicPlatformDbContext _context;
    public AlbumsController(MusicPlatformDbContext context) => _context = context;

    public IActionResult Index()
    {
        var albums = _context.Albums
            .Include(a => a.Author)
            .OrderBy(a => a.Id)
            .ToList();

        return View(albums);
    }

    public IActionResult Details(int id)
    {
        var album = _context.Albums
            .Include(a => a.Author)
            .Include(a => a.Songs)
            .FirstOrDefault(a => a.Id == id);

        if (album == null) return NotFound();
        return View(album);
    }
}