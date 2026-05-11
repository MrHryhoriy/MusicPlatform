using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicPlatform.Data;

namespace MusicPlatform.Controllers;

public class AuthorsController : Controller
{
    private readonly MusicPlatformDbContext _context;
    public AuthorsController(MusicPlatformDbContext context) => _context = context;

    public IActionResult Index()
    {
        return View(_context.Authors.OrderBy(a => a.Id).ToList());
    }

    public IActionResult Details(int id)
    {
        var author = _context.Authors
            .Include(a => a.Albums)
            .Include(a => a.Songs)
            .FirstOrDefault(a => a.Id == id);

        if (author == null) return NotFound();
        return View(author);
    }
}