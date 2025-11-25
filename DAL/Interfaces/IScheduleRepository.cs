using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL.Interfaces
{
    public interface IScheduleRepository :IGenericRepository<DoctorSchedule>
    {
        //public Task AddAsync(DoctorSchedule schedule);
        //public Task<List<DoctorSchedule>> GetByDoctorIdAsync(int doctorId);



    }
}
