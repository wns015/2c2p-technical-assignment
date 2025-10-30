USE [2C2P]
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_CATALOG = '2C2P' and TABLE_NAME = 'Transactions')
	BEGIN
		CREATE TABLE [Transactions](
			[Id] [uniqueidentifier] NOT NULL,
			[FileUploadHistoryFK] [uniqueidentifier] NOT NULL,
			[TransactionId] [nvarchar](50) NOT NULL,
			[Amount] [decimal] NOT NULL,
			[CurrencyFK] [uniqueidentifier] NOT NULL, 
			[TransactionDate] [datetime] NOT NULL,
			[StatusFK] [uniqueidentifier] NOT NULL,
			[IsActive] [bit] NOT NULL,
			[CreateDate] [datetime] NOT NULL,
		 CONSTRAINT [PK_Transactions] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)) ON [PRIMARY]
	END
ELSE
    BEGIN
        print 'Transactions table already exists.';
    END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_CATALOG = '2C2P' and TABLE_NAME = 'Currency')
	BEGIN
		CREATE TABLE [Currency](
			[Id] [uniqueidentifier] NOT NULL,
			[Name] [nvarchar](150) NOT NULL,
			[Code] [nvarchar](50) NOT NULL,
			[IsActive] [bit] NOT NULL,
			[CreateDate] [datetime] NULL,
		 CONSTRAINT [PK_Currency] PRIMARY KEY CLUSTERED 
		(
			[Id] ASC
		)) ON [PRIMARY]
	END
ELSE
    BEGIN
        print 'Currency table already exists.';
    END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_CATALOG = '2C2P' and TABLE_NAME = 'StatusCodes')
	BEGIN
		CREATE TABLE [StatusCodes](
			[Id] [uniqueidentifier] NOT NULL,
			[StatusCode] [nvarchar](1) NOT NULL,
			[Status] [nvarchar](50) NOT NULL,
			[IsActive] [bit] NOT NULL,
			[CreateDate] [datetime] NULL,
		CONSTRAINT [PK_StatusCodes] PRIMARY KEY CLUSTERED
		(
			[Id] ASC
		)) ON [PRIMARY]
	END
ELSE
BEGIN
    print 'StatusCodes table already exists.';
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_CATALOG = '2C2P' and TABLE_NAME = 'FileUploadHistory')
	BEGIN
		CREATE TABLE [FileUploadHistory](
			[Id] [uniqueidentifier] NOT NULL,
			[FileName] [nvarchar](150) NOT NULL,
			[IsActive] [bit] NOT NULL,
			[CreateDate] [datetime] NULL,
		CONSTRAINT [PK_FileUploadHistory] PRIMARY KEY CLUSTERED
		(
			[Id] ASC
		)) ON [PRIMARY]
	END
ELSE
BEGIN
	print 'FileUploadHistory table already exists'
END
GO

ALTER TABLE [Transactions] ADD  CONSTRAINT [DF_Transactions_Id]  DEFAULT (newid()) FOR [ID]
GO
ALTER TABLE [Transactions] ADD  CONSTRAINT [DF_Transactions_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [Currency] ADD  CONSTRAINT [DF_Currency_Id]  DEFAULT (newid()) FOR [ID]
GO
ALTER TABLE [Currency] ADD  CONSTRAINT [DF_Currency_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [StatusCodes] ADD  CONSTRAINT [DF_StatusCodes_Id]  DEFAULT (newid()) FOR [ID]
GO
ALTER TABLE [StatusCodes] ADD  CONSTRAINT [DF_StatusCodes_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [FileUploadHistory] ADD  CONSTRAINT [DF_FileUploadHistory_Id]  DEFAULT (newid()) FOR [ID]
GO
ALTER TABLE [FileUploadHistory] ADD  CONSTRAINT [DF_FileUploadHistory_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO

ALTER TABLE [Transactions]  WITH CHECK ADD  CONSTRAINT [FK_Transactions_Currency] FOREIGN KEY([CurrencyFK])
REFERENCES [Currency] ([Id])
GO

ALTER TABLE [Transactions]  WITH CHECK ADD  CONSTRAINT [FK_Transactions_StatusCodes] FOREIGN KEY([StatusFK])
REFERENCES [StatusCodes] ([Id])
GO

ALTER TABLE [Transactions]  WITH CHECK ADD  CONSTRAINT [FK_Transactions_FileUploadHistory] FOREIGN KEY([FileUploadHistoryFK])
REFERENCES [FileUploadHistory] ([Id])
GO