using CompetitionCatalogMini1111.Services.Contracts;
using CompetitionCatalogMini1111.Services.DTOs.Competitions;
using CompetitionCatalogMini11.Web.ViewModels.Competitions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetitionCatalogMini11.Web.Controllers
{
    public class CompetitionsController : Controller
    {
        private const string DuplicateMessage = "Вече има състезание с това име на тази дата.";

        private readonly ICompetitionService _competitionService;
        private readonly ISubjectService _subjectService;

        public CompetitionsController(ICompetitionService competitionService, ISubjectService subjectService)
        {
            _competitionService = competitionService;
            _subjectService = subjectService;
        }

        public async Task<IActionResult> Index(string? search, Guid? subjectId)
        {
            var model = new CompetitionsIndexViewModel
            {
                Search = search,
                SubjectId = subjectId,
                Competitions = await _competitionService.GetAllAsync(search, subjectId),
                Subjects = await GetSubjectOptions()
            };

            return View(model);
        }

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

            // Проверка чрез сервиза: няма ли вече същото състезание
            if (await _competitionService.ExistsAsync(model.Name, model.Date!.Value))
            {
                ModelState.AddModelError(string.Empty, DuplicateMessage);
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

            await _competitionService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetSubjectOptions()
        {
            var subjects = await _subjectService.GetAllAsync();

            return subjects
                .Select(s => new SelectListItem(s.Name, s.SubjectId.ToString()))
                .ToList();
        }
    }
}
