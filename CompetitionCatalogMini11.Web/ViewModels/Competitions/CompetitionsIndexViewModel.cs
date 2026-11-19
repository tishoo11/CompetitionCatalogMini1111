using CompetitionCatalogMini1111.Services.DTOs.Competitions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CompetitionCatalogMini11.Web.ViewModels.Competitions
{
    public class CompetitionsIndexViewModel
    {
        public List<CompetitionListDto> Competitions { get; set; } = new List<CompetitionListDto>();

        // Текст за търсене по име
        public string? Search { get; set; }

        // Избран учебен предмет за филтриране
        public Guid? SubjectId { get; set; }

        // Опции за падащото меню с предмети
        public List<SelectListItem> Subjects { get; set; } = new List<SelectListItem>();

        public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || SubjectId.HasValue;
    }
}
