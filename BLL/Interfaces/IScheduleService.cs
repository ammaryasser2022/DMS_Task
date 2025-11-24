using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace BLL.Interfaces
{
    public interface IScheduleService
    {
        Task<ErrorResult> AddScheduleAsync(DoctorSchedule schedule);
        Task<List<DoctorSchedule>> GetByDoctorIdAsync(int doctorId);
    }
}
