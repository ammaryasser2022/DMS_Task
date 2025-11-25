using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
       // Task<List<Appointment>> GetAllAsync();
        Task<List<Appointment>> GetPagedAsync(int pageNumber, int pageSize, string searchTerm);
        Task<int> GetCountAsync(string searchTerm);

        Task<List<Appointment>> GetAppointmentsByDoctorAndDateAsync(int doctorId, DateOnly date);
        //Task AddAsync(Appointment appointment); 
    }
}
