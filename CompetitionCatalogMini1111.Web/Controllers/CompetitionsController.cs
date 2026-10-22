using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CompetitionCatalogMini1111.Data;
using CompetitionCatalogMini1111.Data.Entities;

namespace CompetitionCatalogMini1111.Web.Controllers;

public class CompetitionsController : Controller
{
    private readonly CompetitionDbContext _context;

    public CompetitionsController(CompetitionDbContext context)
    {
        _context = context;
    }

    // GET: /Competitions
    public async Task<IActionResult> Index()
    {
        var competitions = await _context.Competitions
            .Include(c => c.Registrations)
            .ToListAsync();

        return View(competitions);
    }

    // GET: /Competitions/Details/5
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null) return NotFound();

        var competition = await _context.Competitions
            .Include(c => c.Registrations)
                .ThenInclude(r => r.Participant)
            .FirstOrDefaultAsync(c => c.CompetitionId == id);

        if (competition == null) return NotFound();

        return View(competition);
    }

    // GET: /Competitions/Create
    public IActionResult Create() => View();

    // POST: /Competitions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Competition competition)
    {
        if (ModelState.IsValid)
        {
            competition.CompetitionId = Guid.NewGuid();
            _context.Add(competition);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(competition);
    }
}