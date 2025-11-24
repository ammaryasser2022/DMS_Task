using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Data.Contexts;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ScheduleRepository : GenericRepository<DoctorSchedule>, IScheduleRepository
    {
        private readonly AppDbContext _context;

        public ScheduleRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

    
        public async Task<List<DoctorSchedule>> GetByDoctorIdAsync(int doctorId)
        {
            return await _context.DoctorSchedules
                                 .Where(s => s.DoctorId == doctorId)
                                 .OrderBy(s => s.Day)
                                 .ThenBy(s => s.StartTime)
                                 .ToListAsync();
        }

    }
}
