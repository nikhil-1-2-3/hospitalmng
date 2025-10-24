using Microsoft.AspNetCore.Mvc;
using HospitalWebsite.Models;
using HospitalWebsite.Services;
using MongoDB.Driver;

namespace HospitalWebsite.Controllers
{
    public class GalleryController : Controller
    {
        private readonly MongoDbService _mongoDbService;

        public GalleryController(MongoDbService mongoDbService)
        {
            _mongoDbService = mongoDbService;
        }

        public async Task<IActionResult> Index(string? category = null)
        {
            var filter = Builders<GalleryImage>.Filter.Empty;

            if (!string.IsNullOrEmpty(category))
            {
                filter = Builders<GalleryImage>.Filter.Eq(g => g.Category, category);
            }

            var images = await _mongoDbService.Gallery.Find(filter).ToListAsync();

            ViewBag.SelectedCategory = category;
            ViewBag.Categories = new List<string> { "General", "Facility", "Staff", "Events" };

            return View(images);
        }
    }
}
