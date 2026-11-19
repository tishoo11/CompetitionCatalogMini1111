using CompetitionCatalogMini1111.Services.Contracts;
using CompetitionCatalogMini1111.Services.DTOs.Competitions;
using CompetitionCatalogMini11.Web.ViewModels.Competitions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetitionCatalogMini11.Web.Controllers
{
    public class CompetitionsController : Controller
    {
        private readonly ICompetitionService _competitionService;
        private readonly ISubjectService _subjectService;

        public CompetitionsController(ICompetitionService competitionService, ISubjectService subjectService)
        {
            _competitionService = competitionService;
            _subjectService = subjectService;
        }

        // GET: /Competitions?search=...&subjectId=...
        public async Task<IActionResult> Index(string? search, Guid? subjectId)
        {
            var model = new CompetitionsIndexViewModel
            {
                Search = search,
                SubjectId = subjectId,
                Competitions = await _competitionService.GetAll(search, subjectId),
                Subjects = await GetSubjectOptions()
            };

            return View(model);
        }

        // GET: /Competitions/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateCompetitionViewModel
            {
                Date = DateTime.Today,
                Subjects = await GetSubjectOptions()
            };

            return View(model);
        }

        // POST: /Competitions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCompetitionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // При грешка показваме формата отново, със съобщенията за грешки
                model.Subjects = await GetSubjectOptions();
                return View(model);
            }

            var dto = new CreateCompetitionDto
            {
                Name = model.Name,
                SubjectId = model.SubjectId,
                Date = model.Date!.Value,
                Location = model.Location,
                Description = model.Description
            };

            await _competitionService.Create(dto);

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetSubjectOptions()
        {
            var subjects = await _subjectService.GetAll();

            return subjects
                .Select(s => new SelectListItem(s.Name, s.SubjectId.ToString()))
                .ToList();
        }
    }
}
