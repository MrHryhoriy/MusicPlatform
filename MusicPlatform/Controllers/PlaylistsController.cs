using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPlatform.Data;

namespace MusicPlatform.Controllers;

public class PlaylistsController : Controller
{
    private readonly MusicPlatformDbContext _context;
    public PlaylistsController(MusicPlatformDbContext context) => _context = context;

    public IActionResult Index()
    {
        var playlists = _context.Playlists
            .Include(p => p.User)
            .OrderBy(p => p.Id)
            .ToList();

        return View(playlists);
    }

    public IActionResult Details(int id)
    {
        var playlist = _context.Playlists
            .Include(p => p.User)
            .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                    .ThenInclude(s => s.Author)
            .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                    .ThenInclude(s => s.Album)
            .FirstOrDefault(p => p.Id == id);

        if (playlist == null) return NotFound();
        return View(playlist);
    }
}