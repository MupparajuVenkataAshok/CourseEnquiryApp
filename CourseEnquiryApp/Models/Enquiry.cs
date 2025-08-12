using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseEnquiryApp.Models
{
    public class Enquiry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Qualification is required")]
        public string Qualification { get; set; } = string.Empty;

        [Required(ErrorMessage = "Preferred Timing is required")]
        public string PreferredTiming { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a course")]
        public string chooseCourse { get; set; } = string.Empty;

        public string? Comments { get; set; }
    }

}