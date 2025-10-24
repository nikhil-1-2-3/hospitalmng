using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HospitalWebsite.Models;
using HospitalWebsite.Services;
using MongoDB.Driver;
using System.Security.Claims;

namespace HospitalWebsite.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public AppointmentsController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Book(string? doctorId = null)
        {
            var model = new AppointmentViewModel
            {
                AppointmentDate = DateTime.Now.AddDays(1),
                AvailableDoctors = await _mongoDbService.Doctors.Find(d => d.IsAvailable).ToListAsync()
            };

            if (!string.IsNullOrEmpty(doctorId))
            {
                model.DoctorId = doctorId;
                var doctor = await _mongoDbService.Doctors.Find(d => d.Id == doctorId).FirstOrDefaultAsync();
                if (doctor != null)
                {
                    model.Department = doctor.Department;
                }
            }

            ViewBag.Departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(AppointmentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var doctor = await _mongoDbService.Doctors.Find(d => d.Id == model.DoctorId).FirstOrDefaultAsync();

                if (doctor == null)
                {
                    ModelState.AddModelError("DoctorId", "Selected doctor not found.");
                    model.AvailableDoctors = await _mongoDbService.Doctors.Find(d => d.IsAvailable).ToListAsync();
                    ViewBag.Departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();
                    return View(model);
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var appointment = new Appointment
                {
                    PatientName = model.PatientName,
                    PatientEmail = model.PatientEmail,
                    PhoneNumber = model.PhoneNumber,
                    DoctorId = model.DoctorId,
                    DoctorName = doctor.Name,
                    Department = model.Department,
                    AppointmentDate = model.AppointmentDate,
                    AppointmentTime = model.AppointmentTime,
                    Reason = model.Reason,
                    Status = "Pending",
                    UserId = userId!,
                    CreatedAt = DateTime.Now
                };

                await _mongoDbService.Appointments.InsertOneAsync(appointment);

                TempData["Success"] = "Appointment booked successfully! We will contact you soon.";
                return RedirectToAction("MyAppointments");
            }

            model.AvailableDoctors = await _mongoDbService.Doctors.Find(d => d.IsAvailable).ToListAsync();
            ViewBag.Departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> MyAppointments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var appointments = await _mongoDbService.Appointments
                .Find(a => a.UserId == userId)
                .SortByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(appointments);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Cancel(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var appointment = await _mongoDbService.Appointments
                .Find(a => a.Id == id && a.UserId == userId)
                .FirstOrDefaultAsync();

            if (appointment != null)
            {
                var update = Builders<Appointment>.Update
                    .Set(a => a.Status, "Cancelled")
                    .Set(a => a.UpdatedAt, DateTime.Now);

                await _mongoDbService.Appointments.UpdateOneAsync(a => a.Id == id, update);
                TempData["Success"] = "Appointment cancelled successfully.";
            }

            return RedirectToAction("MyAppointments");
        }

        public async Task<IActionResult> GetDoctorsByDepartment(string department)
        {
            var doctors = await _mongoDbService.Doctors
                .Find(d => d.Department == department && d.IsAvailable)
                .ToListAsync();

            return Json(doctors.Select(d => new { id = d.Id, name = d.Name, specialization = d.Specialization }));
        }
    }
}
