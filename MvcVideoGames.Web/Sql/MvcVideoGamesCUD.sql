
    USE [VideoGamesDb]
    GO

    SET ANSI_NULLS ON
    GO
    SET QUOTED_IDENTIFIER ON
    GO


    
    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertGameById]
    @GameId [int] OUTPUT,
@Genre_id [int],
@Game_name [varchar](200),
@GameActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Game] ([Genre_id],[Game_name],[GameActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Genre_id,@Game_name,@GameActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GameId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateGameById]
    @GameId [int],
@Genre_id [int],
@Game_name [varchar](200),
@GameActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Game] SET
    [Genre_id] = @Genre_id,
[Game_name] = @Game_name,
[GameActiveYesNo] = @GameActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GameId] = @GameId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteGameById]
    @GameId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Game]
    WHERE [GameId] = @GameId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertGamePlatformById]
    @GamePlatformId [int] OUTPUT,
@Game_publisher_id [int],
@Platform_id [int],
@Release_year [int],
@GamePlatformActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[GamePlatform] ([Game_publisher_id],[Platform_id],[Release_year],[GamePlatformActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Game_publisher_id,@Platform_id,@Release_year,@GamePlatformActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GamePlatformId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateGamePlatformById]
    @GamePlatformId [int],
@Game_publisher_id [int],
@Platform_id [int],
@Release_year [int],
@GamePlatformActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[GamePlatform] SET
    [Game_publisher_id] = @Game_publisher_id,
[Platform_id] = @Platform_id,
[Release_year] = @Release_year,
[GamePlatformActiveYesNo] = @GamePlatformActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GamePlatformId] = @GamePlatformId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteGamePlatformById]
    @GamePlatformId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[GamePlatform]
    WHERE [GamePlatformId] = @GamePlatformId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertGamePublisherById]
    @GamePublisherId [int] OUTPUT,
@GamePublisherUserInfoStatusID [int],
@GamePublisherUserInfoCompanyID [int],
@GameId [int],
@PublisherId [int],
@GamePublisherActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[GamePublisher] ([GamePublisherUserInfoStatusID],[GamePublisherUserInfoCompanyID],[GameId],[PublisherId],[GamePublisherActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@GamePublisherUserInfoStatusID,@GamePublisherUserInfoCompanyID,@GameId,@PublisherId,@GamePublisherActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GamePublisherId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateGamePublisherById]
    @GamePublisherId [int],
@GamePublisherUserInfoStatusID [int],
@GamePublisherUserInfoCompanyID [int],
@GameId [int],
@PublisherId [int],
@GamePublisherActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[GamePublisher] SET
    [GamePublisherUserInfoStatusID] = @GamePublisherUserInfoStatusID,
[GamePublisherUserInfoCompanyID] = @GamePublisherUserInfoCompanyID,
[GameId] = @GameId,
[PublisherId] = @PublisherId,
[GamePublisherActiveYesNo] = @GamePublisherActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GamePublisherId] = @GamePublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteGamePublisherById]
    @GamePublisherId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[GamePublisher]
    WHERE [GamePublisherId] = @GamePublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertGamePublisherApproveById]
    @GamePublisherApproveID [int] OUTPUT,
@GamePublisherId [int],
@UserInfoID [int],
@UserInfoJobTitle [nvarchar](50),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[GamePublisherApprove] ([GamePublisherId],[UserInfoID],[UserInfoJobTitle], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@GamePublisherId,@UserInfoID,@UserInfoJobTitle, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GamePublisherApproveID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateGamePublisherApproveById]
    @GamePublisherApproveID [int],
@GamePublisherId [int],
@UserInfoID [int],
@UserInfoJobTitle [nvarchar](50),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[GamePublisherApprove] SET
    [GamePublisherId] = @GamePublisherId,
[UserInfoID] = @UserInfoID,
[UserInfoJobTitle] = @UserInfoJobTitle,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GamePublisherApproveID] = @GamePublisherApproveID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteGamePublisherApproveById]
    @GamePublisherApproveID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherApproveID] = @GamePublisherApproveID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertGamePublisherLogById]
    @GamePublisherLogID [int] OUTPUT,
@GamePublisherId [int],
@LogMessage [varchar](2000),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[GamePublisherLog] ([GamePublisherId],[LogMessage], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@GamePublisherId,@LogMessage, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GamePublisherLogID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateGamePublisherLogById]
    @GamePublisherLogID [int],
