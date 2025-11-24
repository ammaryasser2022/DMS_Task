using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace BLL.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAllAsync();
        Task<List<TimeSpan>> GetFreeSlotsAsync(int doctorId, DateOnly date);
        Task<ErrorResult> AddAppointmentAsync(Appointment appointment);
    }
}
