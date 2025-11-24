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
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepo;

        public DoctorService(IDoctorRepository doctorRepo)
        {
            _doctorRepo = doctorRepo;
        }

        public async Task<List<Doctor>> GetAllAsync()
        {
            return await _doctorRepo.GetAllAsync();
        }

        public async Task<Doctor> GetByIdAsync(int id)
        {
            return await _doctorRepo.GetByIdAsync(id);
        }

        public async Task AddDoctorAsync(Doctor doctor)
        {
            await _doctorRepo.AddAsync(doctor);
        }
    }
}
