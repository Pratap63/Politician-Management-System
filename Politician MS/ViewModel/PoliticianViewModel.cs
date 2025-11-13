using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Politician_MS.Models;

namespace Politician_MS.ViewModel
{
    public class PoliticianViewModel
    {
        public PoliticianViewModel()
        {
        }

        [Required(ErrorMessage = "Please select a title")]
        [StringLength(10)]
        public string Honorific { get; set; }

        public int Id { get; set; }

        [Required(ErrorMessage = "Politician name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of Birth is required")]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Constituency is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string Constituency { get; set; } = string.Empty;

        [Required(ErrorMessage = "Party name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string Party { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // not posted from the Add form — make nullable so model validation does not require it
        public string? DesignationTitle { get; set; }

        [ForeignKey("Designation")]
        [Required(ErrorMessage = "Designation is required")]
        public int DesignationId { get; set; } // Foreign Key

        public Designation? Designation { get; set; } // navigation
    }
}
