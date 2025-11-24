using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<List<Appointment>> GetAllAsync();
        Task<List<Appointment>> GetAppointmentsByDoctorAndDateAsync(int doctorId, DateOnly date);
        Task AddAsync(Appointment appointment); 
    }
}
