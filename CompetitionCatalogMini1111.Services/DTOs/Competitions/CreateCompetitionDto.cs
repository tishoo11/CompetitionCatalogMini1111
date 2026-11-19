namespace CompetitionCatalogMini1111.Services.DTOs.Competitions
{
    public class CreateCompetitionDto
    {
        public string Name { get; set; } = string.Empty;

        public Guid? SubjectId { get; set; }

        public DateTime Date { get; set; }

        public string Location { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
