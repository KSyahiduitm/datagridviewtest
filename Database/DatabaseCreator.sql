-- =============================================
-- LEVEL 0: ROOT TABLES
-- =============================================
CREATE TABLE [dbo].[Supplier] (
    [SupplierID]      varchar(50)  NOT NULL,
    [SupplierName]    varchar(100) NOT NULL,
    [SupplierPhoneNo] varchar(25)  NULL,
    CONSTRAINT [PK_Supplier] PRIMARY KEY ([SupplierID])
);
GO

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

CREATE TABLE [dbo].[Customer] (
    [CustomerID]      varchar(50)  NOT NULL,
    [CustomerName]    varchar(100) NOT NULL,
    [CustomerAddress] varchar(255) NULL,
    [CustomerDOB]     date         NULL,
    [CustomerEmail]   varchar(100) NULL,
    CONSTRAINT [PK_Customer] PRIMARY KEY ([CustomerID])
);
GO

CREATE TABLE [dbo].[AccountLedger] (
    [AccountCode] varchar(50)  NOT NULL,
    [AccountName] varchar(100) NOT NULL,
    CONSTRAINT [PK_AccountLedger] PRIMARY KEY ([AccountCode])
);
GO

-- =============================================
-- LEVEL 1: DIRECT CHILDREN
-- =============================================

CREATE TABLE [dbo].[Inventory] (
    [PartID]          varchar(50)    NOT NULL,
    [SupplierID]      varchar(50)    NULL,
    [PartName]        varchar(100)   NOT NULL,
    [PartDescription] varchar(MAX)   NULL,
    [PartQuantity]    int            NOT NULL CONSTRAINT [DF_Inventory_PartQuantity] DEFAULT (0),
    [PartCostUnit]    decimal(10, 2) NOT NULL,
    [PartPriceUnit]   decimal(10, 2) NOT NULL,
    CONSTRAINT [PK_Inventory] PRIMARY KEY ([PartId]),
    CONSTRAINT [FK_Inventory_Supplier] FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[Supplier]([SupplierID])
);
GO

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

CREATE TABLE [dbo].[Car] (
    [CarID]             varchar(50)  NOT NULL,
    [OwnerID]           varchar(50)  NOT NULL,
    [CarPlateNo]        varchar(20)  NOT NULL,
    [CarBrand]          varchar(50)  NOT NULL,
    [CarModel]          varchar(50)  NOT NULL,
    [InsurancePolicyNo] varchar(50)  NULL,
    [InsuranceProvider] varchar(100) NULL,
    CONSTRAINT [PK_Car] PRIMARY KEY ([CarID]),
    CONSTRAINT [FK_Car_Customer] FOREIGN KEY ([OwnerID]) REFERENCES [dbo].[Customer]([CustomerID])
);
GO

CREATE TABLE [dbo].[AccountEntry] (
    [Folio]       varchar(50)    NOT NULL,
    [AccountCode] varchar(50)    NOT NULL,
    [Particular]  varchar(255)   NOT NULL,
    [Sides]       varchar(10)    NOT NULL,
    [Amount]      decimal(10, 2) NOT NULL,
    [EntryDate]        date           NOT NULL,
    CONSTRAINT [PK_AccountEntry] PRIMARY KEY ([Folio]),
    CONSTRAINT [FK_AccountEntry_AccountLedger] FOREIGN KEY ([AccountCode]) REFERENCES [dbo].[AccountLedger]([AccountCode])
);
GO

-- =============================================
-- LEVEL 2
-- =============================================
CREATE TABLE [dbo].[Job] (
    [JobID]       VARCHAR (50)  NOT NULL,
    [CarID]       VARCHAR (50)  NOT NULL,
    [Preliminary] VARCHAR (MAX) NULL,
    [PostMortem]  VARCHAR (MAX) NULL,
    [Status]      VARCHAR (50)  NOT NULL,
    [StartDate]   DATE          NOT NULL,
    [EndDate]     DATE          NULL,
    CONSTRAINT [PK_Job] PRIMARY KEY ([JobID]),
    CONSTRAINT [FK_Job_Car] FOREIGN KEY ([CarID]) REFERENCES [dbo].[Car]([CarID])
);
GO

-- =============================================
-- LEVEL 3
-- =============================================
CREATE TABLE [dbo].[MechanicJob] (
    [MechanicID] varchar(50) NOT NULL,
    [JobID]      varchar(50) NOT NULL,
    CONSTRAINT [PK_MechanicJob] PRIMARY KEY ([MechanicID], [JobID]),
    CONSTRAINT [FK_MechanicJob_Employee] FOREIGN KEY ([MechanicID]) REFERENCES [dbo].[Employee]([EmployeeID]),
    CONSTRAINT [FK_MechanicJob_Job] FOREIGN KEY ([JobID]) REFERENCES [dbo].[Job]([JobID])
);
GO

CREATE TABLE [dbo].[JobBilling] (
    [BillingCode] varchar(50) NOT NULL,
    [JobID]       varchar(50) NOT NULL,
    CONSTRAINT [PK_JobBilling] PRIMARY KEY ([BillingCode]),
    CONSTRAINT [FK_JobBilling_Job] FOREIGN KEY ([JobID]) REFERENCES [dbo].[Job]([JobID])
);
GO

-- =============================================
-- LEVEL 4: LEAF TABLES
-- =============================================
CREATE TABLE [dbo].[PartEntry] (
    [PartID]       varchar(50)    NOT NULL,
    [BillingCode]  varchar(50)    NOT NULL,
    [QuantityUsed] int            NOT NULL,
    [Cost]         decimal(10, 2) NOT NULL,
    CONSTRAINT [PK_PartEntry] PRIMARY KEY ([PartID], [BillingCode]),
    CONSTRAINT [FK_PartEntry_Inventory] FOREIGN KEY ([PartID]) REFERENCES [dbo].[Inventory]([PartId]),
    CONSTRAINT [FK_PartEntry_JobBilling] FOREIGN KEY ([BillingCode]) REFERENCES [dbo].[JobBilling]([BillingCode])
);
GO

CREATE TABLE [dbo].[ServiceEntry] (
    [Folio]       varchar(50)    NOT NULL,
    [BillingCode] varchar(50)    NOT NULL,
    [Particular]  varchar(255)   NOT NULL,
    [Cost]        decimal(10, 2) NOT NULL,
    CONSTRAINT [PK_ServiceEntry] PRIMARY KEY ([Folio]),
    CONSTRAINT [FK_ServiceEntry_JobBilling] FOREIGN KEY ([BillingCode]) REFERENCES [dbo].[JobBilling]([BillingCode])
);
GO