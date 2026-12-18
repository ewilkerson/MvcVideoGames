
    USE [VideoGamesDb]
    GO

    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    

    EXEC sys.sp_dropextendedproperty @name=N'MS_DiagramPaneCount' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ViewGamePublisher'
    GO

    EXEC sys.sp_dropextendedproperty @name=N'MS_DiagramPane1' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ViewGamePublisher'
    GO

    /****** Object:  View [dbo].[ViewGamePublisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    DROP VIEW [dbo].[ViewGamePublisher]
    GO

    /****** Object:  View [dbo].[ViewGamePublisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO


    CREATE VIEW [dbo].[ViewGamePublisher]
    WITH SCHEMABINDING
    AS
    SELECT        GamePublisher.[GamePublisherId],
GamePublisher.[GamePublisherUserInfoStatusID],
GamePublisher.[GamePublisherUserInfoCompanyID],
GamePublisher.[GameId],
GamePublisher.[PublisherId],
GamePublisher.[GamePublisherActiveYesNo],
GamePublisher.[Game_name],
GamePublisher.[Publisher_name],

    UserInfoStatus.[UserInfoStatusName],
    UserInfoCompany.[UserInfoCompanyName]
    FROM            [dbo].[GamePublisher] GamePublisher INNER JOIN
    [dbo].[UserInfoStatus] UserInfoStatus ON GamePublisher.[GamePublisherUserInfoStatusID] = UserInfoStatus.[UserInfoStatusID] INNER JOIN
    [dbo].[UserInfoCompany] UserInfoCompany ON GamePublisher.[GamePublisherUserInfoUserInfoCompanyID] = UserInfoCompany.[UserInfoCompanyID]
    GO

    EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
    Begin DesignProperties =
    Begin PaneConfigurations =
    Begin PaneConfiguration = 0
    NumPanes = 4
    Configuration = "(H (1[40] 4[20] 2[20] 3) )"
    End
    Begin PaneConfiguration = 1
    NumPanes = 3
    Configuration = "(H (1 [50] 4 [25] 3))"
    End
    Begin PaneConfiguration = 2
    NumPanes = 3
    Configuration = "(H (1 [50] 2 [25] 3))"
    End
    Begin PaneConfiguration = 3
    NumPanes = 3
    Configuration = "(H (4 [30] 2 [40] 3))"
    End
    Begin PaneConfiguration = 4
    NumPanes = 2
    Configuration = "(H (1 [56] 3))"
    End
    Begin PaneConfiguration = 5
    NumPanes = 2
    Configuration = "(H (2 [66] 3))"
    End
    Begin PaneConfiguration = 6
    NumPanes = 2
    Configuration = "(H (4 [50] 3))"
    End
    Begin PaneConfiguration = 7
    NumPanes = 1
    Configuration = "(V (3))"
    End
    Begin PaneConfiguration = 8
    NumPanes = 3
    Configuration = "(H (1[56] 4[18] 2) )"
    End
    Begin PaneConfiguration = 9
    NumPanes = 2
    Configuration = "(H (1 [75] 4))"
    End
    Begin PaneConfiguration = 10
    NumPanes = 2
    Configuration = "(H (1[66] 2) )"
    End
    Begin PaneConfiguration = 11
    NumPanes = 2
    Configuration = "(H (4 [60] 2))"
    End
    Begin PaneConfiguration = 12
    NumPanes = 1
    Configuration = "(H (1) )"
    End
    Begin PaneConfiguration = 13
    NumPanes = 1
    Configuration = "(V (4))"
    End
    Begin PaneConfiguration = 14
    NumPanes = 1
    Configuration = "(V (2))"
    End
    ActivePaneConfig = 0
    End
    Begin DiagramPane =
    Begin Origin =
    Top = 0
    Left = 0
    End
    Begin Tables =
    Begin Table = "GamePublisher"
    Begin Extent =
    Top = 6
    Left = 38
    Bottom = 379
    Right = 227
    End
    DisplayFlags = 280
    TopColumn = 2
    End
    Begin Table = "UserInfoStatus"
    Begin Extent =
    Top = 6
    Left = 265
    Bottom = 188
    Right = 497
    End
    DisplayFlags = 280
    TopColumn = 0
    End
    Begin Table = "UserInfoCompany"
    Begin Extent =
    Top = 229
    Left = 281
    Bottom = 441
    Right = 533
    End
    DisplayFlags = 280
    TopColumn = 0
    End
    End
    End
    Begin SQLPane =
    End
    Begin DataPane =
    Begin ParameterDefaults = ""
    End
    End
    Begin CriteriaPane =
    Begin ColumnWidths = 11
    Column = 1440
    Alias = 900
    Table = 1170
    Output = 720
    Append = 1400
    NewValue = 1170
    SortType = 1350
    SortOrder = 1410
    GroupBy = 1350
    Filter = 1350
    Or = 1350
    Or = 1350
    Or = 1350
    End
    End
    End
    ' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ViewGamePublisher'
    GO

    EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ViewGamePublisher'
    GO

    /****** Object:  Index [ClusteredIndex-ViewGamePublisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    DROP INDEX [ClusteredIndex-ViewGamePublisher] ON [dbo].[ViewGamePublisher] WITH ( ONLINE = OFF )
    GO

    SET ARITHABORT ON
    SET CONCAT_NULL_YIELDS_NULL ON
    SET QUOTED_IDENTIFIER ON
    SET ANSI_NULLS ON
    SET ANSI_PADDING ON
    SET ANSI_WARNINGS ON
    SET NUMERIC_ROUNDABORT OFF
    GO

    /****** Object:  Index [ClusteredIndex-ViewGamePublisher]    Script Date: 12/17/2026 7:24:48 PM ******/
    CREATE UNIQUE CLUSTERED INDEX [ClusteredIndex-ViewGamePublisher] ON [dbo].[ViewGamePublisher]
    (
    [GamePublisherId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    GO

  



  