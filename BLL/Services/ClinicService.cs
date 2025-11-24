using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;

namespace BLL.Services
{
    public class ClinicService : IClinicService
    {
        private readonly IClinicRepository _clinicRepo;

        public ClinicService(IClinicRepository clinicRepo)
        {
            _clinicRepo = clinicRepo;
        }

        public async Task<List<Clinic>> GetAllAsync()
        {
            var allClinics = await _clinicRepo.GetAllAsync();
            return allClinics;
        }

        public async Task<Clinic> GetByIdAsync(int id)
        {
            return await _clinicRepo.GetByIdAsync(id);
        }

        public async Task AddClinicAsync(Clinic clinic)
        {
            await _clinicRepo.AddAsync(clinic);
        }
    }
}
