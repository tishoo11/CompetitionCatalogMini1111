using CompetitionCatalogMini1111.Services.DTOs.Competitions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetitionCatalogMini11.Web.ViewModels.Competitions
{
    public class CompetitionsIndexViewModel
    {
        public List<CompetitionListDto> Competitions { get; set; } = new List<CompetitionListDto>();

        public string? Search { get; set; }

        public Guid? SubjectId { get; set; }

        public List<SelectListItem> Subjects { get; set; } = new List<SelectListItem>();

        public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || SubjectId.HasValue;
    }
}
