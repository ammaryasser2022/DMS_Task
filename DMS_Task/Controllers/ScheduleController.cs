using BLL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using DMS_Task.Models;
using Microsoft.AspNetCore.Mvc;

namespace DMS_Task.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }


        [HttpGet]
        public async Task<IActionResult> Create(int doctorId)
        {
            var existingSchedules = await _scheduleService.GetByDoctorIdAsync(doctorId);

            var availableDays = Enum.GetValues(typeof(DayOfWeek))
                                    .Cast<DayOfWeek>()
                                    .Except(existingSchedules.Select(s => s.Day))
                                    .ToList();

        
            var model = new ScheduleViewModel
            {
                DoctorId = doctorId,
                AvailableDays = availableDays 
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ScheduleViewModel model)
        {

            // this part for recalc the available days after validting day -- u can remove to check 
            var existingSchedules = await _scheduleService.GetByDoctorIdAsync(model.DoctorId);
            var availableDays = Enum.GetValues(typeof(DayOfWeek))
                                    .Cast<DayOfWeek>()
                                    .Except(existingSchedules.Select(s => s.Day))
                                    .ToList();

            if (!availableDays.Contains(model.Day))
            {
                availableDays.Add(model.Day);
                availableDays = availableDays.OrderBy(d => (int)d).ToList();
            }

            model.AvailableDays = availableDays;
            //  this part for recalc the available days after validting day -- u can remove to check 

            if (!ModelState.IsValid)
                return View(model);

            var schedule = new DoctorSchedule
            {
                DoctorId = model.DoctorId,
                Day = model.Day,
                StartTime = model.StartTime,
                EndTime = model.EndTime
            };

            var result = await _scheduleService.AddScheduleAsync(schedule);

            if (!result.Success)
            {
                ModelState.AddModelError(result.Field, result.Message);
                return View(model);
            }
            TempData["Message"] = "Schedule Added";
            return RedirectToAction("Index", "Doctor");
        }
    }
}
