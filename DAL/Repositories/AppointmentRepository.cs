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
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<Appointment>> GetAllAsync()
        {
            return await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .OrderBy(a => a.StartTime)
                .ToListAsync();
        }

        // Pagination and search
        public async Task<List<Appointment>> GetPagedAsync(int pageNumber, int pageSize, string searchTerm)
        {
            var query = _context.Appointments
                            .Include(a => a.Doctor)
                            .Include(a => a.Patient)
                            .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(a => a.Doctor.Name.Contains(searchTerm)
                                      || a.Patient.Name.Contains(searchTerm));
            }

            return await query
                .OrderBy(a => a.StartTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetCountAsync(string searchTerm)
        {
            var query = _context.Appointments.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(a => a.Doctor.Name.Contains(searchTerm)
                                      || a.Patient.Name.Contains(searchTerm));
            }

            return await query.CountAsync();
        }
        public async Task<List<Appointment>> GetAppointmentsByDoctorAndDateAsync(int doctorId, DateOnly date)
        {
            return await _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate == date)
            .ToListAsync();
        }


    }
}
