# Elite Care Hospital Website

A next-level Hospital Advertisement Website built with **ASP.NET Core MVC** and **MongoDB**, featuring stunning ultra-modern UI with smooth animations, gradient backgrounds, glowing hover effects, and rich motion design.

## 🌟 Features

### Visual & UI Excellence
- ✨ **Stunning Homepage** with full-width hero section, hospital name, tagline, and CTA
- 🎨 **Ultra-Modern Design** with gradient backgrounds and glowing hover effects
- 🎭 **Smooth Animations** using AOS (Animate On Scroll) library
- 🚀 **Preloader Animation** for professional loading experience
- 📱 **Fully Responsive** - optimized for mobile, tablet, and desktop
- 🎪 **Parallax Effects** and scroll-triggered animations
- 💫 **Floating Action Buttons** for Emergency Call and Book Appointment

### Core Functionality
- 👨‍⚕️ **Doctors Section** - Browse expert doctors by department and specialization
- 🏥 **Departments** - Explore specialized medical departments
- 💼 **Services** - Comprehensive list of hospital services
- 🖼️ **Gallery** - Visual showcase of hospital facilities
- ⭐ **Patient Reviews** - Testimonials from satisfied patients
- 📅 **Appointment Booking** - Easy online appointment scheduling (Auth required)
- 🔐 **User Authentication** - Register/Login with cookie-based auth
- 👑 **Admin Panel** - Manage appointments, doctors, and profiles

### Technical Features
- 🗄️ **MongoDB** - Lightweight NoSQL database
- 🔒 **Authentication** - Cookie-based authentication system
- 📊 **Admin Dashboard** - View stats and manage hospital data
- 🎯 **Clean Architecture** - MVC pattern with organized structure
- 🚀 **Bootstrap 5** - Modern, responsive framework
- 💅 **Font Awesome 6** - Beautiful icon set
- 🎨 **Custom CSS** - Hand-crafted animations and effects

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core 9.0 MVC
- **Database**: MongoDB
- **Frontend**: 
  - Bootstrap 5
  - Font Awesome 6
  - AOS (Animate On Scroll)
  - jQuery
  - Custom CSS3 animations
- **Authentication**: ASP.NET Core Cookie Authentication

## 📋 Prerequisites

- .NET 9.0 SDK or later
- MongoDB (local installation or MongoDB Atlas)
- Visual Studio 2022 / VS Code / Rider

## 🚀 Getting Started

### 1. Clone the Repository
```bash
cd project
```

### 2. Install and Start MongoDB