@GamePublisherId [int],
@LogMessage [varchar](2000),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[GamePublisherLog] SET
    [GamePublisherId] = @GamePublisherId,
[LogMessage] = @LogMessage,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GamePublisherLogID] = @GamePublisherLogID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteGamePublisherLogById]
    @GamePublisherLogID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[GamePublisherLog]
    WHERE [GamePublisherLogID] = @GamePublisherLogID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertGenreById]
    @GenreId [int] OUTPUT,
@Genre_name [varchar](50),
@GenreActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Genre] ([Genre_name],[GenreActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Genre_name,@GenreActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GenreId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateGenreById]
    @GenreId [int],
@Genre_name [varchar](50),
@GenreActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Genre] SET
    [Genre_name] = @Genre_name,
[GenreActiveYesNo] = @GenreActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GenreId] = @GenreId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteGenreById]
    @GenreId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Genre]
    WHERE [GenreId] = @GenreId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertLoadUserInfoById]
    @UserInfoID [int] OUTPUT,
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],
@UserInfoAccessLevelID [int],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[LoadUserInfo] ([UserInfoUserIdentityName],[UserInfoUserName],[UserInfoFullName],[UserInfoEmailAddress],[UserInfoJobTitle],[UserInfoActiveYesNo],[UserInfoAccessLevelID], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoUserIdentityName,@UserInfoUserName,@UserInfoFullName,@UserInfoEmailAddress,@UserInfoJobTitle,@UserInfoActiveYesNo,@UserInfoAccessLevelID, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateLoadUserInfoById]
    @UserInfoID [int],
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],
@UserInfoAccessLevelID [int],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[LoadUserInfo] SET
    [UserInfoUserIdentityName] = @UserInfoUserIdentityName,
[UserInfoUserName] = @UserInfoUserName,
[UserInfoFullName] = @UserInfoFullName,
[UserInfoEmailAddress] = @UserInfoEmailAddress,
[UserInfoJobTitle] = @UserInfoJobTitle,
[UserInfoActiveYesNo] = @UserInfoActiveYesNo,
[UserInfoAccessLevelID] = @UserInfoAccessLevelID,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteLoadUserInfoById]
    @UserInfoID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[LoadUserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertPlatformById]
    @PlatformId [int] OUTPUT,
@Platform_name [varchar](50),
@PlatformActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Platform] ([Platform_name],[PlatformActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Platform_name,@PlatformActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @PlatformId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdatePlatformById]
    @PlatformId [int],
@Platform_name [varchar](50),
@PlatformActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Platform] SET
    [Platform_name] = @Platform_name,
[PlatformActiveYesNo] = @PlatformActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [PlatformId] = @PlatformId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeletePlatformById]
    @PlatformId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Platform]
    WHERE [PlatformId] = @PlatformId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertPublisherById]
    @PublisherId [int] OUTPUT,
@Publisher_name [varchar](100),
@PublisherActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Publisher] ([Publisher_name],[PublisherActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Publisher_name,@PublisherActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @PublisherId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdatePublisherById]
    @PublisherId [int],
@Publisher_name [varchar](100),
@PublisherActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Publisher] SET
    [Publisher_name] = @Publisher_name,
[PublisherActiveYesNo] = @PublisherActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [PublisherId] = @PublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeletePublisherById]
    @PublisherId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Publisher]
    WHERE [PublisherId] = @PublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertRegionById]
    @RegionId [int] OUTPUT,
@Region_name [varchar](50),
@RegionActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Region] ([Region_name],[RegionActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Region_name,@RegionActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @RegionId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateRegionById]
    @RegionId [int],
@Region_name [varchar](50),
@RegionActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Region] SET
    [Region_name] = @Region_name,
[RegionActiveYesNo] = @RegionActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [RegionId] = @RegionId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteRegionById]
    @RegionId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Region]
    WHERE [RegionId] = @RegionId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertRegionSalesById]
    @RegionSalesId [int] OUTPUT,
