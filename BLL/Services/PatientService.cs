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
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _patientRepo;

        public PatientService(IGenericRepository<Patient> patientRepo)
        {
            _patientRepo = patientRepo;
        }

        public async Task<List<Patient>> GetAllAsync()
        {
            return await _patientRepo.GetAllAsync();
        }
    
        public async Task<Patient> AddPatientAsync(Patient patient)
        {
            await _patientRepo.AddAsync(patient);
            return patient;
        }
    }
}
