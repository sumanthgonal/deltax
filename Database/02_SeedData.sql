-- Seed Data for FAQ Assistant System
-- This script populates the database with sample data

-- Insert Sample Users
INSERT INTO Users (Username, Email, FullName, PasswordHash) VALUES
('john.doe', 'john.doe@deltax.com', 'John Doe', 'hashed_password_1'),
('jane.smith', 'jane.smith@deltax.com', 'Jane Smith', 'hashed_password_2'),
('admin', 'admin@deltax.com', 'System Administrator', 'hashed_password_3'),
('bob.wilson', 'bob.wilson@deltax.com', 'Bob Wilson', 'hashed_password_4');
GO

-- Insert Sample Categories
INSERT INTO Categories (Name, Description) VALUES
('Billing', 'Questions related to billing, invoices, and payments'),
('Account Setup', 'Questions about account creation and configuration'),
('Technical Support', 'Technical issues and troubleshooting'),
('Features', 'Questions about platform features and capabilities'),
('API Documentation', 'API integration and documentation questions'),
('Security', 'Security, privacy, and compliance questions');
GO

-- Insert Sample Tags
INSERT INTO Tags (Name) VALUES
('Invoice'),
('Refund'),
('Payment'),
('Integration'),
('Authentication'),
('API'),
('Bug'),
('How-to'),
('Configuration'),
('Reporting'),
('Campaign'),
('Optimization'),
('Troubleshooting'),
('Best Practices');
GO

-- Insert Sample FAQs
DECLARE @BillingCategoryId INT = (SELECT CategoryId FROM Categories WHERE Name = 'Billing');
DECLARE @AccountCategoryId INT = (SELECT CategoryId FROM Categories WHERE Name = 'Account Setup');
DECLARE @TechnicalCategoryId INT = (SELECT CategoryId FROM Categories WHERE Name = 'Technical Support');
DECLARE @FeaturesCategoryId INT = (SELECT CategoryId FROM Categories WHERE Name = 'Features');
DECLARE @APICategoryId INT = (SELECT CategoryId FROM Categories WHERE Name = 'API Documentation');
DECLARE @SecurityCategoryId INT = (SELECT CategoryId FROM Categories WHERE Name = 'Security');

DECLARE @User1Id INT = (SELECT UserId FROM Users WHERE Username = 'john.doe');
DECLARE @User2Id INT = (SELECT UserId FROM Users WHERE Username = 'jane.smith');
DECLARE @AdminId INT = (SELECT UserId FROM Users WHERE Username = 'admin');

-- Billing FAQs
INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('How do I download my invoice?',
 'To download your invoice: 1. Log in to your account 2. Navigate to Billing > Invoices 3. Click on the invoice you want to download 4. Click the Download PDF button. Invoices are available for the past 12 months.',
 @BillingCategoryId, @User1Id, 145, 23);

INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('What payment methods do you accept?',
 'We accept the following payment methods: Credit Cards (Visa, MasterCard, American Express), Debit Cards, Bank Transfers (for enterprise accounts), and PayPal. Payment is processed automatically at the beginning of each billing cycle.',
 @BillingCategoryId, @AdminId, 89, 15);

INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('How can I request a refund?',
 'To request a refund: 1. Contact our support team at support@deltax.com 2. Provide your account details and reason for refund 3. Refunds are processed within 5-7 business days. Please note that refunds are only available within 30 days of purchase and are subject to our refund policy.',
 @BillingCategoryId, @User2Id, 67, 12);

-- Account Setup FAQs
INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('How do I create a new account?',
 'Creating a new account is easy: 1. Go to deltax.com/signup 2. Fill in your email, company name, and password 3. Verify your email address 4. Complete your profile information 5. Start using the platform. You will be on a 14-day free trial automatically.',
 @AccountCategoryId, @AdminId, 234, 45);

INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('How do I reset my password?',
 'To reset your password: 1. Click "Forgot Password" on the login page 2. Enter your registered email address 3. Check your email for a reset link 4. Click the link and create a new password. The reset link expires in 24 hours.',
 @AccountCategoryId, @User1Id, 178, 34);

-- Technical Support FAQs
INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('My dashboard is not loading properly. What should I do?',
 'If your dashboard is not loading: 1. Clear your browser cache and cookies 2. Try using an incognito/private browsing window 3. Ensure you are using a supported browser (Chrome, Firefox, Safari, Edge) 4. Check your internet connection 5. If the issue persists, contact support with your browser version and screenshots.',
 @TechnicalCategoryId, @User2Id, 92, 18);

INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('Why am I getting a timeout error when uploading campaigns?',
 'Timeout errors during campaign uploads usually occur due to: 1. Large file sizes - try breaking into smaller batches 2. Network connectivity issues - check your connection 3. Server load - try uploading during off-peak hours. If you continue to experience issues, contact our technical support team.',
 @TechnicalCategoryId, @AdminId, 56, 9);

