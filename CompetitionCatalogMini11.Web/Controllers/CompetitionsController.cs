using AutoMapper;
using CompetitionCatalogMini11.Web.Infrastructure;
using CompetitionCatalogMini11.Web.ViewModels.Competitions;
using CompetitionCatalogMini1111.Services.Contracts;
using CompetitionCatalogMini1111.Services.DTOs.Competitions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetitionCatalogMini11.Web.Controllers
{
    // Само организатор може да добавя, редактира и изтрива състезания
    [Authorize(Roles = AppRoles.Organizer)]
    public class CompetitionsController : Controller
    {
        private const string DuplicateMessage = "Вече има състезание с това име на тази дата.";

        private readonly ICompetitionService _competitionService;
        private readonly ISubjectService _subjectService;
        private readonly IMapper _mapper;

        public CompetitionsController(
            ICompetitionService competitionService,
            ISubjectService subjectService,
            IMapper mapper)
        {
            _competitionService = competitionService;
            _subjectService = subjectService;
            _mapper = mapper;
        }

        // Каталогът е достъпен за всички, включително без вход
        [HttpGet]
        [AllowAnonymous]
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
        public async Task<IActionResult> Create(CreateCompetitionViewModel model)
        {
            if (!ModelState.IsValid)
            {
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

            var dto = _mapper.Map<CreateCompetitionDto>(model);

            await _competitionService.CreateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var dto = await _competitionService.GetForEditAsync(id);

            if (dto is null)
            {
                return NotFound();
            }

            var model = _mapper.Map<EditCompetitionViewModel>(dto);
            model.CompetitionId = id;
            model.Subjects = await GetSubjectOptions();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, EditCompetitionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Subjects = await GetSubjectOptions();
                return View(model);
            }

            if (await _competitionService.ExistsAsync(model.Name, model.Date!.Value, id))
            {
                ModelState.AddModelError(string.Empty, DuplicateMessage);
                model.Subjects = await GetSubjectOptions();
                return View(model);
            }

            var dto = _mapper.Map<EditCompetitionDto>(model);

            if (!await _competitionService.UpdateAsync(id, dto))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        // Изтриването е само с POST (с antiforgery token), никога с GET
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!await _competitionService.DeleteAsync(id))
            {
                return NotFound();
            }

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
