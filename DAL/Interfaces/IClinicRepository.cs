using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL.Interfaces
{
    public interface IClinicRepository :IGenericRepository<Clinic>
    {
        //Task<List<Clinic>> GetAllAsync();
       // public Task<Clinic> GetByIdAsync(int id);
       // public Task AddAsync(Clinic clinic);


    }
}
