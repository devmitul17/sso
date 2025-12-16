DECLARE @RecordStatus INT = 1; -- Assuming 1 is the RecordStatus for active records
DECLARE @CreatedDate DATETIME = GETDATE();

INSERT INTO [dbo].[UserApps] ([Name], [Description], [RecordStatus], [CreatedDate])
VALUES
('LSS', 'This is LSS application', @RecordStatus, @CreatedDate),
('USPFO', 'This is USPFO application', @RecordStatus, @CreatedDate);