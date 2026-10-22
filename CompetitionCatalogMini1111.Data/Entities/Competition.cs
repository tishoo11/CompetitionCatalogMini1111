using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompetitionCatalogMini.Data11.Entities
{
    public class Competition
    {
        public Guid CompetitionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
