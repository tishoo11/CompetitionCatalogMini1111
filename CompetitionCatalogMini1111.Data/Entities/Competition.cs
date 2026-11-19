namespace CompetitionCatalogMini1111.Data.Entities
{
    public class Competition
    {
        public Guid CompetitionId { get; set; }

        // Задължително
        public string Name { get; set; } = string.Empty;

        // Задължително
        public DateTime Date { get; set; }

        // Задължително
        public string Location { get; set; } = string.Empty;

        // Незадължително
        public string? Description { get; set; }

        // Учебен предмет (незадължителен)
        public Guid? SubjectId { get; set; }

        // Navigation properties
        public Subject? Subject { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