@Region_id [int],
@Game_platform_id [int],
@Num_sales [decimal](5,2),
@RegionSalesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[RegionSales] ([Region_id],[Game_platform_id],[Num_sales],[RegionSalesActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Region_id,@Game_platform_id,@Num_sales,@RegionSalesActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @RegionSalesId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateRegionSalesById]
    @RegionSalesId [int],
@Region_id [int],
@Game_platform_id [int],
@Num_sales [decimal](5,2),
@RegionSalesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[RegionSales] SET
    [Region_id] = @Region_id,
[Game_platform_id] = @Game_platform_id,
[Num_sales] = @Num_sales,
[RegionSalesActiveYesNo] = @RegionSalesActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [RegionSalesId] = @RegionSalesId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteRegionSalesById]
    @RegionSalesId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[RegionSales]
    WHERE [RegionSalesId] = @RegionSalesId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoById]
    @UserInfoID [int] OUTPUT,
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfo] ([UserInfoUserIdentityName],[UserInfoUserName],[UserInfoFullName],[UserInfoEmailAddress],[UserInfoJobTitle],[UserInfoActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoUserIdentityName,@UserInfoUserName,@UserInfoFullName,@UserInfoEmailAddress,@UserInfoJobTitle,@UserInfoActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoById]
    @UserInfoID [int],
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfo] SET
    [UserInfoUserIdentityName] = @UserInfoUserIdentityName,
[UserInfoUserName] = @UserInfoUserName,
[UserInfoFullName] = @UserInfoFullName,
[UserInfoEmailAddress] = @UserInfoEmailAddress,
[UserInfoJobTitle] = @UserInfoJobTitle,
[UserInfoActiveYesNo] = @UserInfoActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoById]
    @UserInfoID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int] OUTPUT,
@UserInfoAccessLevelName [nvarchar](50),
@UserInfoAccessLevelNum [int],
@UserInfoAccessLevelActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoAccessLevel] ([UserInfoAccessLevelName],[UserInfoAccessLevelNum],[UserInfoAccessLevelActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoAccessLevelName,@UserInfoAccessLevelNum,@UserInfoAccessLevelActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoAccessLevelID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int],
@UserInfoAccessLevelName [nvarchar](50),
@UserInfoAccessLevelNum [int],
@UserInfoAccessLevelActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoAccessLevel] SET
    [UserInfoAccessLevelName] = @UserInfoAccessLevelName,
[UserInfoAccessLevelNum] = @UserInfoAccessLevelNum,
[UserInfoAccessLevelActiveYesNo] = @UserInfoAccessLevelActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoAccessLevel]
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoCompanyById]
    @UserInfoCompanyID [int] OUTPUT,
@UserInfoCompanyEIN [nvarchar](50),
@UserInfoCompanyName [nvarchar](200),
@UserInfoCompanyAddress1 [nvarchar](60),
@UserInfoCompanyAddress2 [nvarchar](60),
@UserInfoCompanyCityStateZip [nvarchar](60),
@UserInfoCompanyTelephone [nvarchar](50),
@UserInfoCompanyEmailAddress [nvarchar](50),
@UserCompanyWebsiteAddress [nvarchar](50),
@UserInfoCountriesID [int],
@UserInfoCompanyActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoCompany] ([UserInfoCompanyEIN],[UserInfoCompanyName],[UserInfoCompanyAddress1],[UserInfoCompanyAddress2],[UserInfoCompanyCityStateZip],[UserInfoCompanyTelephone],[UserInfoCompanyEmailAddress],[UserCompanyWebsiteAddress],[UserInfoCountriesID],[UserInfoCompanyActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoCompanyEIN,@UserInfoCompanyName,@UserInfoCompanyAddress1,@UserInfoCompanyAddress2,@UserInfoCompanyCityStateZip,@UserInfoCompanyTelephone,@UserInfoCompanyEmailAddress,@UserCompanyWebsiteAddress,@UserInfoCountriesID,@UserInfoCompanyActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoCompanyID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoCompanyById]
    @UserInfoCompanyID [int],
@UserInfoCompanyEIN [nvarchar](50),
@UserInfoCompanyName [nvarchar](200),
@UserInfoCompanyAddress1 [nvarchar](60),
@UserInfoCompanyAddress2 [nvarchar](60),
@UserInfoCompanyCityStateZip [nvarchar](60),
@UserInfoCompanyTelephone [nvarchar](50),
@UserInfoCompanyEmailAddress [nvarchar](50),
@UserCompanyWebsiteAddress [nvarchar](50),
@UserInfoCountriesID [int],
@UserInfoCompanyActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoCompany] SET
    [UserInfoCompanyEIN] = @UserInfoCompanyEIN,
