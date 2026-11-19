namespace CompetitionCatalogMini1111.Data.Entities
{
    public class Subject
    {
        public Guid SubjectId { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<Competition> Competitions { get; set; } = new List<Competition>();
    }
}
