USE [Teste]
GO
/****** Object:  Table [dbo].[Auction]    Script Date: 08/04/2026 08:48:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Auction](
	[idAuction] [int] IDENTITY(1,1) NOT NULL,
	[AuctionStatusId] [int] NULL,
	[Title] [varchar](50) NULL,
	[Date] [datetime] NULL,
 CONSTRAINT [PK_Auction] PRIMARY KEY CLUSTERED 
(
	[idAuction] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AuctionBid]    Script Date: 08/04/2026 08:48:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AuctionBid](
	[idAuctionBid] [int] IDENTITY(1,1) NOT NULL,
	[UserClientId] [int] NULL,
	[idLot] [int] NULL,
	[AuctionId] [int] NULL,
	[Date] [datetime] NULL,
	[Value] [decimal](18, 2) NULL,
 CONSTRAINT [PK_AuctionBid] PRIMARY KEY CLUSTERED 
(
	[idAuctionBid] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Lot]    Script Date: 08/04/2026 08:48:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Lot](
	[idLot] [int] IDENTITY(1,1) NOT NULL,
	[AuctionId] [int] NULL,
	[Title] [varchar](150) NULL,
	[Price] [decimal](18, 2) NULL,
	[IsActive] [bit] NULL,
 CONSTRAINT [PK_Lot] PRIMARY KEY CLUSTERED 
(
	[idLot] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[StatusAuction]    Script Date: 08/04/2026 08:48:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StatusAuction](
	[idAuctionStatus] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NULL,
 CONSTRAINT [PK_StatusAuction] PRIMARY KEY CLUSTERED 
(
	[idAuctionStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[UserClient]    Script Date: 08/04/2026 08:48:28 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserClient](
	[idUserClient] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](100) NULL,
	[Email] [varchar](50) NULL,
	[password_2] [varchar](256) NULL,
PRIMARY KEY CLUSTERED 
(
	[idUserClient] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Auction]  WITH CHECK ADD  CONSTRAINT [FK_Auction_StatusAuction] FOREIGN KEY([AuctionStatusId])
REFERENCES [dbo].[StatusAuction] ([idAuctionStatus])
GO
ALTER TABLE [dbo].[Auction] CHECK CONSTRAINT [FK_Auction_StatusAuction]
GO
ALTER TABLE [dbo].[AuctionBid]  WITH CHECK ADD  CONSTRAINT [FK_AuctionBid_Auction] FOREIGN KEY([AuctionId])
REFERENCES [dbo].[Auction] ([idAuction])
GO
ALTER TABLE [dbo].[AuctionBid] CHECK CONSTRAINT [FK_AuctionBid_Auction]
GO
ALTER TABLE [dbo].[AuctionBid]  WITH CHECK ADD  CONSTRAINT [FK_AuctionBid_Lot] FOREIGN KEY([idLot])
REFERENCES [dbo].[Lot] ([idLot])
GO
ALTER TABLE [dbo].[AuctionBid] CHECK CONSTRAINT [FK_AuctionBid_Lot]
GO
ALTER TABLE [dbo].[AuctionBid]  WITH CHECK ADD  CONSTRAINT [FK_AuctionBid_UserClient] FOREIGN KEY([UserClientId])
REFERENCES [dbo].[UserClient] ([idUserClient])
GO
ALTER TABLE [dbo].[AuctionBid] CHECK CONSTRAINT [FK_AuctionBid_UserClient]
GO
ALTER TABLE [dbo].[Lot]  WITH CHECK ADD  CONSTRAINT [FK_Lot_Auction] FOREIGN KEY([AuctionId])
REFERENCES [dbo].[Auction] ([idAuction])
GO
ALTER TABLE [dbo].[Lot] CHECK CONSTRAINT [FK_Lot_Auction]
GO