[UserInfoCompanyName] = @UserInfoCompanyName,
[UserInfoCompanyAddress1] = @UserInfoCompanyAddress1,
[UserInfoCompanyAddress2] = @UserInfoCompanyAddress2,
[UserInfoCompanyCityStateZip] = @UserInfoCompanyCityStateZip,
[UserInfoCompanyTelephone] = @UserInfoCompanyTelephone,
[UserInfoCompanyEmailAddress] = @UserInfoCompanyEmailAddress,
[UserCompanyWebsiteAddress] = @UserCompanyWebsiteAddress,
[UserInfoCountriesID] = @UserInfoCountriesID,
[UserInfoCompanyActiveYesNo] = @UserInfoCompanyActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoCompanyById]
    @UserInfoCompanyID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoCompany]
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoCountriesById]
    @UserInfoCountriesID [int] OUTPUT,
@UserInfoCountriesName [nvarchar](50),
@UserInfoCountriesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoCountries] ([UserInfoCountriesName],[UserInfoCountriesActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoCountriesName,@UserInfoCountriesActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoCountriesID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoCountriesById]
    @UserInfoCountriesID [int],
@UserInfoCountriesName [nvarchar](50),
@UserInfoCountriesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoCountries] SET
    [UserInfoCountriesName] = @UserInfoCountriesName,
[UserInfoCountriesActiveYesNo] = @UserInfoCountriesActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoCountriesById]
    @UserInfoCountriesID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoCountries]
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoStatusById]
    @UserInfoStatusID [int] OUTPUT,
@UserInfoStatusName [nvarchar](50),
@UserInfoStatusActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoStatus] ([UserInfoStatusName],[UserInfoStatusActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoStatusName,@UserInfoStatusActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoStatusID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoStatusById]
    @UserInfoStatusID [int],
@UserInfoStatusName [nvarchar](50),
@UserInfoStatusActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoStatus] SET
    [UserInfoStatusName] = @UserInfoStatusName,
[UserInfoStatusActiveYesNo] = @UserInfoStatusActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoStatusById]
    @UserInfoStatusID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int] OUTPUT,
@UserInfoID [int],
@UserInfoAccessLevelID [int],
@UserInfoUserInfoAccessLevelXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoUserInfoAccessLevelXref] ([UserInfoID],[UserInfoAccessLevelID],[UserInfoUserInfoAccessLevelXrefActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoID,@UserInfoAccessLevelID,@UserInfoUserInfoAccessLevelXrefActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoUserInfoAccessLevelXrefID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int],
@UserInfoID [int],
@UserInfoAccessLevelID [int],
@UserInfoUserInfoAccessLevelXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoUserInfoAccessLevelXref] SET
    [UserInfoID] = @UserInfoID,
[UserInfoAccessLevelID] = @UserInfoAccessLevelID,
[UserInfoUserInfoAccessLevelXrefActiveYesNo] = @UserInfoUserInfoAccessLevelXrefActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int] OUTPUT,
@UserInfoID [int],
@UserInfoCompanyID [int],
@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo [bit],
@UserInfoUserInfoCompanyXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoUserInfoCompanyXref] ([UserInfoID],[UserInfoCompanyID],[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],[UserInfoUserInfoCompanyXrefActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoID,@UserInfoCompanyID,@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,@UserInfoUserInfoCompanyXrefActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoUserInfoCompanyXrefID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int],
@UserInfoID [int],
@UserInfoCompanyID [int],
@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo [bit],
@UserInfoUserInfoCompanyXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoUserInfoCompanyXref] SET
    [UserInfoID] = @UserInfoID,
[UserInfoCompanyID] = @UserInfoCompanyID,
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo] = @UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
[UserInfoUserInfoCompanyXrefActiveYesNo] = @UserInfoUserInfoCompanyXrefActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoUserInfoCompanyXref]
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_InsertViewGamePublisherById]
    @GamePublisherId [int] OUTPUT,
