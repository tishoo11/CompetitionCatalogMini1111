namespace CompetitionCatalogMini1111.Services.DTOs.Competitions
{
    public class CompetitionListDto
    {
        public Guid CompetitionId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? SubjectName { get; set; }

        public DateTime Date { get; set; }

        public string Location { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
