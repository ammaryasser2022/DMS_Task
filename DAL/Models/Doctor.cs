using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Doctor : BaseEntity
    {
        //public int Id { get; set; }
        public string Name { get; set; }
        public string Specialty { get; set; }

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; }

        public ICollection<DoctorSchedule> DoctorSchedules { get; set; }
        public ICollection<Appointment> Appointments { get; set; }
    }
}
