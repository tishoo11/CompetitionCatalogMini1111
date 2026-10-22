using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompetitionCatalogMini.Data11.Entities
{
    public class Participant
    {
        public Guid ParticipantId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SchoolOrOrganization { get; set; } = string.Empty;
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
