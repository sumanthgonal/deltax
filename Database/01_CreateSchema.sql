-- FAQ Assistant Database Schema
-- This script creates all necessary tables, relationships, and constraints

-- Drop tables if they exist (for clean setup)
IF OBJECT_ID('FAQTags', 'U') IS NOT NULL DROP TABLE FAQTags;
IF OBJECT_ID('FAQs', 'U') IS NOT NULL DROP TABLE FAQs;
IF OBJECT_ID('Tags', 'U') IS NOT NULL DROP TABLE Tags;
IF OBJECT_ID('Categories', 'U') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

-- Users Table
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    FullName NVARCHAR(200) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Users_Email CHECK (Email LIKE '%_@__%.__%')
);

-- Categories Table
CREATE TABLE Categories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsActive BIT NOT NULL DEFAULT 1
);

-- Tags Table
CREATE TABLE Tags (
    TagId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL UNIQUE,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    IsActive BIT NOT NULL DEFAULT 1
);

-- FAQs Table
CREATE TABLE FAQs (
    FaqId INT PRIMARY KEY IDENTITY(1,1),
    Question NVARCHAR(500) NOT NULL,
    Answer NVARCHAR(MAX) NOT NULL,
    CategoryId INT NOT NULL,
    CreatedByUserId INT NOT NULL,
    UpdatedByUserId INT,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    ViewCount INT NOT NULL DEFAULT 0,
    HelpfulCount INT NOT NULL DEFAULT 0,
    NotHelpfulCount INT NOT NULL DEFAULT 0,
    IsPublished BIT NOT NULL DEFAULT 1,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_FAQs_Category FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId),
    CONSTRAINT FK_FAQs_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId),
    CONSTRAINT FK_FAQs_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES Users(UserId)
);

-- FAQTags Junction Table (Many-to-Many relationship)
CREATE TABLE FAQTags (
    FaqId INT NOT NULL,
    TagId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    PRIMARY KEY (FaqId, TagId),
    CONSTRAINT FK_FAQTags_FAQ FOREIGN KEY (FaqId) REFERENCES FAQs(FaqId) ON DELETE CASCADE,
    CONSTRAINT FK_FAQTags_Tag FOREIGN KEY (TagId) REFERENCES Tags(TagId) ON DELETE CASCADE
);

-- Create indexes for better query performance
CREATE INDEX IX_FAQs_CategoryId ON FAQs(CategoryId);
CREATE INDEX IX_FAQs_CreatedByUserId ON FAQs(CreatedByUserId);
CREATE INDEX IX_FAQs_UpdatedByUserId ON FAQs(UpdatedByUserId);
CREATE INDEX IX_FAQs_IsPublished_IsActive ON FAQs(IsPublished, IsActive);
CREATE INDEX IX_FAQTags_TagId ON FAQTags(TagId);
CREATE INDEX IX_FAQs_Question ON FAQs(Question);

-- Full-text index for search functionality (optional but recommended)
CREATE FULLTEXT CATALOG FaqFullTextCatalog AS DEFAULT;
CREATE FULLTEXT INDEX ON FAQs(Question, Answer)
    KEY INDEX PK__FAQs__0B68B1E3A1234567 WITH STOPLIST = SYSTEM;

GO

PRINT 'Schema created successfully';
