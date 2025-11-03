# FAQ Assistant API - Backend Assignment

A comprehensive REST API backend for a FAQ Assistant system with AI-powered answer suggestions. Built with ASP.NET Core Web API, Entity Framework Core, and integrated with Groq's LLM for intelligent answer generation.

## 📋 Table of Contents

- [Features](#features)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Database Design](#database-design)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Testing](#testing)
- [Bonus Features Implemented](#bonus-features-implemented)

## ✨ Features

- **CRUD Operations** for FAQs, Categories, and Tags
- **Advanced Search & Filtering** with pagination support
- **AI-Powered Answer Suggestions** using Groq's LLM (llama-3.1-70b-versatile)
- **Caching System** for AI suggestions (1-hour cache)
- **Feedback System** (helpful/not helpful votes)
- **View Tracking** for FAQs
- **Soft Delete** functionality
- **Comprehensive Validation** with data annotations
- **RESTful API Design** with consistent response format
- **Unit & Integration Tests** with xUnit

## 🏗️ Architecture

The solution follows Clean Architecture principles with three main layers:

```
FAQAssistant/
├── FAQAssistant.API/              # Presentation Layer (Controllers, Program.cs)
├── FAQAssistant.Core/             # Domain Layer (Models, DTOs, Interfaces)
├── FAQAssistant.Infrastructure/   # Infrastructure Layer (Repositories, DbContext, Services)
├── FAQAssistant.Tests/            # Test Project
└── Database/                      # SQL Scripts
```

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0 Web API
- **Database**: SQL Server with Entity Framework Core 8.0
- **ORM**: Entity Framework Core (Code First)
- **AI Integration**: Groq API (llama-3.1-70b-versatile)
- **Caching**: In-Memory Cache
- **Testing**: xUnit, Moq, In-Memory Database
- **Documentation**: Swagger/OpenAPI
- **Architecture**: Clean Architecture / Repository Pattern

## 💾 Database Design

### Entity Relationship Diagram

```
Users (1) ─────< (M) FAQs (M) >─────< (M) Tags
                      │
                      │ (M)
                      │
                      ▼
                   (1) Categories
```

### Tables

#### Users
- `UserId` (PK, INT, Identity)
- `Username` (NVARCHAR(100), Unique)
- `Email` (NVARCHAR(255), Unique)
- `FullName` (NVARCHAR(200))
- `PasswordHash` (NVARCHAR(255))
- `CreatedAt` (DATETIME2)
- `UpdatedAt` (DATETIME2)
- `IsActive` (BIT)

#### Categories
- `CategoryId` (PK, INT, Identity)
- `Name` (NVARCHAR(100), Unique)
- `Description` (NVARCHAR(500))
- `CreatedAt` (DATETIME2)
- `UpdatedAt` (DATETIME2)
- `IsActive` (BIT)

#### Tags
- `TagId` (PK, INT, Identity)
- `Name` (NVARCHAR(50), Unique)
- `CreatedAt` (DATETIME2)
- `IsActive` (BIT)

#### FAQs
- `FaqId` (PK, INT, Identity)
- `Question` (NVARCHAR(500))
- `Answer` (NVARCHAR(MAX))
- `CategoryId` (FK to Categories)
- `CreatedByUserId` (FK to Users)
- `UpdatedByUserId` (FK to Users, Nullable)
- `CreatedAt` (DATETIME2)
- `UpdatedAt` (DATETIME2)
- `ViewCount` (INT)
- `HelpfulCount` (INT)
- `NotHelpfulCount` (INT)
- `IsPublished` (BIT)
- `IsActive` (BIT)

#### FAQTags (Junction Table)
- `FaqId` (PK, FK to FAQs)
- `TagId` (PK, FK to Tags)
- `CreatedAt` (DATETIME2)

### Normalization
- Database follows **3NF (Third Normal Form)**
- No transitive dependencies
- All foreign key relationships properly defined with cascading rules

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB, Express, or Full)
- Groq API Key (Free tier available at https://console.groq.com/)

### Installation Steps

1. **Clone or extract the project**

2. **Set up the database**

```bash
# Navigate to the Database folder
cd delta/Database

# Run the SQL scripts in order (using SSMS or sqlcmd):
# 1. 01_CreateSchema.sql - Creates tables and relationships
# 2. 02_SeedData.sql - Inserts sample data
# 3. 03_StoredProcedures.sql - Creates stored procedures
```

3. **Configure the API**

Edit `FAQAssistant.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FAQAssistantDB;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "AI": {
    "ApiKey": "YOUR_GROQ_API_KEY_HERE",
    "Endpoint": "https://api.groq.com/openai/v1/chat/completions",
    "Model": "llama-3.1-70b-versatile"
  }
}
```

4. **Restore packages and run**

```bash
cd delta/FAQAssistant.API
dotnet restore
dotnet run
```

5. **Access the API**

- Swagger UI: `https://localhost:5001` or `http://localhost:5000`
- API Base URL: `https://localhost:5001/api`

## 📡 API Endpoints

### Standard Response Format

All endpoints return responses in this format:

```json
{
  "success": true,
  "message": "Success",
  "data": { /* response data */ },
  "errors": [],
  "timestamp": "2024-01-01T00:00:00Z"
}
```

### FAQs Endpoints

#### 1. Get FAQ by ID
```
GET /api/faqs/{id}
```

**Response:**
```json
{
  "success": true,
  "message": "FAQ retrieved successfully",
  "data": {
    "faqId": 1,
    "question": "How do I download my invoice?",
    "answer": "To download your invoice: 1. Log in to your account...",
    "categoryId": 1,
    "categoryName": "Billing",
    "createdByUserId": 1,
    "createdByUsername": "john.doe",
    "createdByFullName": "John Doe",
    "updatedByUserId": null,
    "updatedByUsername": null,
    "updatedByFullName": null,
    "createdAt": "2024-01-01T10:00:00Z",
    "updatedAt": "2024-01-01T10:00:00Z",
    "viewCount": 146,
    "helpfulCount": 23,
    "notHelpfulCount": 2,
    "isPublished": true,
    "tags": [
      {
        "tagId": 1,
        "name": "Invoice",
        "createdAt": "2024-01-01T09:00:00Z",
        "usageCount": 0
      }
    ]
  },
  "errors": [],
  "timestamp": "2024-01-01T12:00:00Z"
}
```

#### 2. Search FAQs
```
GET /api/faqs?searchTerm={term}&categoryId={id}&tagId={id}&pageNumber={num}&pageSize={size}
```

**Query Parameters:**
- `searchTerm` (optional): Search in question and answer
- `categoryId` (optional): Filter by category
- `tagId` (optional): Filter by tag
- `pageNumber` (default: 1): Page number
- `pageSize` (default: 10, max: 50): Items per page

**Example Request:**
```
GET /api/faqs?searchTerm=password&pageNumber=1&pageSize=10
```

**Response:**
```json
{
  "success": true,
  "message": "FAQs retrieved successfully",
  "data": {
    "items": [
      {
        "faqId": 5,
        "question": "How do I reset my password?",
        "answer": "To reset your password: 1. Click 'Forgot Password'...",
        "categoryId": 2,
        "categoryName": "Account Setup",
        "tags": [
          { "tagId": 5, "name": "Authentication" },
          { "tagId": 8, "name": "How-to" }
        ]
      }
    ],
    "totalCount": 1,
    "totalPages": 1,
    "currentPage": 1,
    "pageSize": 10
  }
}
```

#### 3. Create FAQ
```
POST /api/faqs
```

**Request Body:**
```json
{
  "question": "How do I integrate the API with my application?",
  "answer": "To integrate our API: 1. Obtain API credentials from Settings > API Access...",
  "categoryId": 5,
  "tagIds": [6, 4]
}
```

**Validation Rules:**
- `question`: Required, 10-500 characters
- `answer`: Required, minimum 20 characters
- `categoryId`: Required, must be > 0
- `tagIds`: Optional array of tag IDs

**Response:**
```json
{
  "success": true,
  "message": "FAQ created successfully",
  "data": {
    "faqId": 14,
    "question": "How do I integrate the API with my application?",
    "answer": "To integrate our API: 1. Obtain API credentials...",
    "categoryId": 5,
    "categoryName": "API Documentation",
    "tags": [
      { "tagId": 6, "name": "API" },
      { "tagId": 4, "name": "Integration" }
    ]
  }
}
```

#### 4. Update FAQ
```
PUT /api/faqs/{id}
```

**Request Body:** Same as Create FAQ

**Response:** Same format as Get FAQ by ID

#### 5. Delete FAQ
```
DELETE /api/faqs/{id}
```

**Response:** `204 No Content` (Soft delete - sets IsActive to false)

#### 6. Record Feedback
```
POST /api/faqs/{id}/feedback
```

**Request Body:**
```json
{
  "isHelpful": true
}
```

**Response:**
```json
{
  "success": true,
  "message": "Feedback recorded successfully",
  "data": {
    "faqId": 1,
    "helpfulCount": 24,
    "notHelpfulCount": 2
  }
}
```

#### 7. AI Answer Suggestion
```
POST /api/faqs/suggest-answer
```

**Request Body:**
```json
{
  "question": "What are the system requirements for using DeltaX platform?",
  "context": "DeltaX is a cloud-based advertising platform"
}
```

**Validation Rules:**
- `question`: Required, 10-500 characters
- `context`: Optional, max 1000 characters

**Response:**
```json
{
  "success": true,
  "message": "Answer suggestion generated successfully",
  "data": {
    "suggestedAnswer": "The DeltaX platform system requirements are:\n\n1. **Browser Requirements:**\n   - Modern web browser (Chrome 90+, Firefox 88+, Safari 14+, Edge 90+)\n   - JavaScript enabled\n   - Cookies enabled\n\n2. **Internet Connection:**\n   - Minimum 10 Mbps for smooth performance\n   - Recommended 25 Mbps for optimal experience\n\n3. **Screen Resolution:**\n   - Minimum 1280x720\n   - Recommended 1920x1080 or higher\n\n4. **Additional Requirements:**\n   - PDF viewer for reports\n   - Modern operating system (Windows 10+, macOS 10.15+, or latest Linux distributions)",
    "model": "llama-3.1-70b-versatile",
    "tokensUsed": 245,
    "fromCache": false
  }
}
```

**Note:** AI suggestions are cached for 1 hour. Subsequent identical questions return cached results with `fromCache: true`.

#### 8. Get Statistics
```
GET /api/faqs/statistics
```

**Response:**
```json
{
  "success": true,
  "message": "Statistics retrieved successfully",
  "data": {
    "totalFAQs": 13,
    "totalCategories": 6,
    "totalTags": 14,
    "totalUsers": 4,
    "totalViews": 1456,
    "totalHelpfulVotes": 287,
    "totalNotHelpfulVotes": 23
  }
}
```

### Categories Endpoints

#### 1. Get All Categories
```
GET /api/categories
```

**Response:**
```json
{
  "success": true,
  "message": "Categories retrieved successfully",
  "data": [
    {
      "categoryId": 1,
      "name": "Billing",
      "description": "Questions related to billing, invoices, and payments",
      "createdAt": "2024-01-01T09:00:00Z",
      "updatedAt": "2024-01-01T09:00:00Z",
      "faqCount": 3
    },
    {
      "categoryId": 2,
      "name": "Account Setup",
      "description": "Questions about account creation and configuration",
      "createdAt": "2024-01-01T09:00:00Z",
      "updatedAt": "2024-01-01T09:00:00Z",
      "faqCount": 2
    }
  ]
}
```

#### 2. Get Category by ID
```
GET /api/categories/{id}
```

**Response:** Same format as single category in Get All

#### 3. Create Category
```
POST /api/categories
```

**Request Body:**
```json
{
  "name": "Mobile App",
  "description": "Questions related to mobile application usage"
}
```

**Validation Rules:**
- `name`: Required, 2-100 characters, must be unique
- `description`: Optional, max 500 characters

#### 4. Update Category
```
PUT /api/categories/{id}
```

**Request Body:** Same as Create Category

#### 5. Delete Category
```
DELETE /api/categories/{id}
```

**Note:** Cannot delete categories that have associated FAQs. Returns `400 Bad Request` if FAQs exist.

### Tags Endpoints

#### 1. Get All Tags
```
GET /api/tags
```

**Response:**
```json
{
  "success": true,
  "message": "Tags retrieved successfully",
  "data": [
    {
      "tagId": 1,
      "name": "Invoice",
      "createdAt": "2024-01-01T09:00:00Z",
      "usageCount": 3
    },
    {
      "tagId": 2,
      "name": "Refund",
      "createdAt": "2024-01-01T09:00:00Z",
      "usageCount": 1
    }
  ]
}
```

#### 2. Get Tag by ID
```
GET /api/tags/{id}
```

#### 3. Create Tag
```
POST /api/tags
```

**Request Body:**
```json
{
  "name": "Performance"
}
```

**Validation Rules:**
- `name`: Required, 2-50 characters, alphanumeric with spaces and hyphens only

#### 4. Update Tag
```
PUT /api/tags/{id}
```

#### 5. Delete Tag
```
DELETE /api/tags/{id}
```

### Health Check

```
GET /health
```

**Response:**
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-01T12:00:00Z",
  "service": "FAQ Assistant API"
}
```

## 🧪 Testing

The project includes comprehensive unit and integration tests.

### Running Tests

```bash
cd delta/FAQAssistant.Tests
dotnet test
```

### Test Coverage

- **Repository Tests**: FAQRepositoryTests.cs
  - CRUD operations
  - Search functionality
  - View count tracking
  - Feedback recording
  - Statistics aggregation

- **Controller Tests**: FAQsControllerTests.cs
  - All API endpoints
  - Error handling
  - Validation
  - Mocked dependencies

### Test Technologies

- xUnit for test framework
- Moq for mocking
- In-Memory Database for integration tests

## 🎁 Bonus Features Implemented

### ✅ 1. Caching for AI Suggestions
- Implemented SHA256-based cache key generation
- 1-hour cache expiration
- Reduces API calls and improves performance
- Cache hit indicator in response (`fromCache: true`)

### ✅ 2. Feedback System (Helpful/Not Helpful)
- Thumbs up/down voting
- Tracks `HelpfulCount` and `NotHelpfulCount`
- Available via `POST /api/faqs/{id}/feedback`

### ✅ 3. View Count Tracking
- Automatically increments when FAQ is retrieved
- Useful for analytics and popular content identification

### ✅ 4. Advanced Validation
- Data annotations on all DTOs
- Custom error messages
- Range and length validations
- Regular expressions for tag names

### ✅ 5. Statistics Endpoint
- Aggregate counts across all entities
- View counts and feedback statistics
- Useful for dashboards and reporting

## 🔒 Error Handling

The API implements comprehensive error handling:

- **400 Bad Request**: Validation errors
- **404 Not Found**: Resource doesn't exist
- **500 Internal Server Error**: Server-side errors
- **503 Service Unavailable**: AI service temporarily unavailable

All errors return the standard response format with populated `errors` array.

## 📝 Notes

- **Authentication**: Currently uses hardcoded user ID (userId = 1) for demo purposes. In production, this should be replaced with proper authentication middleware (JWT, OAuth, etc.)
- **AI Service**: Requires Groq API key. Get free access at https://console.groq.com/
- **Database**: Connection string assumes SQL Server LocalDB. Adjust for your environment.
- **Soft Deletes**: All delete operations are soft deletes (IsActive = false)

## 🔄 Future Enhancements

Potential improvements for production:

1. **Authentication & Authorization**
   - JWT token-based authentication
   - Role-based access control (Admin, User, etc.)

2. **Rate Limiting**
   - Implement rate limiting for AI endpoint
   - Prevent abuse and manage costs

3. **Audit Logging**
   - Track all CRUD operations
   - User activity monitoring

4. **Advanced Search**
   - Full-text search with SQL Server Full-Text Index
   - Elasticsearch integration for complex queries

5. **Monitoring & Logging**
   - Application Insights or Serilog
   - Performance metrics and alerting

## 👨‍💻 Development

### Project Structure Details

```
delta/
├── FAQAssistant.API/
│   ├── Controllers/           # API Controllers
│   ├── Properties/
│   ├── Program.cs            # Application entry point
│   ├── appsettings.json      # Configuration
│   └── FAQAssistant.API.csproj
│
├── FAQAssistant.Core/
│   ├── Models/               # Domain entities
│   ├── DTOs/                 # Data Transfer Objects
│   ├── Interfaces/           # Repository & Service interfaces
│   └── FAQAssistant.Core.csproj
│
├── FAQAssistant.Infrastructure/
│   ├── Data/                 # DbContext
│   ├── Repositories/         # Repository implementations
│   ├── Services/             # AI Service implementation
│   └── FAQAssistant.Infrastructure.csproj
│
├── FAQAssistant.Tests/
│   ├── Controllers/          # Controller tests
│   ├── Repositories/         # Repository tests
│   └── FAQAssistant.Tests.csproj
│
├── Database/
│   ├── 01_CreateSchema.sql
│   ├── 02_SeedData.sql
│   └── 03_StoredProcedures.sql
│
└── README.md
```

## 📄 License

This project is created as part of DeltaX Backend Engineering Assessment.

---

**Built with ❤️ for DeltaX Engineering Team**

For questions or issues, please contact the development team.
