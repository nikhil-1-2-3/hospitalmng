namespace HospitalWebsite.Models
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = "mongodb://localhost:27017";
        public string DatabaseName { get; set; } = "HospitalDB";
        public string UsersCollectionName { get; set; } = "Users";
        public string DoctorsCollectionName { get; set; } = "Doctors";
        public string AppointmentsCollectionName { get; set; } = "Appointments";
        public string DepartmentsCollectionName { get; set; } = "Departments";
        public string ServicesCollectionName { get; set; } = "Services";
        public string GalleryCollectionName { get; set; } = "Gallery";
        public string ReviewsCollectionName { get; set; } = "Reviews";
    }
}
