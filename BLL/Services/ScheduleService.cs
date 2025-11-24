using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using DAL.Models;

namespace BLL.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IGenericRepository<DoctorSchedule> _scheduleRepo;

        public ScheduleService(IGenericRepository<DoctorSchedule> scheduleRepo)
        {
            _scheduleRepo = scheduleRepo;
        }

        public async Task<ErrorResult> AddScheduleAsync(DoctorSchedule schedule)
        {
            var existingSchedules = await _scheduleRepo.GetAllAsync();
            var doctorSchedules = existingSchedules
                                    .Where(s => s.DoctorId == schedule.DoctorId)
                                    .ToList();

            if (doctorSchedules.Any(s => s.Day == schedule.Day))
            {
                return new ErrorResult
                {
                    Success = false,
                    Field = "Day",
                    Message = "This day is already in this doctor Schedule."
                };
            }

            if (schedule.EndTime <= schedule.StartTime)
            {
                return new ErrorResult
                {
                    Success = false,
                    Field = "EndTime",
                    Message = "End time must be after Start time."
                };
            }

            await _scheduleRepo.AddAsync(schedule);

            return new ErrorResult { Success = true };
        }

        public async Task<List<DoctorSchedule>> GetByDoctorIdAsync(int doctorId)
        {
            var allSchedules = await _scheduleRepo.GetAllAsync();
            return allSchedules.Where(s => s.DoctorId == doctorId)
                               .OrderBy(s => s.Day)
                               .ThenBy(s => s.StartTime)
                               .ToList();
        }
    }
}
