using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HospitalWebsite.Models
{
    public class Department
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string IconClass { get; set; } = "fas fa-hospital";

        public string ImageUrl { get; set; } = string.Empty;

        public int DoctorCount { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class Service
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string IconClass { get; set; } = "fas fa-heartbeat";

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsFeatured { get; set; } = false;
    }

    public class GalleryImage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string Category { get; set; } = "General"; // General, Facility, Staff, Events

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }

    public class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string ReviewText { get; set; } = string.Empty;

        public int Rating { get; set; } = 5;

        public string Treatment { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = "/images/avatar.png";

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsApproved { get; set; } = true;
    }
}