@GamePublisherUserInfoStatusID [int],
@GamePublisherUserInfoCompanyID [int],
@GameId [int],
@PublisherId [int],
@GamePublisherActiveYesNo [bit],
@Game_name [varchar](200),
@Publisher_name [varchar](100),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;


    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[GamePublisher] ([GamePublisherUserInfoStatusID],[GamePublisherUserInfoCompanyID],[GameId],[PublisherId],[GamePublisherActiveYesNo],[Game_name],[Publisher_name], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@GamePublisherUserInfoStatusID,@GamePublisherUserInfoCompanyID,@GameId,@PublisherId,@GamePublisherActiveYesNo,@Game_name,@Publisher_name, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GamePublisherId = SCOPE_IDENTITY();

    INSERT INTO [dbo].[GamePublisherLog]
    ([GamePublisherId]
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,'Created'
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_UpdateViewGamePublisherById]
    @GamePublisherId [int],
@GamePublisherUserInfoStatusID [int],
@GamePublisherUserInfoCompanyID [int],
@GameId [int],
@PublisherId [int],
@GamePublisherActiveYesNo [bit],
@Game_name [varchar](200),
@Publisher_name [varchar](100),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @GamePublisherUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    SET @GamePublisherUserInfoStatusID = IIF(@GamePublisherUserInfoStatusID = 50, 10, @GamePublisherUserInfoStatusID);

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[GamePublisher] SET
    [GamePublisherUserInfoStatusID] = @GamePublisherUserInfoStatusID,
[GamePublisherUserInfoCompanyID] = @GamePublisherUserInfoCompanyID,
[GameId] = @GameId,
[PublisherId] = @PublisherId,
[GamePublisherActiveYesNo] = @GamePublisherActiveYesNo,
[Game_name] = @Game_name,
[Publisher_name] = @Publisher_name,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GamePublisherId] = @GamePublisherId;

    INSERT INTO [dbo].[GamePublisherLog]
    ([GamePublisherId]
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_ApproveCompeteRejectRevokeViewGamePublisherById]
    @GamePublisherId [int],
    @UserInfoID [int],
    @UserInfoJobTitle [nvarchar](50),
    @GamePublisherUserInfoStatusID [int],
    @Message [varchar](2000),
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    IF @GamePublisherUserInfoStatusID = 30 Or  @GamePublisherUserInfoStatusID = 40 Or @GamePublisherUserInfoStatusID = 60 Or @GamePublisherUserInfoStatusID = 70
    BEGIN


    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @GamePublisherUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    IF @Message != ''
    BEGIN
    SET @NoteMessage = @NoteMessage + ' - ' + @Message;
    END

    IF @GamePublisherUserInfoStatusID = 30 Or @GamePublisherUserInfoStatusID = 40 Or @GamePublisherUserInfoStatusID = 70
    BEGIN

    UPDATE [dbo].[GamePublisher] SET
    [GamePublisherUserInfoStatusID] = @GamePublisherUserInfoStatusID,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE [GamePublisherId] = @GamePublisherId;

    IF NOT EXISTS(SELECT [CreateFullName] FROM [dbo].[GamePublisherApprove] WHERE [GamePublisherId] = @GamePublisherId AND [UserInfoID] = @UserInfoID)
    BEGIN

    INSERT INTO [dbo].[GamePublisherApprove]
    ([GamePublisherId]
    ,[UserInfoID]
    ,[UserInfoJobTitle]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,@UserInfoID
    ,@UserInfoJobTitle
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName)


    END

    END
    ELSE IF @GamePublisherUserInfoStatusID = 60
    BEGIN

    UPDATE [dbo].[GamePublisher] SET
    [GamePublisherUserInfoStatusID] = 10,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE [GamePublisherId] = @GamePublisherId;

    DELETE FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherId] = @GamePublisherId;

    END

    INSERT INTO [dbo].[GamePublisherLog]
    ([GamePublisherId]
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    END


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_DeleteViewGamePublisherById]
    @GamePublisherId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherId] = @GamePublisherId;

    DELETE FROM [dbo].[GamePublisherLog]
    WHERE [GamePublisherId] = @GamePublisherId;

    DELETE FROM [dbo].[GamePublisher]
    WHERE [GamePublisherId] = @GamePublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertViewGamePublisherById]
    @GamePublisherId [int] OUTPUT,
