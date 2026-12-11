using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using CompetitionCatalogMini11.Web.Validation.CompetitionValidations;

namespace CompetitionCatalogMini11.Web.ViewModels.Competitions
{
    public class EditCompetitionViewModel
    {
        public Guid CompetitionId { get; set; }

        [Display(Name = "Име")]
        [Required(ErrorMessage = "Името е задължително.")]
        [StringLength(200, ErrorMessage = "Името може да е най-много {1} символа.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Учебен предмет")]
        public Guid? SubjectId { get; set; }

        [Display(Name = "Дата")]
        [Required(ErrorMessage = "Датата е задължителна.")]
        [DataType(DataType.Date)]
        [CompetitionDate(2000, 2)]
        public DateTime? Date { get; set; }

        [Display(Name = "Място")]
        [Required(ErrorMessage = "Мястото е задължително.")]
        [StringLength(150, ErrorMessage = "Мястото може да е най-много {1} символа.")]
        public string Location { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        [StringLength(1000, ErrorMessage = "Описанието може да е най-много {1} символа.")]
        public string? Description { get; set; }

        [ValidateNever]
        public List<SelectListItem> Subjects { get; set; } = new List<SelectListItem>();
    }
}
