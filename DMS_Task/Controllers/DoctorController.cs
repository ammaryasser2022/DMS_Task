using BLL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using DMS_Task.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DMS_Task.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IClinicService _clinicService;

        public DoctorController(IDoctorService doctorService,IClinicService clinicService)
        {
            _doctorService = doctorService;
            _clinicService = clinicService;
        }
        public async Task<IActionResult> Index()
        {
            var doctors = await _doctorService.GetAllAsync();

            return View(doctors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var clinics = await _clinicService.GetAllAsync();
            ViewBag.Clinics = new SelectList(clinics, "Id", "Name");

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(DoctorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var clinics = await _clinicService.GetAllAsync();
                ViewBag.Clinics = new SelectList(clinics, "Id", "Name");
                return View(model);
            }
            // validation
            var clinicExists = await _clinicService.GetByIdAsync(model.ClinicId);
            if (clinicExists == null)
            {
                ModelState.AddModelError("ClinicId", "Selected clinic does not exist.");
                var clinics = await _clinicService.GetAllAsync();
                ViewBag.Clinics = new SelectList(clinics, "Id", "Name");
                return View(model);
            }

            var doctor = new Doctor
            {
                Name = model.Name,
                Specialty = model.Specialty,
                ClinicId = model.ClinicId
            };

            await _doctorService.AddDoctorAsync(doctor);
            TempData["Message"] = "Doctor Added";
            return RedirectToAction("Index");
        }

    }
}
