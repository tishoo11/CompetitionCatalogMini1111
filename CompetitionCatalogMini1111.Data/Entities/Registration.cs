namespace CompetitionCatalogMini1111.Data.Entities
{
    // Свързваща таблица: един участник може да участва в много състезания,
    // а едно състезание има много участници.
    public class Registration
    {
        public Guid CompetitionId { get; set; }

        public Guid ParticipantId { get; set; }

        public DateTime RegistrationDate { get; set; }

        public int? Score { get; set; }

        public int? Rank { get; set; }

        // Navigation properties
        public Competition Competition { get; set; } = null!;

        public Participant Participant { get; set; } = null!;
    }
}
