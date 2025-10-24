using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HospitalWebsite.Models;
using HospitalWebsite.Services;
using MongoDB.Driver;

namespace HospitalWebsite.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public AdminController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalDoctors = await _mongoDbService.Doctors.CountDocumentsAsync(_ => true);
            ViewBag.TotalAppointments = await _mongoDbService.Appointments.CountDocumentsAsync(_ => true);
            ViewBag.PendingAppointments = await _mongoDbService.Appointments.CountDocumentsAsync(a => a.Status == "Pending");
            ViewBag.TotalUsers = await _mongoDbService.Users.CountDocumentsAsync(_ => true);

            return View();
        }

        // Appointments Management
        public async Task<IActionResult> Appointments()
        {
            var appointments = await _mongoDbService.Appointments
                .Find(_ => true)
                .SortByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppointmentStatus(string id, string status)
        {
            var update = Builders<Appointment>.Update
                .Set(a => a.Status, status)
                .Set(a => a.UpdatedAt, DateTime.Now);

            await _mongoDbService.Appointments.UpdateOneAsync(a => a.Id == id, update);

            TempData["Success"] = "Appointment status updated successfully.";
            return RedirectToAction("Appointments");
        }

        // Doctors Management
        public async Task<IActionResult> Doctors()
        {
            var doctors = await _mongoDbService.Doctors.Find(_ => true).ToListAsync();
            return View(doctors);
        }

        [HttpGet]
        public async Task<IActionResult> AddDoctor()
        {
            ViewBag.Departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDoctor(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                doctor.CreatedAt = DateTime.Now;
                await _mongoDbService.Doctors.InsertOneAsync(doctor);

                TempData["Success"] = "Doctor added successfully.";
                return RedirectToAction("Doctors");
            }

            ViewBag.Departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();
            return View(doctor);
        }

        [HttpGet]
        public async Task<IActionResult> EditDoctor(string id)
        {
            var doctor = await _mongoDbService.Doctors.Find(d => d.Id == id).FirstOrDefaultAsync();

            if (doctor == null)
            {
                return NotFound();
            }

            ViewBag.Departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();
            return View(doctor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDoctor(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                var filter = Builders<Doctor>.Filter.Eq(d => d.Id, doctor.Id);
                await _mongoDbService.Doctors.ReplaceOneAsync(filter, doctor);

                TempData["Success"] = "Doctor updated successfully.";
                return RedirectToAction("Doctors");
            }

            ViewBag.Departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();
            return View(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDoctor(string id)
        {
            await _mongoDbService.Doctors.DeleteOneAsync(d => d.Id == id);

            TempData["Success"] = "Doctor deleted successfully.";
            return RedirectToAction("Doctors");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleDoctorAvailability(string id)
        {
            var doctor = await _mongoDbService.Doctors.Find(d => d.Id == id).FirstOrDefaultAsync();

            if (doctor != null)
            {
                var update = Builders<Doctor>.Update.Set(d => d.IsAvailable, !doctor.IsAvailable);
                await _mongoDbService.Doctors.UpdateOneAsync(d => d.Id == id, update);
            }

            return RedirectToAction("Doctors");
        }
    }
}