**Option A: Local Installation (Recommended for Development)**
1. Download and install MongoDB Community Server from [mongodb.com](https://www.mongodb.com/try/download/community)
2. After installation, MongoDB should start automatically as a service
3. To verify MongoDB is running, open Command Prompt and run:
   ```bash
   mongosh
   ```
   If it connects, MongoDB is running!

4. If MongoDB is not running, start it:
   - **Windows**: MongoDB runs as a Windows service by default. You can start it from Services (services.msc)
   - **macOS/Linux**: 
     ```bash
     sudo systemctl start mongod  # Linux
     brew services start mongodb-community  # macOS
     ```

**Option B: MongoDB Atlas (Cloud - No Installation Required)**
1. Create a free account at [MongoDB Atlas](https://www.mongodb.com/cloud/atlas)
2. Create a free cluster (M0 Sandbox)
3. Add a database user with username and password
4. Whitelist your IP address (or use 0.0.0.0/0 for development)
5. Get your connection string (looks like: `mongodb+srv://username:password@cluster.mongodb.net/`)
6. Update `appsettings.json` with your Atlas connection string

**Option C: Run MongoDB with Docker**
```bash
docker run -d -p 27017:27017 --name mongodb mongo:latest
```

### 3. Configure Connection String

Update `appsettings.json`:
```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "HospitalDB"
  }
}
```

For MongoDB Atlas, use:
```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb+srv://username:password@cluster.mongodb.net/",
    "DatabaseName": "HospitalDB"
  }
}
```

### 4. Restore Dependencies
```bash
dotnet restore
```

### 5. Run the Application
```bash
dotnet run
```

The application will:
- Start on `https://localhost:5001` (or the configured port)
- Automatically seed the database with sample data on first run
- Open in your default browser

## 👤 Default Login Credentials

### Admin Account
- **Email**: admin@hospital.com
- **Password**: admin123

### Test User
You can register a new account or use the admin credentials above.

## 📁 Project Structure

```
HospitalWebsite/
├── Controllers/          # MVC Controllers
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── DoctorsController.cs
│   ├── AppointmentsController.cs
│   ├── AdminController.cs
│   ├── GalleryController.cs
│   └── ServicesController.cs
├── Models/              # Data Models
│   ├── User.cs
│   ├── Doctor.cs
│   ├── Appointment.cs
│   ├── HospitalModels.cs
│   └── MongoDbSettings.cs
├── Views/               # Razor Views
│   ├── Home/
│   ├── Account/
│   ├── Doctors/
│   ├── Appointments/
│   ├── Admin/
│   ├── Gallery/
│   ├── Services/
│   └── Shared/
├── Services/            # Business Logic
│   └── MongoDbService.cs
├── Data/                # Database Seeding
│   └── DbSeeder.cs
├── wwwroot/            # Static Files
│   ├── css/
│   │   ├── site.css
│   │   └── animations.css
│   └── js/
└── Program.cs          # Application Entry Point
```

## 🎨 Key Features Breakdown

### 1. **Homepage**
- Hero section with gradient background
- Animated statistics counter
- Featured departments
- Top doctors showcase
- Services overview
- Image gallery preview
- Patient testimonials
- Call-to-action sections

### 2. **Doctor Management**
- Browse doctors by department
- Search functionality
- Detailed doctor profiles
- Availability status
- Book appointments directly

### 3. **Appointment System**
- User authentication required
- Department-wise doctor filtering
- Date and time selection
- Appointment history
- Status tracking (Pending, Confirmed, Completed, Cancelled)

### 4. **Admin Panel**
- Dashboard with statistics
- Appointment management
- Doctor profile management
- Toggle doctor availability
- Update appointment status

### 5. **Responsive Design**
- Mobile-first approach
- Tablet optimized
- Desktop enhanced
- Touch-friendly interfaces

## 🎭 UI/UX Highlights

- **Gradient Backgrounds**: Modern purple/blue gradients
- **Hover Effects**: Smooth transitions with glowing effects
- **Card Animations**: Flip, zoom, and fade animations
- **Scroll Animations**: Elements animate as you scroll
- **Floating Buttons**: Fixed action buttons for quick access
- **Smooth Transitions**: All interactions are buttery smooth
- **Loading States**: Elegant preloader animation
- **Form Validation**: Client and server-side validation

## 🔐 Security Notes

**⚠️ Important for Production:**
- The current implementation stores passwords in **plain text** for demonstration purposes
- **Before deploying to production**, implement proper password hashing:
  - Use `BCrypt` or `Identity` framework
  - Add password strength requirements
  - Implement HTTPS only
  - Add CSRF protection
  - Implement rate limiting

## 🗄️ Database Collections

The application uses the following MongoDB collections:
- `Users` - User accounts and authentication
- `Doctors` - Doctor profiles and information
- `Appointments` - Patient appointments
- `Departments` - Hospital departments
- `Services` - Medical services offered
- `Gallery` - Hospital facility images
- `Reviews` - Patient testimonials

## 📝 Sample Data

The application includes sample data for:
- 8 Doctors across 6 departments
- 6 Medical services
- 6 Gallery images
- 6 Patient reviews
- 1 Admin user

## 🤝 Contributing

Feel free to fork this project and customize it for your needs!

## 📄 License

This project is open source and available for educational and commercial use.

## 🎯 Future Enhancements

Potential features to add:
- Email notifications for appointments
- SMS reminders
- Online payment integration
- Doctor availability calendar
- Patient medical records
- Prescription management
- Live chat support
- Multi-language support
- Blog/News section
- Insurance integration

## 📞 Support

For questions or issues, please create an issue in the repository.

---

**Built with ❤️ for better healthcare**
