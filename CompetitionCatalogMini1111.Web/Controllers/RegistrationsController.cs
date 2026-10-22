using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CompetitionCatalogMini1111.Data;
using CompetitionCatalogMini1111.Data.Entities;

namespace CompetitionCatalogMini1111.Web.Controllers;

public class RegistrationsController : Controller
{
    private readonly CompetitionDbContext _context;

    public RegistrationsController(CompetitionDbContext context)
    {
        _context = context;
    }

    // GET: /Registrations/Create
    public IActionResult Create()
    {
        ViewData["CompetitionId"] = new SelectList(_context.Competitions, "CompetitionId", "Title");
        ViewData["ParticipantId"] = new SelectList(_context.Participants, "ParticipantId", "FullName");
        return View();
    }

    // POST: /Registrations/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Registration registration)
    {
        if (ModelState.IsValid)
        {
            registration.RegistrationId = Guid.NewGuid();
            registration.RegistrationDate = DateTime.Now;

            _context.Add(registration);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Competitions");
        }

        ViewData["CompetitionId"] = new SelectList(_context.Competitions, "CompetitionId", "Title", registration.CompetitionId);
        ViewData["ParticipantId"] = new SelectList(_context.Participants, "ParticipantId", "FullName", registration.ParticipantId);
        return View(registration);
    }
}