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
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        private readonly AppDbContext _context;

        public PatientRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }


        public override async Task<List<Patient>> GetAllAsync()
        {
            return await _context.Patients
                                   .Include(p => p.Appointments)
                                    .ThenInclude(a => a.Doctor)
                                   .ToListAsync();
        }

     
    }
}
