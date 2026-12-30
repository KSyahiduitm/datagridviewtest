-- =============================================
-- LEVEL 0: ROOT TABLES
-- =============================================
CREATE TABLE [dbo].[Employee] (
    [EmployeeID]         VARCHAR (50)  NOT NULL,
    [EmployeeRole]       VARCHAR (50)  NOT NULL,
    [EmployeeDepartment] VARCHAR (50)  NOT NULL,
    [EmployeeIC]         VARCHAR (20)  NOT NULL,
    [EmployeeDOB]        DATE          NOT NULL,
    [EmployeeLName]      VARCHAR (100) NOT NULL,
    [EmployeeFName]      VARCHAR (100) NOT NULL,
    [EmployeeStartDate]  DATE          NOT NULL,
    [EmployeeKPI]        VARCHAR (MAX) NULL,
    [EmployeeAddress]    VARCHAR (255) NULL,
    [EmployeeStatus]     VARCHAR (20)  NOT NULL CONSTRAINT [DF_Employee_EmployeeStatus] DEFAULT ('full-time'),
    [EmployeePhone]      VARCHAR (20)  NOT NULL,
    [EmployeeEmail]      VARCHAR (100) NULL,
    CONSTRAINT [PK_Employee] PRIMARY KEY CLUSTERED ([EmployeeID] ASC),
    CONSTRAINT [CK_Employee_EmployeeStatus] CHECK ([EmployeeStatus] IN ('intern', 'part-time', 'full-time', 'dismissed'))
);
GO

CREATE TABLE [dbo].[Inventory] (
    [PartId]          varchar(50)    NOT NULL,
    [PartName]        varchar(100)   NOT NULL,
    [PartDescription] varchar(MAX)   NULL,
    [PartQuantity]    int            NOT NULL CONSTRAINT [DF_Inventory_PartQuantity] DEFAULT (0),
    [PartCostUnit]    decimal(10, 2) NOT NULL,
    [PartPriceUnit]   decimal(10, 2) NOT NULL,
    [Supplier]        varchar(100)   NULL,
    CONSTRAINT [PK_Inventory] PRIMARY KEY ([PartId])
);
GO

CREATE TABLE [dbo].[Job] (
    [JobID]        VARCHAR (50)  NOT NULL,
    [CarPlate]     VARCHAR (20)  NOT NULL,
    [Preliminary]  VARCHAR (MAX) NULL,
    [PostMortem]   VARCHAR (MAX) NULL,
    [Status]       VARCHAR (50)  NOT NULL,
    [StartDate]    DATE          NOT NULL,
    [EndDate]      DATE          NULL,
    [CustomerName] VARCHAR (100) NOT NULL,
    [Cost]         BIGINT        NOT NULL,
    [Price]        BIGINT        NOT NULL,
    [Changes]      BIGINT        NOT NULL,
    CONSTRAINT [PK_Job] PRIMARY KEY ([JobID])
);
GO

-- =============================================
-- LEVEL 1: DIRECT CHILDREN
-- =============================================
CREATE TABLE [dbo].[EmployeeCompensation] (
    [EmployeeID]   varchar(50)    NOT NULL,
    [StartHour]    time           NOT NULL,
    [EndHour]      time           NOT NULL,
    [NormalRate]   decimal(10, 2) NOT NULL,
    [NormalLength] time           NOT NULL,
    [OvertimeRate] decimal(10, 2) NOT NULL,
    CONSTRAINT [PK_EmployeeCompensation] PRIMARY KEY ([EmployeeID]),
    CONSTRAINT [FK_EmployeeCompensation_Employee] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[Employee]([EmployeeID])
);
GO

CREATE TABLE [dbo].[EmployeeAttendance] (
    [EmployeeID]     varchar(50)    NOT NULL,
    [AttendanceDate] date           NOT NULL,
    [HourStart]      time           NOT NULL,
    [HourEnd]        time           NOT NULL,
    [TotalHour]      decimal(5, 2)  NOT NULL,
    [TotalPay]       decimal(10, 2) NOT NULL,
    CONSTRAINT [PK_EmployeeAttendance] PRIMARY KEY ([EmployeeID], [AttendanceDate]),
    CONSTRAINT [FK_EmployeeAttendance_Employee] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[Employee]([EmployeeID])
);
GO

CREATE TABLE [dbo].[EmployeeAuth] (
    [EmployeeID] varchar(50) NOT NULL,
    [Username]   varchar(50) NOT NULL,
    [Password]   varchar(64) NOT NULL,
    CONSTRAINT [PK_EmployeeAuth] PRIMARY KEY ([EmployeeID]),
    CONSTRAINT [UQ_EmployeeAuth_Username] UNIQUE ([Username]),
    CONSTRAINT [FK_EmployeeAuth_Employee] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[Employee]([EmployeeID])
);
GO