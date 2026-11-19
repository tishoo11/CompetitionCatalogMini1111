using CompetitionCatalogMini1111.Services.Contracts;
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

        private async Task<List<SelectListItem>> GetSubjectOptions()
        {
            var subjects = await _subjectService.GetAll();

            return subjects
                .Select(s => new SelectListItem(s.Name, s.SubjectId.ToString()))
                .ToList();
        }
    }
}
