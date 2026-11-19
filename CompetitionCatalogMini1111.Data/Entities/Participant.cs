namespace CompetitionCatalogMini1111.Data.Entities
{
    public class Participant
    {
        public Guid ParticipantId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? School { get; set; }

        // Navigation properties
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
