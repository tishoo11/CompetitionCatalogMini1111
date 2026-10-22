using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompetitionCatalogMini.Data11.Entities
{
    public class Registration
    {
        public Guid RegistrationId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int? Score { get; set; } 
        public int? Rank { get; set; }  
        public Guid CompetitionId { get; set; }
        public Competition Competition { get; set; } = null!;
        public Guid ParticipantId { get; set; }
        public Participant Participant { get; set; } = null!;
    }
}