-- Features FAQs
INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('How do I set up conversion tracking?',
 'To set up conversion tracking: 1. Go to Settings > Tracking 2. Click "Create New Conversion" 3. Name your conversion and select the type 4. Copy the tracking pixel code 5. Place the code on your conversion page (thank you page, checkout confirmation, etc.) 6. Test the pixel using our validation tool.',
 @FeaturesCategoryId, @User1Id, 198, 42);

INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('Can I schedule reports to be sent automatically?',
 'Yes! To schedule automatic reports: 1. Navigate to Reports 2. Create or select an existing report 3. Click "Schedule Report" 4. Choose frequency (daily, weekly, monthly) 5. Add recipient email addresses 6. Set the time and timezone. Reports will be sent automatically as PDF attachments.',
 @FeaturesCategoryId, @User2Id, 112, 28);

-- API Documentation FAQs
INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('How do I get API access credentials?',
 'To obtain API credentials: 1. Log in to your account 2. Go to Settings > API Access 3. Click "Generate API Key" 4. Save your API Key and Secret securely 5. Use these credentials in your API requests. Note: API access is available for Professional and Enterprise plans only.',
 @APICategoryId, @AdminId, 156, 31);

INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('What is the API rate limit?',
 'Our API rate limits are: Professional Plan: 1000 requests/hour, Enterprise Plan: 5000 requests/hour, Custom Plans: negotiable limits. If you exceed the limit, you will receive a 429 status code. Contact sales for higher limits.',
 @APICategoryId, @User1Id, 203, 38);

-- Security FAQs
INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('Is my data encrypted?',
 'Yes, we take data security seriously: 1. All data is encrypted in transit using TLS 1.3 2. Data at rest is encrypted using AES-256 3. We are SOC 2 Type II certified 4. Regular security audits are performed 5. We comply with GDPR and CCPA regulations.',
 @SecurityCategoryId, @AdminId, 87, 19);

INSERT INTO FAQs (Question, Answer, CategoryId, CreatedByUserId, ViewCount, HelpfulCount) VALUES
('How do I enable two-factor authentication?',
 'To enable 2FA: 1. Go to Settings > Security 2. Click "Enable Two-Factor Authentication" 3. Scan the QR code with your authenticator app (Google Authenticator, Authy, etc.) 4. Enter the 6-digit code to verify 5. Save your backup codes in a secure location. We highly recommend enabling 2FA for enhanced security.',
 @SecurityCategoryId, @User2Id, 143, 29);

GO

-- Link FAQs with Tags
DECLARE @InvoiceTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Invoice');
DECLARE @RefundTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Refund');
DECLARE @PaymentTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Payment');
DECLARE @IntegrationTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Integration');
DECLARE @AuthTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Authentication');
DECLARE @APITagId INT = (SELECT TagId FROM Tags WHERE Name = 'API');
DECLARE @BugTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Bug');
DECLARE @HowToTagId INT = (SELECT TagId FROM Tags WHERE Name = 'How-to');
DECLARE @ConfigTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Configuration');
DECLARE @ReportingTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Reporting');
DECLARE @TroubleshootingTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Troubleshooting');
DECLARE @BestPracticesTagId INT = (SELECT TagId FROM Tags WHERE Name = 'Best Practices');

-- Tag FAQs
INSERT INTO FAQTags (FaqId, TagId) VALUES
-- Invoice FAQ
(1, @InvoiceTagId),
(1, @HowToTagId),
-- Payment methods FAQ
(2, @PaymentTagId),
(2, @HowToTagId),
-- Refund FAQ
(3, @RefundTagId),
(3, @PaymentTagId),
-- Create account FAQ
(4, @HowToTagId),
(4, @ConfigTagId),
-- Reset password FAQ
(5, @HowToTagId),
(5, @AuthTagId),
-- Dashboard loading FAQ
(6, @BugTagId),
(6, @TroubleshootingTagId),
-- Timeout error FAQ
(7, @BugTagId),
(7, @TroubleshootingTagId),
-- Conversion tracking FAQ
(8, @HowToTagId),
(8, @ConfigTagId),
(8, @BestPracticesTagId),
-- Schedule reports FAQ
(9, @ReportingTagId),
(9, @HowToTagId),
(9, @ConfigTagId),
-- API credentials FAQ
(10, @APITagId),
(10, @AuthTagId),
(10, @HowToTagId),
-- API rate limit FAQ
(11, @APITagId),
(11, @BestPracticesTagId),
-- Data encryption FAQ
(12, @BestPracticesTagId),
-- 2FA FAQ
(13, @AuthTagId),
(13, @HowToTagId),
(13, @BestPracticesTagId);

GO

PRINT 'Sample data inserted successfully';
PRINT 'Total Users: ' + CAST((SELECT COUNT(*) FROM Users) AS NVARCHAR);
PRINT 'Total Categories: ' + CAST((SELECT COUNT(*) FROM Categories) AS NVARCHAR);
PRINT 'Total Tags: ' + CAST((SELECT COUNT(*) FROM Tags) AS NVARCHAR);
PRINT 'Total FAQs: ' + CAST((SELECT COUNT(*) FROM FAQs) AS NVARCHAR);
PRINT 'Total FAQ-Tag Relationships: ' + CAST((SELECT COUNT(*) FROM FAQTags) AS NVARCHAR);
