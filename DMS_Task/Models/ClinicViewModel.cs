using System.ComponentModel.DataAnnotations;

namespace DMS_Task.Models
{
    public class ClinicViewModel
    {
        [Required(ErrorMessage = "Clinic name is required")]
        [StringLength(100, ErrorMessage = "Clinic name cannot exceed 100 characters")]
        public string Name { get; set; }
    }
}
