-- Stored Procedures for FAQ Assistant System

-- =============================================
-- Procedure: Get FAQ by ID with all related data
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetFAQById
    @FaqId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Get FAQ with Category and User details
    SELECT
        f.FaqId,
        f.Question,
        f.Answer,
        f.CategoryId,
        c.Name AS CategoryName,
        f.CreatedByUserId,
        cu.Username AS CreatedByUsername,
        cu.FullName AS CreatedByFullName,
        f.UpdatedByUserId,
        uu.Username AS UpdatedByUsername,
        uu.FullName AS UpdatedByFullName,
        f.CreatedAt,
        f.UpdatedAt,
        f.ViewCount,
        f.HelpfulCount,
        f.NotHelpfulCount,
        f.IsPublished,
        f.IsActive
    FROM FAQs f
    INNER JOIN Categories c ON f.CategoryId = c.CategoryId
    INNER JOIN Users cu ON f.CreatedByUserId = cu.UserId
    LEFT JOIN Users uu ON f.UpdatedByUserId = uu.UserId
    WHERE f.FaqId = @FaqId;

    -- Get Tags for this FAQ
    SELECT
        t.TagId,
        t.Name
    FROM Tags t
    INNER JOIN FAQTags ft ON t.TagId = ft.TagId
    WHERE ft.FaqId = @FaqId;
END
GO

-- =============================================
-- Procedure: Search FAQs
-- =============================================
CREATE OR ALTER PROCEDURE sp_SearchFAQs
    @SearchTerm NVARCHAR(500) = NULL,
    @CategoryId INT = NULL,
    @TagId INT = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    -- Get total count
    DECLARE @TotalCount INT;

    SELECT @TotalCount = COUNT(DISTINCT f.FaqId)
    FROM FAQs f
    LEFT JOIN FAQTags ft ON f.FaqId = ft.FaqId
    WHERE f.IsActive = 1
        AND f.IsPublished = 1
        AND (@SearchTerm IS NULL OR f.Question LIKE '%' + @SearchTerm + '%' OR f.Answer LIKE '%' + @SearchTerm + '%')
        AND (@CategoryId IS NULL OR f.CategoryId = @CategoryId)
        AND (@TagId IS NULL OR ft.TagId = @TagId);

    -- Get paginated results
    SELECT DISTINCT
        f.FaqId,
        f.Question,
        f.Answer,
        f.CategoryId,
        c.Name AS CategoryName,
        f.CreatedByUserId,
        cu.Username AS CreatedByUsername,
        f.CreatedAt,
        f.UpdatedAt,
        f.ViewCount,
        f.HelpfulCount,
        f.NotHelpfulCount,
        @TotalCount AS TotalCount,
        CEILING(CAST(@TotalCount AS FLOAT) / @PageSize) AS TotalPages
    FROM FAQs f
    INNER JOIN Categories c ON f.CategoryId = c.CategoryId
    INNER JOIN Users cu ON f.CreatedByUserId = cu.UserId
    LEFT JOIN FAQTags ft ON f.FaqId = ft.FaqId
    WHERE f.IsActive = 1
        AND f.IsPublished = 1
        AND (@SearchTerm IS NULL OR f.Question LIKE '%' + @SearchTerm + '%' OR f.Answer LIKE '%' + @SearchTerm + '%')
        AND (@CategoryId IS NULL OR f.CategoryId = @CategoryId)
        AND (@TagId IS NULL OR ft.TagId = @TagId)
    ORDER BY f.UpdatedAt DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;

    -- Get tags for returned FAQs
    SELECT
        ft.FaqId,
        t.TagId,
        t.Name
    FROM Tags t
    INNER JOIN FAQTags ft ON t.TagId = ft.TagId
    WHERE ft.FaqId IN (
        SELECT DISTINCT f.FaqId
        FROM FAQs f
        LEFT JOIN FAQTags ft2 ON f.FaqId = ft2.FaqId
        WHERE f.IsActive = 1
            AND f.IsPublished = 1
            AND (@SearchTerm IS NULL OR f.Question LIKE '%' + @SearchTerm + '%' OR f.Answer LIKE '%' + @SearchTerm + '%')
            AND (@CategoryId IS NULL OR f.CategoryId = @CategoryId)
            AND (@TagId IS NULL OR ft2.TagId = @TagId)
        ORDER BY f.UpdatedAt DESC
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY
    );
END
GO

