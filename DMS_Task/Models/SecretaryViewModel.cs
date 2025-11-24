using System.ComponentModel.DataAnnotations;

namespace DMS_Task.Models
{
    public class SecretaryViewModel
    {
        public int Id { get; set; }

        // Patient Info
        [Display(Name = "Patient Name")]
        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100)]
        public string PatientName { get; set; }

        [Display(Name = "Patient BirthDate")]
        [Required(ErrorMessage = "Birthdate is required")]
        [DataType(DataType.Date)]
        public DateOnly? PatientBirthDate { get; set; }

        [Display(Name = "Patient Address")]
            [RegularExpression(@"[0-9]{1,3}-[a-zA-Z]{5,10}-[a-zA-Z]{4,10}-[a-zA-Z]{5,10}$",
                ErrorMessage = "Address Must be like 123-Street-City-Country")]
        public string PatientAddress { get; set; }

        [Display(Name = "Doctor Name")]
        [Required(ErrorMessage = "Doctor is required")]
        public int? DoctorId { get; set; }


        [Display(Name = "Appointment Date")]
        [Required(ErrorMessage = "Appointment date is required")]
        public DateOnly? AppointmentDate { get; set; }

        [Display(Name = "Start Time")]
        [Required(ErrorMessage = "Start time is required")]
        public TimeSpan? StartTime { get; set; }
    }
}
