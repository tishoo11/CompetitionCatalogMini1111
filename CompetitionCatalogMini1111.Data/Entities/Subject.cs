namespace CompetitionCatalogMini1111.Data.Entities
{
    public class Subject
    {
        public Guid SubjectId { get; set; }

        public string Name { get; set; } = string.Empty;

        // Navigation properties
        public ICollection<Competition> Competitions { get; set; } = new List<Competition>();
    }
}
