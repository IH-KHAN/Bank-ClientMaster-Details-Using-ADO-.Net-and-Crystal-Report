
Create Database BankDatabase
Go

Use BankDatabase
Go

CREATE TABLE [dbo].[AccountType] (
    [TypeID]       INT          NOT NULL,
    [AccountClass] VARCHAR (20) NOT NULL,--individual/joint/business
    [AccountType]  VARCHAR (50) NOT NULL,--saving/fdr/current
    PRIMARY KEY CLUSTERED ([TypeID] ASC)
);


CREATE TABLE [dbo].[Branch] (
    [BranchID]   INT          IDENTITY (100, 10) NOT NULL,
    [BranchName] VARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([BranchID] ASC)
);


CREATE TABLE [dbo].[Clients] (
    [ClientID]          INT             IDENTITY (10000, 1) NOT NULL,
    [ClientName]        VARCHAR (100)   NOT NULL,
    [ClientAddress]     VARCHAR (100)   NOT NULL,
    [ClientContact]     VARCHAR (12)    NOT NULL,
    [ClientCreditScore] INT             NOT NULL,
    [ClientNID]         INT             NOT NULL,
    [ClientPhoto]       VARBINARY (MAX) NULL,
    [BranchID]          INT             NULL,
    PRIMARY KEY CLUSTERED ([ClientID] ASC),
    UNIQUE NONCLUSTERED ([ClientNID] ASC),
    FOREIGN KEY ([BranchID]) REFERENCES [dbo].[Branch] ([BranchID]),
    CHECK ([ClientContact] like '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CHECK ([ClientCreditScore]>=(0) AND [ClientCreditScore]<=(1000))
);

CREATE TABLE [dbo].[Account] (
    [AccountID]      INT   IDENTITY (1, 1) NOT NULL,
    [ClientID]       INT   NOT NULL,
    [TypeID]         INT   NOT NULL,
    [AccountNumber]  INT   NOT NULL,
    [AccountBalance] MONEY NOT NULL,
    [OpeningDate]    DATE  DEFAULT (getdate()) NULL,
    [IsActive]             BIT             DEFAULT ((0)) NOT NULL,
    PRIMARY KEY CLUSTERED ([AccountID] ASC),
    FOREIGN KEY ([ClientID]) REFERENCES [dbo].[Clients] ([ClientID]),
    FOREIGN KEY ([TypeID]) REFERENCES [dbo].[AccountType] ([TypeID]),
    CHECK ([AccountNumber] like '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
);



SET IDENTITY_INSERT [dbo].[Branch] ON
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (100, N'Gulshan Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (110, N'Banani Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (120, N'Motijheel Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (130, N'Dhanmondi Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (140, N'Uttara Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (150, N'Mirpur Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (160, N'Savar Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (170, N'Keraniganj Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (180, N'Narayanganj Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (190, N'Gazipur Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (200, N'Tongi Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (210, N'Cumilla Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (220, N'Sylhet Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (230, N'Chowhatta Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (240, N'Agrabad Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (250, N'Pahartali Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (260, N'Khulna Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (270, N'Jessore Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (280, N'Barishal Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (290, N'Rajshahi Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (300, N'Rangpur Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (310, N'Mymensingh Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (320, N'Dinajpur Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (330, N'Bogra Branch')
INSERT INTO [dbo].[Branch] ([BranchID], [BranchName]) VALUES (340, N'Coxs Bazar Branch')
SET IDENTITY_INSERT [dbo].[Branch] OFF

INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (1, N'Individual', N'Current')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (2, N'Individual', N'Savings')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (3, N'Individual', N'FDR')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (4, N'Joint', N'Current')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (5, N'Joint', N'Savings')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (6, N'Joint', N'FDR')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (7, N'Company', N'Current')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (8, N'Company', N'Savings')
INSERT INTO [dbo].[AccountType] ([TypeID], [AccountClass], [AccountType]) VALUES (9, N'Company', N'FDR')
