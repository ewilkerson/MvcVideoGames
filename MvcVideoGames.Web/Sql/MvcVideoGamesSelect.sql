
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
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGames]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GameId],
[Genre_id],
[Game_name],
[GameActiveYesNo]
    FROM [dbo].[Game]
    ORDER BY [GameId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGameById]
    @GameId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GameId],
[Genre_id],
[Game_name],
[GameActiveYesNo]
    FROM [dbo].[Game]
    WHERE [GameId] = @GameId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePlatforms]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePlatformId],
[Game_publisher_id],
[Platform_id],
[Release_year],
[GamePlatformActiveYesNo]
    FROM [dbo].[GamePlatform]
    ORDER BY [GamePlatformId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePlatformById]
    @GamePlatformId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePlatformId],
[Game_publisher_id],
[Platform_id],
[Release_year],
[GamePlatformActiveYesNo]
    FROM [dbo].[GamePlatform]
    WHERE [GamePlatformId] = @GamePlatformId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePublishers]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherId],
[GamePublisherUserInfoStatusID],
[GamePublisherUserInfoCompanyID],
[GameId],
[PublisherId],
[GamePublisherActiveYesNo]
    FROM [dbo].[GamePublisher]
    ORDER BY [GamePublisherId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePublisherById]
    @GamePublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherId],
[GamePublisherUserInfoStatusID],
[GamePublisherUserInfoCompanyID],
[GameId],
[PublisherId],
[GamePublisherActiveYesNo]
    FROM [dbo].[GamePublisher]
    WHERE [GamePublisherId] = @GamePublisherId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePublisherApproves]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherApproveID],
[GamePublisherId],
[UserInfoID],
[UserInfoJobTitle]
    FROM [dbo].[GamePublisherApprove]
    ORDER BY [GamePublisherApproveID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePublisherApproveById]
    @GamePublisherApproveID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherApproveID],
[GamePublisherId],
[UserInfoID],
[UserInfoJobTitle]
    FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherApproveID] = @GamePublisherApproveID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePublisherLogs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherLogID],
[GamePublisherId],
[LogMessage]
    FROM [dbo].[GamePublisherLog]
    ORDER BY [GamePublisherLogID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGamePublisherLogById]
    @GamePublisherLogID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherLogID],
[GamePublisherId],
[LogMessage]
    FROM [dbo].[GamePublisherLog]
    WHERE [GamePublisherLogID] = @GamePublisherLogID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGenres]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GenreId],
[Genre_name],
[GenreActiveYesNo]
    FROM [dbo].[Genre]
    ORDER BY [GenreId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGenreById]
    @GenreId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GenreId],
[Genre_name],
[GenreActiveYesNo]
    FROM [dbo].[Genre]
    WHERE [GenreId] = @GenreId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetLoadUserInfos]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo],
[UserInfoAccessLevelID]
    FROM [dbo].[LoadUserInfo]
    ORDER BY [UserInfoID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetLoadUserInfoById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo],
[UserInfoAccessLevelID]
    FROM [dbo].[LoadUserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetPlatforms]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [PlatformId],
[Platform_name],
[PlatformActiveYesNo]
    FROM [dbo].[Platform]
    ORDER BY [PlatformId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetPlatformById]
    @PlatformId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [PlatformId],
[Platform_name],
[PlatformActiveYesNo]
    FROM [dbo].[Platform]
    WHERE [PlatformId] = @PlatformId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetPublishers]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [PublisherId],
[Publisher_name],
[PublisherActiveYesNo]
    FROM [dbo].[Publisher]
    ORDER BY [PublisherId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetPublisherById]
    @PublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [PublisherId],
[Publisher_name],
[PublisherActiveYesNo]
    FROM [dbo].[Publisher]
    WHERE [PublisherId] = @PublisherId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRegions]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RegionId],
[Region_name],
[RegionActiveYesNo]
    FROM [dbo].[Region]
    ORDER BY [RegionId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRegionById]
    @RegionId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RegionId],
