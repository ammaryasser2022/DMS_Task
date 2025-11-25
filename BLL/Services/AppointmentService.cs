    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using BLL.Interfaces;
    using DAL.Interfaces;
    using DAL.Models;

    namespace BLL.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepo;
        private readonly IDoctorRepository _doctorRepo;

        public AppointmentService(IAppointmentRepository appointmentRepo, IDoctorRepository doctorRepo)
        {
            _appointmentRepo = appointmentRepo;
            _doctorRepo = doctorRepo;
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _appointmentRepo.GetAllAsync();
        }

        // For Pagination
        public async Task<List<Appointment>> GetPagedAsync(int pageNumber, int pageSize, string searchTerm)
        {
            return await _appointmentRepo.GetPagedAsync(pageNumber, pageSize, searchTerm);
        }

        public async Task<int> GetCountAsync(string searchTerm)
        {
            return await _appointmentRepo.GetCountAsync(searchTerm);
        }
        public async Task<List<TimeSpan>> GetFreeSlotsAsync(int doctorId, DateOnly date)
        {


            var doctor = await _doctorRepo.GetByIdAsync(doctorId);
            if (doctor == null)
                throw new Exception("Doctor not found.");

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            if (date < today)
                throw new Exception("Date must be today or in the future.");

            var dayOfWeek = date.DayOfWeek;
            var schedule = doctor.DoctorSchedules.FirstOrDefault(s => s.Day == dayOfWeek);

            if (schedule == null)
                return new List<TimeSpan>();


            var slots = new List<TimeSpan>();
            var start = schedule.StartTime;
            var end = schedule.EndTime;
            var visitLength = TimeSpan.FromMinutes(30);

            var existingAppointments = await _appointmentRepo.GetAppointmentsByDoctorAndDateAsync(doctorId, date);

            for (var time = start; time + visitLength <= end; time += visitLength)
            {
                bool isTaken = existingAppointments.Any(a =>
                    (time < a.EndTime && (time + visitLength) > a.StartTime)
                );

                if (!isTaken)
                    slots.Add(time);
            }

            return slots;
        }


        public async Task<ErrorResult> AddAppointmentAsync(Appointment appointment)
        {
            var visitLength = TimeSpan.FromMinutes(30);


            var existingDoctor = await _doctorRepo.GetByIdAsync(appointment.DoctorId);

            if (existingDoctor == null)
            {
                return new ErrorResult
                {
                    Success = false,
                    Field = "DoctorId",
                    Message = "Enter The Doctor"
                };
            }


            var dayOfWeek = appointment.AppointmentDate.DayOfWeek;
            var schedule = existingDoctor.DoctorSchedules.FirstOrDefault(s => s.Day == dayOfWeek);

            if (schedule == null)
            {
                return new ErrorResult
                {
                    Success = false,
                    Field = "StartTime",
                    Message = "Doctor does not work on this day."
                };
            }

            if (appointment.StartTime < schedule.StartTime || appointment.StartTime.Add(visitLength) > schedule.EndTime)
            {
                return new ErrorResult
                {
                    Success = false,
                    Field = "AppointmentDate",
                    Message = $"Start time must be between {schedule.StartTime} and {schedule.EndTime}."
                };
            }


            var existingAppointments = await _appointmentRepo.GetAppointmentsByDoctorAndDateAsync(appointment.DoctorId, appointment.AppointmentDate);
            bool isTaken = existingAppointments
                .Where(a => a.Id != appointment.Id)
                .Any(a =>
                appointment.StartTime < a.EndTime && (appointment.StartTime + visitLength) > a.StartTime
            );

            if (isTaken)
            {
                return new ErrorResult
                {
                    Success = false,
                    Field = "StartTime",
                    Message = "This Appointment is already booked for the selected doctor."
                };
            }

            appointment.EndTime = appointment.StartTime.Add(visitLength);
            await _appointmentRepo.AddAsync(appointment);  
            
            return new ErrorResult { Success = true };

        }


    }
}
