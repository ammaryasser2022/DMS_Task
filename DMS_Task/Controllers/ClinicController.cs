using BLL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using DMS_Task.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DMS_Task.Controllers
{
    public class ClinicController : Controller
    {
        private readonly IClinicService _clinicService;
  

        public ClinicController(IClinicService clinicService)
        {
            _clinicService = clinicService;
          
        }
        public async Task<IActionResult> Index()
        {
            var clinics = await _clinicService.GetAllAsync();
            return View(clinics);
        }



        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClinicViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var clinic = new Clinic
            {
                Name = model.Name
            };

            await _clinicService.AddClinicAsync(clinic);
            TempData["Message"] = "Clinic Added";
            return RedirectToAction("Index");
        }
    }
}
