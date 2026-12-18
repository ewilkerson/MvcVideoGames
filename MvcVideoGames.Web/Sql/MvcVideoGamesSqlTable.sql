
    USE [VideoGamesDb]
    GO

    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    
    ALTER TABLE [dbo].[Game] DROP CONSTRAINT [DF_Game_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Game]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Game]') AND type in (N'U'))
    DROP TABLE [dbo].[Game]
    GO

    /****** Object:  Table [dbo].[Game]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Game](
    [GameId] [int] IDENTITY(1, 1) NOT NULL,
[Genre_id] [int] NOT NULL,
[Game_name] [varchar](200) NOT NULL,
[GameActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Game] PRIMARY KEY CLUSTERED
    (
    [GameId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Game] ADD  CONSTRAINT [DF_Game_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[GamePlatform] DROP CONSTRAINT [DF_GamePlatform_UpdateDate]
    GO

    /****** Object:  Table [dbo].[GamePlatform]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GamePlatform]') AND type in (N'U'))
    DROP TABLE [dbo].[GamePlatform]
    GO

    /****** Object:  Table [dbo].[GamePlatform]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[GamePlatform](
    [GamePlatformId] [int] IDENTITY(1, 1) NOT NULL,
[Game_publisher_id] [int] NOT NULL,
[Platform_id] [int] NOT NULL,
[Release_year] [int] NOT NULL,
[GamePlatformActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_GamePlatform] PRIMARY KEY CLUSTERED
    (
    [GamePlatformId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[GamePlatform] ADD  CONSTRAINT [DF_GamePlatform_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[GamePublisher] DROP CONSTRAINT [DF_GamePublisher_UpdateDate]
    GO

    /****** Object:  Table [dbo].[GamePublisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GamePublisher]') AND type in (N'U'))
    DROP TABLE [dbo].[GamePublisher]
    GO

    /****** Object:  Table [dbo].[GamePublisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[GamePublisher](
    [GamePublisherId] [int] IDENTITY(1, 1) NOT NULL,
[GamePublisherUserInfoStatusID] [int] NOT NULL,
[GamePublisherUserInfoCompanyID] [int] NOT NULL,
[GameId] [int] NOT NULL,
[PublisherId] [int] NOT NULL,
[GamePublisherActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_GamePublisher] PRIMARY KEY CLUSTERED
    (
    [GamePublisherId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[GamePublisher] ADD  CONSTRAINT [DF_GamePublisher_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[GamePublisherApprove] DROP CONSTRAINT [DF_GamePublisherApprove_UpdateDate]
    GO

    /****** Object:  Table [dbo].[GamePublisherApprove]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GamePublisherApprove]') AND type in (N'U'))
    DROP TABLE [dbo].[GamePublisherApprove]
    GO

    /****** Object:  Table [dbo].[GamePublisherApprove]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[GamePublisherApprove](
    [GamePublisherApproveID] [int] IDENTITY(1, 1) NOT NULL,
[GamePublisherId] [int] NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_GamePublisherApprove] PRIMARY KEY CLUSTERED
    (
    [GamePublisherApproveID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[GamePublisherApprove] ADD  CONSTRAINT [DF_GamePublisherApprove_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[GamePublisherLog] DROP CONSTRAINT [DF_GamePublisherLog_UpdateDate]
    GO

    /****** Object:  Table [dbo].[GamePublisherLog]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GamePublisherLog]') AND type in (N'U'))
    DROP TABLE [dbo].[GamePublisherLog]
    GO

    /****** Object:  Table [dbo].[GamePublisherLog]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[GamePublisherLog](
    [GamePublisherLogID] [int] IDENTITY(1, 1) NOT NULL,
[GamePublisherId] [int] NOT NULL,
[LogMessage] [varchar](2000) NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_GamePublisherLog] PRIMARY KEY CLUSTERED
    (
    [GamePublisherLogID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[GamePublisherLog] ADD  CONSTRAINT [DF_GamePublisherLog_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Genre] DROP CONSTRAINT [DF_Genre_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Genre]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Genre]') AND type in (N'U'))
    DROP TABLE [dbo].[Genre]
    GO

    /****** Object:  Table [dbo].[Genre]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Genre](
    [GenreId] [int] IDENTITY(1, 1) NOT NULL,
[Genre_name] [varchar](50) NOT NULL,
[GenreActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Genre] PRIMARY KEY CLUSTERED
    (
    [GenreId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Genre] ADD  CONSTRAINT [DF_Genre_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[LoadUserInfo] DROP CONSTRAINT [DF_LoadUserInfo_UpdateDate]
    GO

    /****** Object:  Table [dbo].[LoadUserInfo]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LoadUserInfo]') AND type in (N'U'))
    DROP TABLE [dbo].[LoadUserInfo]
    GO

    /****** Object:  Table [dbo].[LoadUserInfo]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[LoadUserInfo](
    [UserInfoID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoUserIdentityName] [nvarchar](50) NOT NULL,
[UserInfoUserName] [nvarchar](50) NOT NULL,
[UserInfoFullName] [nvarchar](50) NOT NULL,
[UserInfoEmailAddress] [nvarchar](50) NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,
[UserInfoActiveYesNo] [bit] NOT NULL,
[UserInfoAccessLevelID] [int] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_LoadUserInfo] PRIMARY KEY CLUSTERED
    (
    [UserInfoID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[LoadUserInfo] ADD  CONSTRAINT [DF_LoadUserInfo_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Platform] DROP CONSTRAINT [DF_Platform_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Platform]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Platform]') AND type in (N'U'))
    DROP TABLE [dbo].[Platform]
    GO

    /****** Object:  Table [dbo].[Platform]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Platform](
    [PlatformId] [int] IDENTITY(1, 1) NOT NULL,
[Platform_name] [varchar](50) NOT NULL,
[PlatformActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Platform] PRIMARY KEY CLUSTERED
    (
    [PlatformId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Platform] ADD  CONSTRAINT [DF_Platform_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Publisher] DROP CONSTRAINT [DF_Publisher_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Publisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Publisher]') AND type in (N'U'))
    DROP TABLE [dbo].[Publisher]
    GO

    /****** Object:  Table [dbo].[Publisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Publisher](
    [PublisherId] [int] IDENTITY(1, 1) NOT NULL,
[Publisher_name] [varchar](100) NOT NULL,
[PublisherActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Publisher] PRIMARY KEY CLUSTERED
    (
    [PublisherId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Publisher] ADD  CONSTRAINT [DF_Publisher_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Region] DROP CONSTRAINT [DF_Region_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Region]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Region]') AND type in (N'U'))
    DROP TABLE [dbo].[Region]
    GO

    /****** Object:  Table [dbo].[Region]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Region](
    [RegionId] [int] IDENTITY(1, 1) NOT NULL,
[Region_name] [varchar](50) NOT NULL,
[RegionActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Region] PRIMARY KEY CLUSTERED
    (
    [RegionId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Region] ADD  CONSTRAINT [DF_Region_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[RegionSales] DROP CONSTRAINT [DF_RegionSales_UpdateDate]
    GO

    /****** Object:  Table [dbo].[RegionSales]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RegionSales]') AND type in (N'U'))
    DROP TABLE [dbo].[RegionSales]
    GO

    /****** Object:  Table [dbo].[RegionSales]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[RegionSales](
    [RegionSalesId] [int] IDENTITY(1, 1) NOT NULL,
[Region_id] [int] NOT NULL,
[Game_platform_id] [int] NOT NULL,
[Num_sales] [decimal](5,2) NOT NULL,
[RegionSalesActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_RegionSales] PRIMARY KEY CLUSTERED
    (
    [RegionSalesId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[RegionSales] ADD  CONSTRAINT [DF_RegionSales_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfo] DROP CONSTRAINT [DF_UserInfo_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfo]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfo]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfo]
    GO

    /****** Object:  Table [dbo].[UserInfo]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfo](
    [UserInfoID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoUserIdentityName] [nvarchar](50) NOT NULL,
[UserInfoUserName] [nvarchar](50) NOT NULL,
[UserInfoFullName] [nvarchar](50) NOT NULL,
[UserInfoEmailAddress] [nvarchar](50) NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,
[UserInfoActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfo] PRIMARY KEY CLUSTERED
    (
    [UserInfoID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfo] ADD  CONSTRAINT [DF_UserInfo_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoAccessLevel] DROP CONSTRAINT [DF_UserInfoAccessLevel_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoAccessLevel]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoAccessLevel]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoAccessLevel]
    GO

    /****** Object:  Table [dbo].[UserInfoAccessLevel]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoAccessLevel](
    [UserInfoAccessLevelID] [int] NOT NULL,
[UserInfoAccessLevelName] [nvarchar](50) NOT NULL,
[UserInfoAccessLevelNum] [int] NOT NULL,
[UserInfoAccessLevelActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoAccessLevel] PRIMARY KEY CLUSTERED
    (
    [UserInfoAccessLevelID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoAccessLevel] ADD  CONSTRAINT [DF_UserInfoAccessLevel_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoCompany] DROP CONSTRAINT [DF_UserInfoCompany_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoCompany]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoCompany]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoCompany]
    GO

    /****** Object:  Table [dbo].[UserInfoCompany]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoCompany](
    [UserInfoCompanyID] [int] NOT NULL,
[UserInfoCompanyEIN] [nvarchar](50) NOT NULL,
[UserInfoCompanyName] [nvarchar](200) NOT NULL,
[UserInfoCompanyAddress1] [nvarchar](60) NOT NULL,
[UserInfoCompanyAddress2] [nvarchar](60) NOT NULL,
[UserInfoCompanyCityStateZip] [nvarchar](60) NOT NULL,
[UserInfoCompanyTelephone] [nvarchar](50) NOT NULL,
[UserInfoCompanyEmailAddress] [nvarchar](50) NOT NULL,
[UserCompanyWebsiteAddress] [nvarchar](50) NOT NULL,
[UserInfoCountriesID] [int] NULL,
[UserInfoCompanyActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoCompany] PRIMARY KEY CLUSTERED
    (
    [UserInfoCompanyID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoCompany] ADD  CONSTRAINT [DF_UserInfoCompany_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoCountries] DROP CONSTRAINT [DF_UserInfoCountries_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoCountries]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoCountries]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoCountries]
    GO

    /****** Object:  Table [dbo].[UserInfoCountries]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoCountries](
    [UserInfoCountriesID] [int] NOT NULL,
[UserInfoCountriesName] [nvarchar](50) NOT NULL,
[UserInfoCountriesActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoCountries] PRIMARY KEY CLUSTERED
    (
    [UserInfoCountriesID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoCountries] ADD  CONSTRAINT [DF_UserInfoCountries_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoStatus] DROP CONSTRAINT [DF_UserInfoStatus_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoStatus]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoStatus]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoStatus]
    GO

    /****** Object:  Table [dbo].[UserInfoStatus]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoStatus](
    [UserInfoStatusID] [int] NOT NULL,
[UserInfoStatusName] [nvarchar](50) NOT NULL,
[UserInfoStatusActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoStatus] PRIMARY KEY CLUSTERED
    (
    [UserInfoStatusID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoStatus] ADD  CONSTRAINT [DF_UserInfoStatus_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoUserInfoAccessLevelXref] DROP CONSTRAINT [DF_UserInfoUserInfoAccessLevelXref_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoAccessLevelXref]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoUserInfoAccessLevelXref]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoUserInfoAccessLevelXref]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoAccessLevelXref]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoUserInfoAccessLevelXref](
    [UserInfoUserInfoAccessLevelXrefID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoAccessLevelID] [int] NOT NULL,
[UserInfoUserInfoAccessLevelXrefActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoUserInfoAccessLevelXref] PRIMARY KEY CLUSTERED
    (
    [UserInfoUserInfoAccessLevelXrefID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoUserInfoAccessLevelXref] ADD  CONSTRAINT [DF_UserInfoUserInfoAccessLevelXref_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoUserInfoCompanyXref] DROP CONSTRAINT [DF_UserInfoUserInfoCompanyXref_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoCompanyXref]    Script Date: 12/17/2026 7:24:48 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoUserInfoCompanyXref]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoUserInfoCompanyXref]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoCompanyXref]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoUserInfoCompanyXref](
    [UserInfoUserInfoCompanyXrefID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoCompanyID] [int] NOT NULL,
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo] [bit] NOT NULL,
[UserInfoUserInfoCompanyXrefActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoUserInfoCompanyXref] PRIMARY KEY CLUSTERED
    (
    [UserInfoUserInfoCompanyXrefID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoUserInfoCompanyXref] ADD  CONSTRAINT [DF_UserInfoUserInfoCompanyXref_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  



  