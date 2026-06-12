CREATE TABLE [dbo].[Tickets] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [Title]         NVARCHAR (50)  NOT NULL,
    [Description]   NVARCHAR (MAX) NOT NULL,
    [DateCreated]   DATETIME2 (7)  CONSTRAINT [DEFAULT_Tickets_DateCreated] DEFAULT (getutcdate()) NOT NULL,
    [DateCompleted] DATETIME2 (7)  NULL,
    [Priority]      INT            CONSTRAINT [DEFAULT_Tickets_Priority] DEFAULT ((5)) NOT NULL,
    CONSTRAINT [PK_Tickets] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO

