using System.ComponentModel.DataAnnotations;

namespace DMS_Task.Models
{
    public class DoctorViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Specialty is required")]
        public string Specialty { get; set; }

        [Required(ErrorMessage = "Clinic is required")]
        [Display(Name = "Clinic")]
        public int ClinicId { get; set; }
    }
}
