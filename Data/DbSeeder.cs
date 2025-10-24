using HospitalWebsite.Models;
using HospitalWebsite.Services;
using MongoDB.Driver;

namespace HospitalWebsite.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDataAsync(MongoDbService dbService)
        {
            // Check if data already exists
            var existingDoctors = await dbService.Doctors.CountDocumentsAsync(_ => true);
            if (existingDoctors > 0) return; // Data already seeded

            // Seed Departments
            var departments = new List<Department>
            {
                new Department { Name = "Cardiology", Description = "Heart and cardiovascular care", IconClass = "fas fa-heartbeat", DoctorCount = 12, IsActive = true },
                new Department { Name = "Neurology", Description = "Brain and nervous system treatment", IconClass = "fas fa-brain", DoctorCount = 8, IsActive = true },
                new Department { Name = "Orthopedics", Description = "Bone and joint specialists", IconClass = "fas fa-bone", DoctorCount = 10, IsActive = true },
                new Department { Name = "Pediatrics", Description = "Children's health and wellness", IconClass = "fas fa-baby", DoctorCount = 15, IsActive = true },
                new Department { Name = "Dermatology", Description = "Skin care and treatment", IconClass = "fas fa-hand-sparkles", DoctorCount = 6, IsActive = true },
                new Department { Name = "Gynecology", Description = "Women's health services", IconClass = "fas fa-female", DoctorCount = 9, IsActive = true }
            };
            await dbService.Departments.InsertManyAsync(departments);

            // Seed Doctors
            var doctors = new List<Doctor>
            {
                new Doctor { Name = "Dr. Sarah Johnson", Specialization = "Cardiologist", Department = "Cardiology", Qualification = "MD, FACC", Experience = 15, Email = "sarah.j@hospital.com", PhoneNumber = "+1234567890", ImageUrl = "https://images.unsplash.com/photo-1559839734-2b71ea197ec2?w=300&h=300&fit=crop", Bio = "Expert in cardiovascular diseases with over 15 years of experience.", AvailableDays = new List<string> { "Monday", "Wednesday", "Friday" }, AvailableTime = "9:00 AM - 5:00 PM", IsAvailable = true },
                new Doctor { Name = "Dr. Michael Chen", Specialization = "Neurologist", Department = "Neurology", Qualification = "MD, PhD", Experience = 12, Email = "michael.c@hospital.com", PhoneNumber = "+1234567891", ImageUrl = "https://images.unsplash.com/photo-1612349317150-e413f6a5b16d?w=300&h=300&fit=crop", Bio = "Specialized in treating neurological disorders.", AvailableDays = new List<string> { "Tuesday", "Thursday" }, AvailableTime = "10:00 AM - 6:00 PM", IsAvailable = true },
                new Doctor { Name = "Dr. Emily Williams", Specialization = "Pediatrician", Department = "Pediatrics", Qualification = "MD, FAAP", Experience = 10, Email = "emily.w@hospital.com", PhoneNumber = "+1234567892", ImageUrl = "https://images.unsplash.com/photo-1594824476967-48c8b964273f?w=300&h=300&fit=crop", Bio = "Compassionate care for children of all ages.", AvailableDays = new List<string> { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" }, AvailableTime = "8:00 AM - 4:00 PM", IsAvailable = true },
                new Doctor { Name = "Dr. David Martinez", Specialization = "Orthopedic Surgeon", Department = "Orthopedics", Qualification = "MD, FAAOS", Experience = 18, Email = "david.m@hospital.com", PhoneNumber = "+1234567893", ImageUrl = "https://images.unsplash.com/photo-1622253692010-333f2da6031d?w=300&h=300&fit=crop", Bio = "Expert in joint replacement and sports injuries.", AvailableDays = new List<string> { "Monday", "Wednesday", "Friday" }, AvailableTime = "9:00 AM - 3:00 PM", IsAvailable = true },
                new Doctor { Name = "Dr. Lisa Anderson", Specialization = "Dermatologist", Department = "Dermatology", Qualification = "MD, FAAD", Experience = 8, Email = "lisa.a@hospital.com", PhoneNumber = "+1234567894", ImageUrl = "https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?w=300&h=300&fit=crop", Bio = "Specialized in skin care and cosmetic procedures.", AvailableDays = new List<string> { "Tuesday", "Thursday", "Saturday" }, AvailableTime = "10:00 AM - 6:00 PM", IsAvailable = true },
                new Doctor { Name = "Dr. Robert Taylor", Specialization = "Gynecologist", Department = "Gynecology", Qualification = "MD, FACOG", Experience = 14, Email = "robert.t@hospital.com", PhoneNumber = "+1234567895", ImageUrl = "https://images.unsplash.com/photo-1582750433449-648ed127bb54?w=300&h=300&fit=crop", Bio = "Women's health specialist with comprehensive care.", AvailableDays = new List<string> { "Monday", "Tuesday", "Wednesday", "Friday" }, AvailableTime = "9:00 AM - 5:00 PM", IsAvailable = true },
                new Doctor { Name = "Dr. Jennifer Lee", Specialization = "Cardiologist", Department = "Cardiology", Qualification = "MD, FACC", Experience = 11, Email = "jennifer.l@hospital.com", PhoneNumber = "+1234567896", ImageUrl = "https://images.unsplash.com/photo-1614608682850-e0d6ed316d47?w=300&h=300&fit=crop", Bio = "Heart disease prevention and treatment expert.", AvailableDays = new List<string> { "Tuesday", "Thursday", "Friday" }, AvailableTime = "8:00 AM - 4:00 PM", IsAvailable = true },
                new Doctor { Name = "Dr. James Wilson", Specialization = "Neurologist", Department = "Neurology", Qualification = "MD, FAAN", Experience = 16, Email = "james.w@hospital.com", PhoneNumber = "+1234567897", ImageUrl = "https://images.unsplash.com/photo-1537368910025-700350fe46c7?w=300&h=300&fit=crop", Bio = "Expert in stroke and epilepsy treatment.", AvailableDays = new List<string> { "Monday", "Wednesday", "Friday" }, AvailableTime = "9:00 AM - 5:00 PM", IsAvailable = true }
            };
            await dbService.Doctors.InsertManyAsync(doctors);

            // Seed Services
            var services = new List<Service>
            {
                new Service { Title = "Emergency Care", Description = "24/7 emergency medical services for urgent health needs.", IconClass = "fas fa-ambulance", IsFeatured = true },
                new Service { Title = "Laboratory Services", Description = "State-of-the-art diagnostic and testing facilities.", IconClass = "fas fa-flask", IsFeatured = true },
                new Service { Title = "Radiology & Imaging", Description = "Advanced imaging services including MRI, CT, and X-ray.", IconClass = "fas fa-x-ray", IsFeatured = true },
                new Service { Title = "Pharmacy", Description = "In-house pharmacy with a wide range of medications.", IconClass = "fas fa-pills", IsFeatured = false },
                new Service { Title = "Physical Therapy", Description = "Rehabilitation and physical therapy services.", IconClass = "fas fa-walking", IsFeatured = false },
                new Service { Title = "Surgery", Description = "Modern operating theaters with expert surgical teams.", IconClass = "fas fa-user-md", IsFeatured = true }
            };
            await dbService.Services.InsertManyAsync(services);

            // Seed Gallery Images
            var galleryImages = new List<GalleryImage>
            {
                new GalleryImage { Title = "Main Reception", Description = "Our modern and welcoming reception area", ImageUrl = "https://images.unsplash.com/photo-1519494026892-80bbd2d6fd0d?w=400&h=300&fit=crop", Category = "Facility" },
                new GalleryImage { Title = "Patient Rooms", Description = "Comfortable and well-equipped patient rooms", ImageUrl = "https://images.unsplash.com/photo-1631217868264-e5b90bb7e133?w=400&h=300&fit=crop", Category = "Facility" },
                new GalleryImage { Title = "Operating Theater", Description = "State-of-the-art surgical facilities", ImageUrl = "https://images.unsplash.com/photo-1579684385127-1ef15d508118?w=400&h=300&fit=crop", Category = "Facility" },
                new GalleryImage { Title = "Medical Equipment", Description = "Advanced medical technology", ImageUrl = "https://images.unsplash.com/photo-1530026405186-ed1f139313f8?w=400&h=300&fit=crop", Category = "General" },
                new GalleryImage { Title = "Waiting Area", Description = "Comfortable waiting areas for patients and families", ImageUrl = "https://images.unsplash.com/photo-1512678080530-7760d81faba6?w=400&h=300&fit=crop", Category = "Facility" },
                new GalleryImage { Title = "Medical Staff", Description = "Our dedicated team of healthcare professionals", ImageUrl = "https://images.unsplash.com/photo-1638202993928-7267aad84c31?w=400&h=300&fit=crop", Category = "Staff" }
            };
            await dbService.Gallery.InsertManyAsync(galleryImages);

            // Seed Reviews
            var reviews = new List<Review>
            {
                new Review { PatientName = "John Smith", ReviewText = "Excellent care and professional staff. The doctors here are truly caring and knowledgeable.", Rating = 5, Treatment = "Cardiology Treatment", IsApproved = true },
                new Review { PatientName = "Mary Johnson", ReviewText = "The facilities are top-notch and the medical team is outstanding. Highly recommend!", Rating = 5, Treatment = "Orthopedic Surgery", IsApproved = true },
                new Review { PatientName = "Robert Brown", ReviewText = "Professional service and compassionate care. Thank you for taking such good care of me.", Rating = 5, Treatment = "Neurology Consultation", IsApproved = true },
                new Review { PatientName = "Sarah Davis", ReviewText = "Amazing experience from start to finish. The staff made me feel comfortable and safe.", Rating = 5, Treatment = "Pediatric Care", IsApproved = true },
                new Review { PatientName = "Michael Wilson", ReviewText = "Great hospital with modern equipment and excellent doctors. Very satisfied with the treatment.", Rating = 4, Treatment = "Dermatology Treatment", IsApproved = true },
                new Review { PatientName = "Jennifer Martinez", ReviewText = "Wonderful care and attention. The medical team went above and beyond to help me.", Rating = 5, Treatment = "Gynecology Services", IsApproved = true }
            };
            await dbService.Reviews.InsertManyAsync(reviews);

            // Create default admin user
            var adminUser = new User
            {
                FullName = "Admin User",
                Email = "admin@hospital.com",
                Password = "admin123", // In production, this should be hashed!
                PhoneNumber = "+1234567890",
                IsAdmin = true,
                CreatedAt = DateTime.Now
            };
            await dbService.Users.InsertOneAsync(adminUser);
        }
    }
}
