using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HospitalWebsite.Models;
using HospitalWebsite.Services;
using MongoDB.Driver;

namespace HospitalWebsite.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly MongoDbService _mongoDbService;

    public HomeController(ILogger<HomeController> logger, MongoDbService mongoDbService)
    {
        _logger = logger;
        _mongoDbService = mongoDbService;
    }

    public async Task<IActionResult> Index()
    {
        var doctors = await _mongoDbService.Doctors.Find(_ => true).Limit(8).ToListAsync();
        var departments = await _mongoDbService.Departments.Find(_ => true).Limit(6).ToListAsync();
        var services = await _mongoDbService.Services.Find(_ => true).Limit(6).ToListAsync();
        var reviews = await _mongoDbService.Reviews.Find(r => r.IsApproved).Limit(6).ToListAsync();
        var galleryImages = await _mongoDbService.Gallery.Find(_ => true).Limit(8).ToListAsync();

        ViewBag.Doctors = doctors;
        ViewBag.Departments = departments;
        ViewBag.Services = services;
        ViewBag.Reviews = reviews;
        ViewBag.GalleryImages = galleryImages;

        return View();
    }

    public async Task<IActionResult> About()
    {
        var doctors = await _mongoDbService.Doctors.Find(_ => true).ToListAsync();
        ViewBag.TotalDoctors = doctors.Count;
        ViewBag.TotalDepartments = await _mongoDbService.Departments.CountDocumentsAsync(_ => true);
        ViewBag.TotalPatients = 5000; // Static for demo
        ViewBag.YearsOfExperience = 25; // Static for demo
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Contact(string name, string email, string subject, string message)
    {
        // In a real application, you would save this to database or send email
        TempData["Success"] = "Thank you for contacting us. We will get back to you soon!";
        return RedirectToAction("Contact");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
