using System.ComponentModel.DataAnnotations;

namespace Politician_MS.ViewModel
{
    public class DesignationViewModel
    {
        public int DesignationId { get; set; } // Primary Key

        [Required(ErrorMessage = "Politician Designation is required")]
        public string Title { get; set; }
    }
}
