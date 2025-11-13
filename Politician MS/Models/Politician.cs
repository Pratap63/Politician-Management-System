using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Politician_MS.Models
{
    public class Politician
    {
   
        public string Honorific { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Constituency { get; set; }
        public string Party { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("Designation")]
        public int DesignationId { get; set; }
        public Designation Designation { get; set; }

    }
}