[Region_name],
[RegionActiveYesNo]
    FROM [dbo].[Region]
    WHERE [RegionId] = @RegionId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRegionSaless]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RegionSalesId],
[Region_id],
[Game_platform_id],
[Num_sales],
[RegionSalesActiveYesNo]
    FROM [dbo].[RegionSales]
    ORDER BY [RegionSalesId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRegionSalesById]
    @RegionSalesId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RegionSalesId],
[Region_id],
[Game_platform_id],
[Num_sales],
[RegionSalesActiveYesNo]
    FROM [dbo].[RegionSales]
    WHERE [RegionSalesId] = @RegionSalesId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfos]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo]
    FROM [dbo].[UserInfo]
    ORDER BY [UserInfoID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo]
    FROM [dbo].[UserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoAccessLevels]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoAccessLevelID],
[UserInfoAccessLevelName],
[UserInfoAccessLevelNum],
[UserInfoAccessLevelActiveYesNo]
    FROM [dbo].[UserInfoAccessLevel]
    ORDER BY [UserInfoAccessLevelID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoAccessLevelID],
[UserInfoAccessLevelName],
[UserInfoAccessLevelNum],
[UserInfoAccessLevelActiveYesNo]
    FROM [dbo].[UserInfoAccessLevel]
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCompanys]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCompanyID],
[UserInfoCompanyEIN],
[UserInfoCompanyName],
[UserInfoCompanyAddress1],
[UserInfoCompanyAddress2],
[UserInfoCompanyCityStateZip],
[UserInfoCompanyTelephone],
[UserInfoCompanyEmailAddress],
[UserCompanyWebsiteAddress],
[UserInfoCountriesID],
[UserInfoCompanyActiveYesNo]
    FROM [dbo].[UserInfoCompany]
    ORDER BY [UserInfoCompanyID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCompanyById]
    @UserInfoCompanyID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCompanyID],
[UserInfoCompanyEIN],
[UserInfoCompanyName],
[UserInfoCompanyAddress1],
[UserInfoCompanyAddress2],
[UserInfoCompanyCityStateZip],
[UserInfoCompanyTelephone],
[UserInfoCompanyEmailAddress],
[UserCompanyWebsiteAddress],
[UserInfoCountriesID],
[UserInfoCompanyActiveYesNo]
    FROM [dbo].[UserInfoCompany]
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCountriess]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCountriesID],
[UserInfoCountriesName],
[UserInfoCountriesActiveYesNo]
    FROM [dbo].[UserInfoCountries]
    ORDER BY [UserInfoCountriesID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCountriesById]
    @UserInfoCountriesID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCountriesID],
[UserInfoCountriesName],
[UserInfoCountriesActiveYesNo]
    FROM [dbo].[UserInfoCountries]
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoStatuss]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoStatusID],
[UserInfoStatusName],
[UserInfoStatusActiveYesNo]
    FROM [dbo].[UserInfoStatus]
    ORDER BY [UserInfoStatusID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoStatusById]
    @UserInfoStatusID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoStatusID],
[UserInfoStatusName],
[UserInfoStatusActiveYesNo]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoAccessLevelXrefs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoAccessLevelXrefID],
[UserInfoID],
[UserInfoAccessLevelID],
[UserInfoUserInfoAccessLevelXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    ORDER BY [UserInfoUserInfoAccessLevelXrefID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoAccessLevelXrefID],
[UserInfoID],
[UserInfoAccessLevelID],
[UserInfoUserInfoAccessLevelXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoCompanyXrefs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoCompanyXrefID],
[UserInfoID],
[UserInfoCompanyID],
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],
[UserInfoUserInfoCompanyXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoCompanyXref]
    ORDER BY [UserInfoUserInfoCompanyXrefID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoCompanyXrefID],
