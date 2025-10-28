# MongoDB Setup Guide

## Quick MongoDB Installation

### Windows

1. **Download MongoDB Community Server**
   - Visit: https://www.mongodb.com/try/download/community
   - Select: Windows
   - Download the MSI installer

2. **Install MongoDB**
   - Run the downloaded MSI file
   - Choose "Complete" installation
   - Check "Install MongoDB as a Service"
   - Check "Install MongoDB Compass" (GUI tool)
   - Click "Install"

3. **Verify Installation**
   ```cmd
   # Open Command Prompt and run:
   mongosh
   
   # You should see MongoDB shell connect successfully
   ```

4. **MongoDB Service Management**
   ```cmd
   # Start MongoDB
   net start MongoDB
   
   # Stop MongoDB
   net stop MongoDB
   
   # Check status
   sc query MongoDB
   ```

---

### macOS

1. **Install using Homebrew**
   ```bash
   # Install Homebrew if not already installed
   /bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
   
   # Install MongoDB
   brew tap mongodb/brew
   brew install mongodb-community
   ```

2. **Start MongoDB**
   ```bash
   # Start as a service
   brew services start mongodb-community
   
   # Or run in foreground
   mongod --config /usr/local/etc/mongod.conf
   ```

3. **Verify Installation**
   ```bash
   mongosh
   ```

---

### Linux (Ubuntu/Debian)

1. **Import MongoDB GPG Key**
   ```bash
   curl -fsSL https://pgp.mongodb.com/server-7.0.asc | sudo gpg --dearmor -o /usr/share/keyrings/mongodb-archive-keyring.gpg
   ```

2. **Add MongoDB Repository**
   ```bash
   echo "deb [ arch=amd64,arm64 signed-by=/usr/share/keyrings/mongodb-archive-keyring.gpg ] https://repo.mongodb.org/apt/ubuntu jammy/mongodb-org/7.0 multiverse" | sudo tee /etc/apt/sources.list.d/mongodb-org-7.0.list
   ```

3. **Install MongoDB**
   ```bash
   sudo apt update
   sudo apt install -y mongodb-org
   ```

4. **Start MongoDB**
   ```bash
   sudo systemctl start mongod
   sudo systemctl enable mongod  # Start on boot
   sudo systemctl status mongod   # Check status
   ```

---

## Docker Installation (All Platforms)

**Easiest option for development!**

```bash
# Pull and run MongoDB
docker run -d \
  --name mongodb \
  -p 27017:27017 \
  -e MONGO_INITDB_ROOT_USERNAME=admin \
  -e MONGO_INITDB_ROOT_PASSWORD=admin123 \
  mongo:latest

# Check if running
docker ps

# View logs
docker logs mongodb

# Stop MongoDB
docker stop mongodb

# Start MongoDB (after stopped)
docker start mongodb

# Remove container
docker rm mongodb
```

**With persistent data:**
```bash
docker run -d \
  --name mongodb \
  -p 27017:27017 \
  -v mongodb_data:/data/db \
  mongo:latest
```

---

## MongoDB Atlas (Cloud - No Installation)

**Best for production and easy cloud access**

1. **Create Account**
   - Go to: https://www.mongodb.com/cloud/atlas
   - Click "Try Free"
   - Sign up with email or Google

2. **Create Cluster**
   - Choose "Build a Database"
   - Select "FREE" (M0 Sandbox)
   - Choose your cloud provider and region
   - Click "Create Cluster"

3. **Setup Database Access**
   - Go to "Database Access"
   - Add Database User
   - Choose username and password
   - Set user privileges to "Atlas Admin"

4. **Setup Network Access**
   - Go to "Network Access"
   - Add IP Address
   - For development: Click "Allow Access from Anywhere" (0.0.0.0/0)
   - For production: Add your specific IP

5. **Get Connection String**
   - Click "Connect" on your cluster
   - Choose "Connect your application"
   - Copy the connection string
   - Replace `<password>` with your actual password

6. **Update appsettings.json**
   ```json
   {
     "MongoDbSettings": {
       "ConnectionString": "mongodb+srv://username:password@cluster.mongodb.net/",
       "DatabaseName": "HospitalDB"
     }
   }
   ```

