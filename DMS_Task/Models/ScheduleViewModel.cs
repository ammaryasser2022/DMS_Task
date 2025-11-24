using System.ComponentModel.DataAnnotations;

namespace DMS_Task.Models
{
    public class ScheduleViewModel
    {
        public int DoctorId { get; set; }

        [Display(Name = "Day of Week")]
        [Required(ErrorMessage = "Day is required")]
        public DayOfWeek Day { get; set; }

        public List<DayOfWeek> AvailableDays { get; set; } = new List<DayOfWeek>(); 

        [Display(Name = "Start Time")]
        [Required(ErrorMessage = "Start time is required")]
        public TimeSpan StartTime { get; set; }

        [Display(Name = "End Time")]
        [Required(ErrorMessage = "End time is required")]
        public TimeSpan EndTime { get; set; }
    }
}
