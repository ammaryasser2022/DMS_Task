using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL.Interfaces
{
    public interface IDoctorRepository :IGenericRepository<Doctor>
    {
        //Task<List<Doctor>> GetAllAsync();
       // Task<Doctor> GetByIdAsync(int id);

       // public Task AddAsync(Doctor doctor);

    }
}