-- =============================================
-- Procedure: Create FAQ
-- =============================================
CREATE OR ALTER PROCEDURE sp_CreateFAQ
    @Question NVARCHAR(500),
    @Answer NVARCHAR(MAX),
    @CategoryId INT,
    @CreatedByUserId INT,
    @TagIds NVARCHAR(500) = NULL, -- Comma-separated tag IDs
    @NewFaqId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Insert FAQ
        INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId)
        VALUES (@Question, @Answer, @CategoryId, @CreatedByUserId);

        SET @NewFaqId = SCOPE_IDENTITY();

        -- Insert tags if provided
        IF @TagIds IS NOT NULL
        BEGIN
            INSERT INTO FAQTags (FaqId, TagId)
            SELECT @NewFaqId, value
            FROM STRING_SPLIT(@TagIds, ',')
            WHERE TRIM(value) != '';
        END

        COMMIT TRANSACTION;

        -- Return the created FAQ
        EXEC sp_GetFAQById @NewFaqId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- Procedure: Update FAQ
-- =============================================
CREATE OR ALTER PROCEDURE sp_UpdateFAQ
    @FaqId INT,
    @Question NVARCHAR(500),
    @Answer NVARCHAR(MAX),
    @CategoryId INT,
    @UpdatedByUserId INT,
    @TagIds NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- Update FAQ
        UPDATE FAQs
        SET
            Question = @Question,
            Answer = @Answer,
            CategoryId = @CategoryId,
            UpdatedByUserId = @UpdatedByUserId,
            UpdatedAt = GETUTCDATE()
        WHERE FaqId = @FaqId;

        -- Update tags
        DELETE FROM FAQTags WHERE FaqId = @FaqId;

        IF @TagIds IS NOT NULL
        BEGIN
            INSERT INTO FAQTags (FaqId, TagId)
            SELECT @FaqId, value
            FROM STRING_SPLIT(@TagIds, ',')
            WHERE TRIM(value) != '';
        END

        COMMIT TRANSACTION;

        -- Return the updated FAQ
        EXEC sp_GetFAQById @FaqId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- Procedure: Delete FAQ (Soft Delete)
-- =============================================
CREATE OR ALTER PROCEDURE sp_DeleteFAQ
    @FaqId INT,
    @UpdatedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE FAQs
    SET
        IsActive = 0,
        UpdatedByUserId = @UpdatedByUserId,
        UpdatedAt = GETUTCDATE()
    WHERE FaqId = @FaqId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

-- =============================================
-- Procedure: Increment FAQ View Count
-- =============================================
CREATE OR ALTER PROCEDURE sp_IncrementFAQViewCount
    @FaqId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE FAQs
    SET ViewCount = ViewCount + 1
    WHERE FaqId = @FaqId;
END
GO

-- =============================================
-- Procedure: Record FAQ Feedback
-- =============================================
CREATE OR ALTER PROCEDURE sp_RecordFAQFeedback
    @FaqId INT,
    @IsHelpful BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF @IsHelpful = 1
        UPDATE FAQs SET HelpfulCount = HelpfulCount + 1 WHERE FaqId = @FaqId;
    ELSE
        UPDATE FAQs SET NotHelpfulCount = NotHelpfulCount + 1 WHERE FaqId = @FaqId;

    SELECT ViewCount, HelpfulCount, NotHelpfulCount
    FROM FAQs
    WHERE FaqId = @FaqId;
END
GO

-- =============================================
-- Procedure: Get All Categories
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllCategories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CategoryId,
        Name,
        Description,
        CreatedAt,
        UpdatedAt,
        (SELECT COUNT(*) FROM FAQs WHERE CategoryId = c.CategoryId AND IsActive = 1) AS FaqCount
    FROM Categories c
    WHERE IsActive = 1
    ORDER BY Name;
END
GO

-- =============================================
-- Procedure: Get All Tags
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetAllTags
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TagId,
        Name,
        CreatedAt,
        (SELECT COUNT(*) FROM FAQTags WHERE TagId = t.TagId) AS UsageCount
    FROM Tags t
    WHERE IsActive = 1
    ORDER BY Name;
END
GO

-- =============================================
-- Procedure: Get FAQ Statistics
-- =============================================
CREATE OR ALTER PROCEDURE sp_GetFAQStatistics
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM FAQs WHERE IsActive = 1) AS TotalFAQs,
        (SELECT COUNT(*) FROM Categories WHERE IsActive = 1) AS TotalCategories,
        (SELECT COUNT(*) FROM Tags WHERE IsActive = 1) AS TotalTags,
        (SELECT COUNT(*) FROM Users WHERE IsActive = 1) AS TotalUsers,
        (SELECT SUM(ViewCount) FROM FAQs WHERE IsActive = 1) AS TotalViews,
        (SELECT SUM(HelpfulCount) FROM FAQs WHERE IsActive = 1) AS TotalHelpfulVotes,
        (SELECT SUM(NotHelpfulCount) FROM FAQs WHERE IsActive = 1) AS TotalNotHelpfulVotes;
END
GO

PRINT 'Stored procedures created successfully';
