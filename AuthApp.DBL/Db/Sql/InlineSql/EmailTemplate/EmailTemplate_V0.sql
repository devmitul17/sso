DECLARE @RecordStatus INT = 1; -- Assuming 1 is active
DECLARE @CreatedDate DATETIME = GETDATE();

-- Insert Invitation Template (Type = 1)
IF NOT EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE [Type] = 1)
BEGIN
    INSERT INTO [dbo].[EmailTemplate]
           ([Type], [Body], [Subject], [RecordStatus], [CreatedDate], [ModifiedDate])
    VALUES
    (
        1,
        N'<p><strong style="color: rgb(60, 129, 243);">{{InviterName}}</strong> has invited you to join. Upon accepting this invitation, you will be prompted to create an account, granting you secure access to your dashboard where you can efficiently manage and complete your assigned operations.</p>',
        N'You''ve been invited to a secure workspace by {{InviterName}}',
        @RecordStatus,
        @CreatedDate,
        @CreatedDate
    );
END

-- Insert Reset Password Template (Type = 2)
IF NOT EXISTS (SELECT 1 FROM [dbo].[EmailTemplate] WHERE [Type] = 2)
BEGIN
    INSERT INTO [dbo].[EmailTemplate]
           ([Type], [Body], [Subject], [RecordStatus], [CreatedDate], [ModifiedDate])
    VALUES
    (
        2,
        N'<p>If you have forgotten your password or need to reset it, simply click the link below to initiate the password recovery process</p>',
        N'Confirm Your Password Reset Request',
        @RecordStatus,
        @CreatedDate,
        @CreatedDate
    );
END
