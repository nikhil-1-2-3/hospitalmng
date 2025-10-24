using MongoDB.Driver;
using HospitalWebsite.Models;
using Microsoft.Extensions.Options;

namespace HospitalWebsite.Services
{
    public class MongoDbService
    {
        private readonly IMongoDatabase _database;

        public MongoDbService(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
        public IMongoCollection<Doctor> Doctors => _database.GetCollection<Doctor>("Doctors");
        public IMongoCollection<Appointment> Appointments => _database.GetCollection<Appointment>("Appointments");
        public IMongoCollection<Department> Departments => _database.GetCollection<Department>("Departments");
        public IMongoCollection<Service> Services => _database.GetCollection<Service>("Services");
        public IMongoCollection<GalleryImage> Gallery => _database.GetCollection<GalleryImage>("Gallery");
        public IMongoCollection<Review> Reviews => _database.GetCollection<Review>("Reviews");
    }
}
