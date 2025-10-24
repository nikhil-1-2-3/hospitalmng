using Microsoft.AspNetCore.Mvc;
using HospitalWebsite.Models;
using HospitalWebsite.Services;
using MongoDB.Driver;

namespace HospitalWebsite.Controllers
{
    public class ServicesController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public ServicesController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _mongoDbService.Services.Find(_ => true).ToListAsync();
            var departments = await _mongoDbService.Departments.Find(_ => true).ToListAsync();

            ViewBag.Departments = departments;

            return View(services);
        }
    }
}
