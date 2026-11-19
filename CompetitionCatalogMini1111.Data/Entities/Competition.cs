namespace CompetitionCatalogMini1111.Data.Entities
{
    public class Competition
    {
        public Guid CompetitionId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string Location { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid? SubjectId { get; set; }

        public Subject? Subject { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
