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
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly AppDbContext _context;

        public DoctorRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<Doctor>> GetAllAsync()
        {
            return await _context.Doctors
                                 .Include(d => d.Clinic)
                                 .Include(d => d.DoctorSchedules)
                                 .ToListAsync();
        }


        public async Task<Doctor> GetByIdAsync(int id)
        {
            return await _context.Doctors
                 .Include(d => d.DoctorSchedules)
                 .FirstOrDefaultAsync(d => d.Id == id);
        }

       
    }
}
