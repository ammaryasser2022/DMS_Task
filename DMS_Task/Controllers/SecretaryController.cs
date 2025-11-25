using BLL.Interfaces;
using BLL.Services;
using DAL.Interfaces;
using DAL.Models;
using DMS_Task.Models;
using Microsoft.AspNetCore.Mvc;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DMS_Task.Controllers
{
    public class SecretaryController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;

        public SecretaryController(
            IAppointmentService appointmentService,
            IDoctorService doctorService,
            IPatientService patientService)
        {
            _appointmentService = appointmentService;
            _doctorService = doctorService;
            _patientService = patientService;
        }


        public async Task<IActionResult> Index(string searchTerm, int page = 1)
        {
            int pageSize = 10;

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;

            ViewBag.SearchTerm = searchTerm;

            // number appointmnts in Db
            //var totalAppointments = (await _appointmentService.GetAllAsync()).Count;
            //number appointmnts After Search
            var totalAppointments = (await _appointmentService.GetCountAsync(searchTerm));
            ViewBag.TotalPages = (int)Math.Ceiling(totalAppointments / (double)pageSize);

            var appointments = await _appointmentService.GetPagedAsync(page, pageSize, searchTerm);

            return View(appointments);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var doctors = await _doctorService.GetAllAsync(); //Extra Information

            ViewData["Doctors"] = doctors;

            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetFreeSlots(int doctorId, DateOnly date)
        {
            var slots = await _appointmentService.GetFreeSlotsAsync(doctorId, date);
            return Json(slots);
        }


        [HttpPost]
        public async Task<IActionResult> Create(SecretaryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Doctors"] = await _doctorService.GetAllAsync();
                return View(model);
            }

            var patient = new Patient
            {
                Name = model.PatientName,
                BirthDate = model.PatientBirthDate.Value,
                Address = model.PatientAddress
            };
            await _patientService.AddPatientAsync(patient);

            var appointment = new Appointment
            {
                DoctorId = model.DoctorId.Value,
                PatientId = patient.Id,
                AppointmentDate = model.AppointmentDate.Value,
                StartTime = model.StartTime.Value,
                EndTime = model.StartTime.Value.Add(TimeSpan.FromMinutes(30))
            };

            var result = await _appointmentService.AddAppointmentAsync(appointment);

            if (!result.Success)
            {
                ModelState.AddModelError(result.Field, result.Message);
                ViewData["Doctors"] = await _doctorService.GetAllAsync();
                return View(model);
            }

            // لو نجح
            TempData["Message"] = "Appointment is created successfully";
            return RedirectToAction("Index");
        }


       


    }
}