[UserInfoID],
[UserInfoCompanyID],
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],
[UserInfoUserInfoCompanyXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoCompanyXref]
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewGamePublishersById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    VGamePublisher.[GamePublisherId],
VGamePublisher.[GamePublisherUserInfoStatusID],
VGamePublisher.[GamePublisherUserInfoCompanyID],
VGamePublisher.[GameId],
VGamePublisher.[PublisherId],
VGamePublisher.[GamePublisherActiveYesNo],
VGamePublisher.[UserInfoCompanyName],
VGamePublisher.[UserInfoStatusName],
VGamePublisher.[Game_name],
VGamePublisher.[Publisher_name]
    FROM [dbo].[ViewGamePublisher] VGamePublisher
    JOIN [dbo].[UserInfoCompany] UC ON UC.[UserInfoCompanyID] = VGamePublisher.[GamePublisherUserInfoCompanyID]
    JOIN [dbo].[UserInfoUserInfoCompanyXref] UUC ON UUC.[UserInfoCompanyID] = UC.[UserInfoCompanyID]
    WHERE [UserInfoID] = @UserInfoID
 AND [GamePublisherActiveYesNo] = 1
    ORDER BY [GamePublisherId] ASC;

    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewGamePublisherApprovesById]
    @GamePublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [GamePublisherApproveID] ASC) AS GamePublisherApproveID,
    [GamePublisherId],
    [UserInfoID],
    [UserInfoJobTitle],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherId] = @GamePublisherId;

    END

    GO
    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewGamePublisherLogsById]
    @GamePublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [GamePublisherLogID] ASC) AS GamePublisherLogID,
    [GamePublisherId],
    [LogMessage],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[GamePublisherLog]
    WHERE [GamePublisherId] = @GamePublisherId;


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewGamePublisherById]
    @GamePublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherId],
[GamePublisherUserInfoStatusID],
[GamePublisherUserInfoCompanyID],
[GameId],
[PublisherId],
[GamePublisherActiveYesNo],
[UserInfoCompanyName],
[UserInfoStatusName],
[Game_name],
[Publisher_name]
    FROM [dbo].[ViewGamePublisher]
    WHERE [GamePublisherId] = @GamePublisherId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewGamePublishersById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    VGamePublisher.[GamePublisherId],
VGamePublisher.[GamePublisherUserInfoStatusID],
VGamePublisher.[GamePublisherUserInfoCompanyID],
VGamePublisher.[GameId],
VGamePublisher.[PublisherId],
VGamePublisher.[GamePublisherActiveYesNo],
VGamePublisher.[UserInfoCompanyName],
VGamePublisher.[UserInfoStatusName],
VGamePublisher.[Game_name],
VGamePublisher.[Publisher_name]
    FROM [dbo].[ViewGamePublisher] VGamePublisher
    JOIN [dbo].[UserInfoCompany] UC ON UC.[UserInfoCompanyID] = VGamePublisher.[GamePublisherUserInfoCompanyID]
    JOIN [dbo].[UserInfoUserInfoCompanyXref] UUC ON UUC.[UserInfoCompanyID] = UC.[UserInfoCompanyID]
    WHERE [UserInfoID] = @UserInfoID
    ORDER BY [GamePublisherId] ASC;

    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewGamePublisherApprovesById]
    @GamePublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [GamePublisherApproveID] ASC) AS GamePublisherApproveID,
    [GamePublisherId],
    [UserInfoID],
    [UserInfoJobTitle],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[GamePublisherApprove]
    WHERE [GamePublisherId] = @GamePublisherId;

    END

    GO
    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewGamePublisherLogsById]
    @GamePublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [GamePublisherLogID] ASC) AS GamePublisherLogID,
    [GamePublisherId],
    [LogMessage],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[GamePublisherLog]
    WHERE [GamePublisherId] = @GamePublisherId;


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/17/2026 7:24:48 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewGamePublisherById]
    @GamePublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GamePublisherId],
[GamePublisherUserInfoStatusID],
[GamePublisherUserInfoCompanyID],
[GameId],
[PublisherId],
[GamePublisherActiveYesNo],
[UserInfoCompanyName],
[UserInfoStatusName],
[Game_name],
[Publisher_name]
    FROM [dbo].[ViewGamePublisher]
    WHERE [GamePublisherId] = @GamePublisherId;

    END
    GO

  



  