---

## Verify MongoDB Connection

### Using mongosh (MongoDB Shell)

```bash
# Connect to local MongoDB
mongosh

# Or connect with connection string
mongosh "mongodb://localhost:27017"

# For Atlas
mongosh "mongodb+srv://username:password@cluster.mongodb.net/"

# List databases
show dbs

# Use HospitalDB
use HospitalDB

# List collections
show collections

# Count documents in a collection
db.Doctors.countDocuments()
```

### Using MongoDB Compass (GUI)

1. Download from: https://www.mongodb.com/try/download/compass
2. Install and open
3. Connect using:
   - **Local**: `mongodb://localhost:27017`
   - **Atlas**: Your Atlas connection string
4. Browse databases and collections visually

---

## Troubleshooting

### Problem: "MongoDB not found" or "command not found"

**Solution:**
- Add MongoDB to your PATH environment variable
- **Windows**: `C:\Program Files\MongoDB\Server\7.0\bin`
- **macOS**: Should be automatic with Homebrew
- **Linux**: Should be automatic with apt

### Problem: "Connection refused" or "ECONNREFUSED"

**Solution:**
1. Check if MongoDB is running:
   ```bash
   # Windows
   sc query MongoDB
   
   # macOS
   brew services list
   
   # Linux
   sudo systemctl status mongod
   ```

2. Start MongoDB if not running:
   ```bash
   # Windows
   net start MongoDB
   
   # macOS
   brew services start mongodb-community
   
   # Linux
   sudo systemctl start mongod
   ```

3. Check if port 27017 is in use:
   ```bash
   # Windows
   netstat -ano | findstr :27017
   
   # macOS/Linux
   lsof -i :27017
   ```

### Problem: "Authentication failed"

**Solution:**
- For Atlas: Verify username and password
- Check if password has special characters (URL encode them)
- Verify IP is whitelisted in Atlas

### Problem: "Database not created"

**Solution:**
- MongoDB creates databases on first write
- Run the application once - it will auto-seed data
- Database will appear after seeding

---

## MongoDB GUI Tools

1. **MongoDB Compass** (Official)
   - https://www.mongodb.com/products/compass
   - Free, feature-rich

2. **Studio 3T** (Free for personal use)
   - https://studio3t.com/
   - Advanced features

3. **NoSQLBooster** (Free version available)
   - https://nosqlbooster.com/
   - SQL-like queries

---

## Production Recommendations

1. **Use MongoDB Atlas** for production
2. **Enable authentication** on local MongoDB
3. **Use strong passwords**
4. **Whitelist specific IPs** only
5. **Enable SSL/TLS**
6. **Regular backups**
7. **Monitor performance**
8. **Update regularly**

---

## Connection String Examples

```
# Local
mongodb://localhost:27017

# Local with auth
mongodb://username:password@localhost:27017

# Atlas
mongodb+srv://username:password@cluster.mongodb.net/

# Atlas with specific database
mongodb+srv://username:password@cluster.mongodb.net/HospitalDB

# Replica set
mongodb://host1:27017,host2:27017,host3:27017/?replicaSet=myReplicaSet
```

---

## Quick Test Script

Create a file `test-mongo.js`:
```javascript
// Test MongoDB connection
const { MongoClient } = require('mongodb');

const uri = "mongodb://localhost:27017";
const client = new MongoClient(uri);

async function testConnection() {
  try {
    await client.connect();
    console.log("✅ Connected to MongoDB successfully!");
    
    const db = client.db("test");
    await db.collection("test").insertOne({ test: true });
    console.log("✅ Database write test successful!");
    
  } catch (error) {
    console.error("❌ MongoDB connection failed:", error);
  } finally {
    await client.close();
  }
}

testConnection();
```

Run with: `node test-mongo.js`

---

## Need More Help?

- **MongoDB Documentation**: https://docs.mongodb.com/
- **Community Forums**: https://www.mongodb.com/community/forums/
- **Stack Overflow**: Search "mongodb" tag
