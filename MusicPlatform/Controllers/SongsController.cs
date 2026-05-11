using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPlatform.Data;

namespace MusicPlatform.Controllers;

public class SongsController : Controller
{
    private readonly MusicPlatformDbContext _context;
    public SongsController(MusicPlatformDbContext context) => _context = context;

    public IActionResult Index()
    {
        var songs = _context.Songs
            .Include(s => s.Author)
            .Include(s => s.Album)
            .OrderBy(s => s.Id)
            .ToList();

        return View(songs);
    }

    public IActionResult Details(int id)
    {
        var song = _context.Songs
            .Include(s => s.Author)
            .Include(s => s.Album)
            .FirstOrDefault(s => s.Id == id);

        if (song == null) return NotFound();
        return View(song);
    }
}