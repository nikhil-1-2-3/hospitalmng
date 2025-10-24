using Microsoft.AspNetCore.Mvc;
using HospitalWebsite.Models;
using HospitalWebsite.Services;
using MongoDB.Driver;

namespace HospitalWebsite.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public DoctorsController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index(string? department = null, string? search = null)
        {
            var filter = Builders<Doctor>.Filter.Empty;

            if (!string.IsNullOrEmpty(department))
            {
                filter = Builders<Doctor>.Filter.Eq(d => d.Department, department);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var searchFilter = Builders<Doctor>.Filter.Or(
                    Builders<Doctor>.Filter.Regex(d => d.Name, new MongoDB.Bson.BsonRegularExpression(search, "i")),
                    Builders<Doctor>.Filter.Regex(d => d.Specialization, new MongoDB.Bson.BsonRegularExpression(search, "i"))
                );
                filter = filter & searchFilter;
            }

            var doctors = await _mongoDbService.Doctors.Find(filter).ToListAsync();
            var departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();

            ViewBag.Departments = departments;
            ViewBag.SelectedDepartment = department;
            ViewBag.SearchQuery = search;

            return View(doctors);
        }

        public async Task<IActionResult> Details(string id)
        {
            var doctor = await _mongoDbService.Doctors.Find(d => d.Id == id).FirstOrDefaultAsync();

            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }
    }
}
