using System.ComponentModel.DataAnnotations;

namespace CompetitionCatalogMini11.Web.Validation.CompetitionValidations
{
    // Датата на състезанието трябва да е след зададена година
    // и не по-късно от определен брой години напред спрямо днешната дата.
    public class CompetitionDate : ValidationAttribute
    {
        private readonly int _minYear;
        private readonly int _maxYearsAhead;

        public CompetitionDate(int minYear, int maxYearsAhead)
        {
            _minYear = minYear;
            _maxYearsAhead = maxYearsAhead;
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is null)
            {
                return new ValidationResult(
                    $"Полето {validationContext.DisplayName} е задължително.");
            }

            var maxDate = DateTime.Today.AddYears(_maxYearsAhead);

            if (value is DateTime date && date.Year >= _minYear && date.Date <= maxDate)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(
                $"Полето {validationContext.DisplayName} трябва да е между {_minYear} г. и {maxDate:dd.MM.yyyy}.");
        }
    }
}
