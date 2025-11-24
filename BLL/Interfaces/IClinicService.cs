using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace BLL.Interfaces
{
    public interface IClinicService
    {
        Task<List<Clinic>> GetAllAsync();
        Task<Clinic> GetByIdAsync(int id);
        Task AddClinicAsync(Clinic clinic);
    }
}
