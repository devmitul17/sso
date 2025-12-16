DECLARE @LSS INT = (SELECT TOP 1 Id FROM [dbo].[UserApps] WHERE Name LIKE '%LSS%');
DECLARE @USPFO INT = (SELECT TOP 1 Id FROM [dbo].[UserApps] WHERE Name LIKE '%USPFO%');
DECLARE @RecordStatus INT = 1; -- Assuming 1 is the RecordStatus for active records
DECLARE @CreatedDate DATETIME = GETDATE();

INSERT INTO [dbo].[UserAppGroups] ([UserAppId], [Name], [Description], [RecordStatus], [CreatedDate])
VALUES
(@LSS, 'Reviewer', 'Reviewer group', @RecordStatus, @CreatedDate),
(@LSS, 'Initiators', 'Initiators group', @RecordStatus, @CreatedDate),
(@LSS, 'Headquarters', 'Headquarters group', @RecordStatus, @CreatedDate),
(@LSS, 'LSS', 'LSS group', @RecordStatus, @CreatedDate),
(@LSS, 'Contractor', 'Contractor group', @RecordStatus, @CreatedDate),
(@LSS, 'Commodity', 'Commodity group', @RecordStatus, @CreatedDate),
(@USPFO, 'LA Military Department', 'LA Military Department group', @RecordStatus, @CreatedDate),
(@USPFO, 'Federal Program Manager', 'Federal Program Manager group', @RecordStatus, @CreatedDate),
(@USPFO, 'Education Program Director', 'Education Program Director group', @RecordStatus, @CreatedDate),
(@USPFO, 'Fiscal Accounting', 'Fiscal Accounting group', @RecordStatus, @CreatedDate),
(@USPFO, 'Commercial Accounts', 'Commercial Accounts group', @RecordStatus, @CreatedDate),
(@USPFO, 'Grants Officer Rep', 'Grants Officer Rep group', @RecordStatus, @CreatedDate),
(@USPFO, 'Reviewer', 'Reviewer group', @RecordStatus, @CreatedDate),
(@USPFO, 'Check Manager', 'Check Manager group', @RecordStatus, @CreatedDate),
(@USPFO, 'LMD Check Manager', 'LMD Check Manager group', @RecordStatus, @CreatedDate);