@GamePublisherUserInfoStatusID [int],
@GamePublisherUserInfoCompanyID [int],
@GameId [int],
@PublisherId [int],
@GamePublisherActiveYesNo [bit],
@Game_name [varchar](200),
@Publisher_name [varchar](100),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;


    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[GamePublisher] ([GamePublisherUserInfoStatusID],[GamePublisherUserInfoCompanyID],[GameId],[PublisherId],[GamePublisherActiveYesNo],[Game_name],[Publisher_name], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@GamePublisherUserInfoStatusID,@GamePublisherUserInfoCompanyID,@GameId,@PublisherId,@GamePublisherActiveYesNo,@Game_name,@Publisher_name, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GamePublisherId = SCOPE_IDENTITY();

    INSERT INTO [dbo].[GamePublisherLog]
    ([GamePublisherId]
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,'Created'
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateViewGamePublisherById]
    @GamePublisherId [int],
@GamePublisherUserInfoStatusID [int],
@GamePublisherUserInfoCompanyID [int],
@GameId [int],
@PublisherId [int],
@GamePublisherActiveYesNo [bit],
@Game_name [varchar](200),
@Publisher_name [varchar](100),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @GamePublisherUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    SET @GamePublisherUserInfoStatusID = IIF(@GamePublisherUserInfoStatusID = 50, 10, @GamePublisherUserInfoStatusID);

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[GamePublisher] SET
    [GamePublisherUserInfoStatusID] = @GamePublisherUserInfoStatusID,
[GamePublisherUserInfoCompanyID] = @GamePublisherUserInfoCompanyID,
[GameId] = @GameId,
[PublisherId] = @PublisherId,
[GamePublisherActiveYesNo] = @GamePublisherActiveYesNo,
[Game_name] = @Game_name,
[Publisher_name] = @Publisher_name,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GamePublisherId] = @GamePublisherId;

    INSERT INTO [dbo].[GamePublisherLog]
    ([GamePublisherId]
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminApproveCompeteRejectRevokeViewGamePublisherById]
    @GamePublisherId [int],
    @UserInfoID [int],
    @UserInfoJobTitle [nvarchar](50),
    @GamePublisherUserInfoStatusID [int],
    @Message [varchar](2000),
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    IF @GamePublisherUserInfoStatusID = 30 Or  @GamePublisherUserInfoStatusID = 40 Or @GamePublisherUserInfoStatusID = 60 Or @GamePublisherUserInfoStatusID = 70
    BEGIN


    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @GamePublisherUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    IF @Message != ''
    BEGIN
    SET @NoteMessage = @NoteMessage + ' - ' + @Message;
    END

    IF @GamePublisherUserInfoStatusID = 30 Or @GamePublisherUserInfoStatusID = 40 Or @GamePublisherUserInfoStatusID = 70
    BEGIN

    UPDATE [dbo].[GamePublisher] SET
    [GamePublisherUserInfoStatusID] = @GamePublisherUserInfoStatusID,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE [GamePublisherId] = @GamePublisherId;

    IF NOT EXISTS(SELECT [CreateFullName] FROM [dbo].[GamePublisherApprove] WHERE [GamePublisherId] = @GamePublisherId AND [UserInfoID] = @UserInfoID)
    BEGIN

    INSERT INTO [dbo].[GamePublisherApprove]
    ([GamePublisherId]
    ,[UserInfoID]
    ,[UserInfoJobTitle]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,@UserInfoID
    ,@UserInfoJobTitle
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName)


    END

    END
    ELSE IF @GamePublisherUserInfoStatusID = 60
    BEGIN

    UPDATE [dbo].[GamePublisher] SET
    [GamePublisherUserInfoStatusID] = 10,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE [GamePublisherId] = @GamePublisherId;

    DELETE FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherId] = @GamePublisherId;

    END

    INSERT INTO [dbo].[GamePublisherLog]
    ([GamePublisherId]
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (@GamePublisherId
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    END


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteViewGamePublisherById]
    @GamePublisherId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherId] = @GamePublisherId;

    DELETE FROM [dbo].[GamePublisherLog]
    WHERE [GamePublisherId] = @GamePublisherId;

    DELETE FROM [dbo].[GamePublisher]
    WHERE [GamePublisherId] = @GamePublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetLoadUserInfoUserInfoCompanyXrefsById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    UUC.[UserInfoID],
    UUC.[UserInfoCompanyID],
    UC.[UserInfoCompanyName]
    FROM [dbo].[UserInfoUserInfoCompanyXref] UUC
    JOIN [dbo].[UserInfoCompany] UC ON UUC.UserInfoCompanyID = UC.UserInfoCompanyID
    WHERE  UUC.[UserInfoID] = @UserInfoID AND
    UUC.[UserInfoUserInfoCompanyXrefActiveYesNo] = 1
    ORDER BY [UserInfoCompanyName] ASC;

    END

    Go


  