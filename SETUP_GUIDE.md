# FAQ Assistant API - Quick Setup Guide

This guide will help you get the FAQ Assistant API up and running quickly.

## Prerequisites Checklist

- [ ] .NET 8.0 SDK installed ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))
- [ ] SQL Server (any edition) installed
- [ ] Groq API Key ([Get Free Key](https://console.groq.com/))
- [ ] Your favorite IDE (Visual Studio 2022, VS Code, or Rider)

## Step-by-Step Setup

### 1. Database Setup (5 minutes)

#### Option A: Using SQL Server Management Studio (SSMS)
1. Open SSMS and connect to your SQL Server instance
2. Open and execute the SQL scripts in order:
   - `Database/01_CreateSchema.sql`
   - `Database/02_SeedData.sql`
   - `Database/03_StoredProcedures.sql`
3. Verify database creation: You should see `FAQAssistantDB` in the database list

#### Option B: Using sqlcmd (Command Line)
```bash
# Navigate to the Database folder
cd delta/Database

# Execute each script
sqlcmd -S localhost -i 01_CreateSchema.sql
sqlcmd -S localhost -i 02_SeedData.sql
sqlcmd -S localhost -i 03_StoredProcedures.sql
```

### 2. Configure Connection String (2 minutes)

Edit `FAQAssistant.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=FAQAssistantDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**Common Server Names:**
- SQL Server Express: `localhost\\SQLEXPRESS`
- SQL Server LocalDB: `(localdb)\\mssqllocaldb`
- SQL Server Standard: `localhost`
- Remote Server: `your-server-name.database.windows.net` (for Azure SQL)

### 3. Get Groq API Key (2 minutes)

1. Go to https://console.groq.com/
2. Sign up for a free account
3. Navigate to API Keys section
4. Create a new API key
5. Copy the API key

### 4. Configure AI Settings (1 minute)

Edit `FAQAssistant.API/appsettings.json`:

```json
{
  "AI": {
    "ApiKey": "PASTE_YOUR_GROQ_API_KEY_HERE",
    "Endpoint": "https://api.groq.com/openai/v1/chat/completions",
    "Model": "llama-3.1-70b-versatile"
  }
}
```

### 5. Restore NuGet Packages (1 minute)

#### Using Visual Studio
1. Open `FAQAssistant.sln`
2. Right-click on solution → Restore NuGet Packages
3. Wait for packages to restore

#### Using Command Line
```bash
cd delta
dotnet restore
```

### 6. Run the Application (1 minute)

#### Using Visual Studio
1. Set `FAQAssistant.API` as startup project
2. Press F5 or click "Run"
3. Browser will open automatically with Swagger UI

#### Using Command Line
```bash
cd delta/FAQAssistant.API
dotnet run
```

Then open your browser to:
- `https://localhost:5001` (Swagger UI)
- `http://localhost:5000` (HTTP endpoint)

## Verification Steps

### Test 1: Health Check
```bash
curl http://localhost:5000/health
```

Expected response:
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-01T12:00:00Z",
  "service": "FAQ Assistant API"
}
```

### Test 2: Get All Categories
Open Swagger UI and try:
```
GET /api/categories
```

You should see 6 pre-populated categories (Billing, Account Setup, etc.)

### Test 3: Search FAQs
```
GET /api/faqs?searchTerm=password
```

Should return FAQs related to passwords

### Test 4: AI Suggestion (Optional)
```
POST /api/faqs/suggest-answer
{
  "question": "How do I export my data?"
}
```

Should return an AI-generated answer (requires valid Groq API key)

## Running Tests

```bash
cd delta/FAQAssistant.Tests
dotnet test
```

Expected: All tests should pass ✅

## Common Issues & Solutions

### Issue 1: Database Connection Failed
**Error:** "Cannot open database"

**Solution:**
- Verify SQL Server is running
- Check connection string in `appsettings.json`
- Ensure database was created successfully
- Try using `(localdb)\\mssqllocaldb` for LocalDB

### Issue 2: AI Service Returns 401
**Error:** "Unauthorized" or "Invalid API key"

**Solution:**
- Verify Groq API key is correct
- Ensure no extra spaces in the API key
- Check if API key is active at https://console.groq.com/

### Issue 3: Port Already in Use
**Error:** "Address already in use"

**Solution:**
Edit `FAQAssistant.API/Properties/launchSettings.json` and change ports:
```json
"applicationUrl": "https://localhost:7001;http://localhost:6000"
```

### Issue 4: Packages Not Restoring
**Solution:**
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore again
cd delta
dotnet restore
```

## Testing with Swagger UI

Once the API is running, you can test all endpoints using Swagger:

1. Navigate to `https://localhost:5001`
2. Expand any endpoint (e.g., "POST /api/faqs")
3. Click "Try it out"
4. Fill in the request body
5. Click "Execute"
6. View the response

## Sample Data Overview

The seed script (`02_SeedData.sql`) creates:
- **4 Users**: john.doe, jane.smith, admin, bob.wilson
- **6 Categories**: Billing, Account Setup, Technical Support, Features, API Documentation, Security
- **14 Tags**: Invoice, Refund, Payment, Integration, Authentication, API, Bug, How-to, Configuration, Reporting, Campaign, Optimization, Troubleshooting, Best Practices
- **13 FAQs**: Covering various topics across different categories

## Next Steps

1. ✅ Explore the API endpoints using Swagger UI
2. ✅ Try creating your own FAQs
3. ✅ Test the AI answer suggestion feature
4. ✅ Review the code structure in your IDE
5. ✅ Run the unit tests
6. ✅ Check out the README.md for detailed API documentation

## Need Help?

- Review the main README.md for comprehensive documentation
- Check the code comments for implementation details
- Examine the test files for usage examples

## Production Deployment Checklist

Before deploying to production:

- [ ] Change default user authentication (currently hardcoded userId = 1)
- [ ] Set up proper JWT/OAuth authentication
- [ ] Move sensitive configuration to environment variables or Azure Key Vault
- [ ] Enable HTTPS only (remove HTTP endpoint)
- [ ] Set up proper logging (Application Insights, Serilog, etc.)
- [ ] Configure CORS for specific origins (not AllowAll)
- [ ] Set up rate limiting for AI endpoint
- [ ] Enable database migrations for schema updates
- [ ] Configure connection string for production database
- [ ] Set up CI/CD pipeline
- [ ] Enable monitoring and alerting

---

**Setup complete!** 🎉

You're now ready to use the FAQ Assistant API.
