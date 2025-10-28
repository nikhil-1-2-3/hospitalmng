# Quick Start Guide - Elite Care Hospital Website

## 🚀 Fast Setup (5 Minutes)

### Step 1: Install MongoDB

Choose ONE of these options:

#### Option A: Docker (Easiest - No Installation)
```bash
docker run -d -p 27017:27017 --name mongodb mongo:latest
```

#### Option B: Download MongoDB
1. Go to https://www.mongodb.com/try/download/community
2. Download MongoDB Community Server
3. Install with default settings
4. MongoDB will run automatically as a service

#### Option C: MongoDB Atlas (Cloud - Free)
1. Go to https://www.mongodb.com/cloud/atlas
2. Sign up for free
3. Create a free cluster
4. Get connection string
5. Update `appsettings.json`:
```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb+srv://YOUR_USERNAME:YOUR_PASSWORD@cluster.mongodb.net/",
    "DatabaseName": "HospitalDB"
  }
}
```

### Step 2: Run the Application

```bash
# Navigate to project folder (if not already there)
cd "c:\Users\nikhil singh\project"

# Restore packages (first time only)
dotnet restore

# Run the application
dotnet run
```

### Step 3: Open Your Browser

The application will automatically open at:
- **HTTPS**: https://localhost:5001
- **HTTP**: http://localhost:5000

### Step 4: Login

**Admin Credentials:**
- Email: `admin@hospital.com`
- Password: `admin123`

**Or create a new account** by clicking "Register"

---

## ✅ Verify MongoDB is Running

### For Local MongoDB Installation:

**Windows:**
```bash
# Check if MongoDB service is running
sc query MongoDB

# Or use mongosh to connect
mongosh
```

**macOS/Linux:**
```bash
# Check MongoDB status
sudo systemctl status mongod  # Linux
brew services list | grep mongo  # macOS

# Or connect with mongosh
mongosh
```

### For Docker:
```bash
# Check if container is running
docker ps

# View logs
docker logs mongodb
```

---

## 🐛 Troubleshooting

### Problem: "No connection could be made to MongoDB"

**Solution:**
1. Make sure MongoDB is running:
   - **Windows**: Check Services (Win+R → `services.msc` → look for "MongoDB")
   - **Docker**: Run `docker ps` to verify container is running
   - **Atlas**: Check your internet connection and connection string

2. Verify connection string in `appsettings.json`:
   ```json
   {
     "MongoDbSettings": {
       "ConnectionString": "mongodb://localhost:27017",
       "DatabaseName": "HospitalDB"
     }
   }
   ```

3. For Docker users, make sure port 27017 is not blocked:
   ```bash
   netstat -ano | findstr :27017
   ```

### Problem: "Port already in use"

**Solution:**
1. Another application is using port 5000/5001
2. Change the port in `Properties/launchSettings.json`:
   ```json
   "applicationUrl": "https://localhost:5002;http://localhost:5003"
   ```

### Problem: Page shows errors or doesn't load properly

**Solution:**
1. Clear browser cache (Ctrl+Shift+Delete)
2. Hard refresh (Ctrl+F5)
3. Try incognito/private mode
4. Check browser console for errors (F12)

---

## 📊 Sample Data

The application automatically creates:
- ✅ 8 Doctors across 6 departments
- ✅ 6 Departments (Cardiology, Neurology, Orthopedics, Pediatrics, Dermatology, Gynecology)
- ✅ 6 Medical Services
- ✅ 6 Gallery Images
- ✅ 6 Patient Reviews
- ✅ 1 Admin User (admin@hospital.com / admin123)

---

## 🎯 What to Try

### As a User:
1. **Browse Doctors** - Click "Doctors" in the navigation
2. **View Services** - Explore different medical services
3. **Check Gallery** - See hospital facilities
4. **Register** - Create a new account
5. **Book Appointment** - Schedule a visit with a doctor

### As an Admin:
1. **Login** with admin@hospital.com / admin123
2. **View Dashboard** - See statistics
3. **Manage Appointments** - Confirm or cancel appointments
4. **Add Doctor** - Create new doctor profile
5. **Edit Doctors** - Update doctor information

---

## 🔧 Development Commands

```bash
# Build the project
dotnet build

# Run the application
dotnet run

# Run with auto-reload (watch mode)
dotnet watch run

# Restore packages
dotnet restore

# Clean build artifacts
dotnet clean
```

---

## 📱 Test on Mobile

1. Find your local IP address:
   ```bash
   ipconfig  # Windows
   ifconfig  # macOS/Linux
   ```

2. Update `Properties/launchSettings.json`:
   ```json
   "applicationUrl": "https://0.0.0.0:5001;http://0.0.0.0:5000"
   ```

3. Access from mobile browser:
   ```
   https://YOUR_IP_ADDRESS:5001
   ```
   Example: `https://192.168.1.100:5001`

---

## 🎨 Customize the Website

### Change Colors:
Edit `wwwroot/css/site.css` - look for `:root` variables:
```css
:root {
    --primary-gradient: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    --secondary-gradient: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
    /* Change these colors to your brand colors */
}
```

### Change Hospital Name:
Edit `Views/Shared/_Layout.cshtml`:
```html
<span class="brand-text">Elite Care</span>
<!-- Change to your hospital name -->
```

### Change Contact Info:
Edit `Views/Home/Contact.cshtml` and the footer in `_Layout.cshtml`

---

## 📚 Learn More

- **ASP.NET Core MVC**: https://docs.microsoft.com/aspnet/core/mvc/
- **MongoDB**: https://docs.mongodb.com/
- **Bootstrap 5**: https://getbootstrap.com/docs/5.3/
- **AOS Animations**: https://michalsnik.github.io/aos/

---

## 🆘 Need Help?

1. Check the main `README.md` for detailed documentation
2. Review the code comments in Controllers and Views
3. MongoDB connection issues? See troubleshooting section above

---

**Happy Coding! 🎉**
