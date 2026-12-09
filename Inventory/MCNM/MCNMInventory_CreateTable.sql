/*
  MCDeptDB.dbo.tbMCNMInventory : the MC stock count of OBS location MCNM (MC None Movement)
  Menu រាប់ស្តុក > MCNM Inventory (forms in Inventory\MCNM, cloned from the QC app's Inventory / tbQCInventory) :
    បញ្ចូលរាប់ស្តុក (MCNM)         (MCNMInventoryInputForm)    : scan / type a material code, type the count, Save (one row = one counted label)
    កែប្រែ/លុបរាប់ស្តុក (MCNM)     (MCNMInventoryScanEditForm) : scan a label to change or delete it
    ទិន្នន័យរាប់ស្តុក (MCNM)        (MCNMInventoryListForm)     : search, reprint the label, Export Excel
    របាយការណ៍រាប់ស្តុក (MCNM)      (MCNMInventoryReportForm)   : totals per material vs the OBS stock of MCNM, Export Excel

  Columns :
    ID          int identity    the row number, also the Label No printed on the label (NM001, its barcode NM001/<code>)
    Code        nvarchar(50)    the material code (Marunix mstitem.ItemCode)
    Name        nvarchar(200)   copied from OBS when the label is saved : mstitem.ItemName
    Maker       nvarchar(100)   copied from OBS : mstitem.Resv1 (JST, AMP ...)
    Type        nvarchar(100)   copied from OBS : MstMatType.MatTypeName (Terminal, Wire, Connector, Other)
    Unit        nvarchar(10)    copied from OBS : mstitem.UnitCode (PCS, M)
    Summary     nvarchar(500)   how the count was made, as typed : 4804+25000, 12*500+36 ...
    Qty         decimal(18,2)   the result of Summary (a wire is counted in metres, so it can have decimals)
    Remark      nvarchar(500)   optional
    Status      nvarchar(20)    Active, or Deleted : Delete only marks the row, so a deleted label can still be found
    RegBy / RegDate             who counted it and when (RegDate is the count date of the reports)
    UpdateBy / UpdateDate       the last change (Edit or Delete)

  Database : MCDeptDB, created here when it does not exist yet, on the SQL server of the MC app (SystemSetting.ini :
  IT06-PC for test, 192.168.1.22 for the real one). The app connects to MachineDB and reads the table with its 3-part name,
  so MCDeptDB must be on the same server as MachineDB.
  Run it as a sysadmin (SSMS). It can be run again safely : nothing is created twice.
*/

IF DB_ID(N'MCDeptDB') IS NULL
    CREATE DATABASE MCDeptDB;
GO

USE MCDeptDB;
GO

IF OBJECT_ID('dbo.tbMCNMInventory', 'U') IS NULL
    CREATE TABLE dbo.tbMCNMInventory
    (
        ID          int IDENTITY(1,1) NOT NULL,
        Code        nvarchar(50)   NOT NULL,
        Name        nvarchar(200)  NOT NULL CONSTRAINT DF_tbMCNMInventory_Name    DEFAULT (N''),
        Maker       nvarchar(100)  NOT NULL CONSTRAINT DF_tbMCNMInventory_Maker   DEFAULT (N''),
        Type        nvarchar(100)  NOT NULL CONSTRAINT DF_tbMCNMInventory_Type    DEFAULT (N''),
        Unit        nvarchar(10)   NOT NULL CONSTRAINT DF_tbMCNMInventory_Unit    DEFAULT (N''),
        Summary     nvarchar(500)  NOT NULL CONSTRAINT DF_tbMCNMInventory_Summary DEFAULT (N''),
        Qty         decimal(18,2)  NOT NULL,
        Remark      nvarchar(500)  NOT NULL CONSTRAINT DF_tbMCNMInventory_Remark  DEFAULT (N''),
        Status      nvarchar(20)   NOT NULL CONSTRAINT DF_tbMCNMInventory_Status  DEFAULT (N'Active'),
        RegBy       nvarchar(100)  NOT NULL,
        RegDate     datetime       NOT NULL,
        UpdateBy    nvarchar(100)  NOT NULL,
        UpdateDate  datetime       NOT NULL,
        CONSTRAINT PK_tbMCNMInventory PRIMARY KEY (ID),
        CONSTRAINT CK_tbMCNMInventory_Status CHECK (Status IN (N'Active', N'Deleted')),
        CONSTRAINT CK_tbMCNMInventory_Qty CHECK (Qty >= 0)
    );
GO

-- The forms read the rows of some days (RegDate), the changes of some days (UpdateDate) and look for a code
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_tbMCNMInventory_RegDate' AND object_id = OBJECT_ID('dbo.tbMCNMInventory'))
    CREATE INDEX IX_tbMCNMInventory_RegDate ON dbo.tbMCNMInventory (RegDate);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_tbMCNMInventory_UpdateDate' AND object_id = OBJECT_ID('dbo.tbMCNMInventory'))
    CREATE INDEX IX_tbMCNMInventory_UpdateDate ON dbo.tbMCNMInventory (UpdateDate);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_tbMCNMInventory_Code' AND object_id = OBJECT_ID('dbo.tbMCNMInventory'))
    CREATE INDEX IX_tbMCNMInventory_Code ON dbo.tbMCNMInventory (Code);
GO

-- The SQL login of the MC app must read / write the table : BRC (192.168.1.22) or PPN (IT06-PC).
-- A sysadmin login needs nothing; any other of these logins on this server gets a user in MCDeptDB with read / write.
DECLARE @Login sysname, @Sql nvarchar(max);
DECLARE AppLogins CURSOR LOCAL FAST_FORWARD FOR
    SELECT sp.name
    FROM sys.server_principals sp
    WHERE sp.name IN (N'BRC', N'PPN') AND sp.type = 'S' AND IS_SRVROLEMEMBER('sysadmin', sp.name) = 0;
OPEN AppLogins;
FETCH NEXT FROM AppLogins INTO @Login;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.database_principals dp JOIN sys.server_principals sp ON sp.sid = dp.sid WHERE sp.name = @Login)
    BEGIN
        SET @Sql = N'CREATE USER ' + QUOTENAME(@Login) + N' FOR LOGIN ' + QUOTENAME(@Login) + N';';
        EXEC (@Sql);
    END
    SELECT @Sql = N'ALTER ROLE db_datareader ADD MEMBER ' + QUOTENAME(dp.name) + N'; ALTER ROLE db_datawriter ADD MEMBER ' + QUOTENAME(dp.name) + N';'
    FROM sys.database_principals dp JOIN sys.server_principals sp ON sp.sid = dp.sid
    WHERE sp.name = @Login;
    EXEC (@Sql);
    PRINT N'MCDeptDB : read / write for login ' + @Login;
    FETCH NEXT FROM AppLogins INTO @Login;
END
CLOSE AppLogins;
DEALLOCATE AppLogins;
GO

-- Check : the columns of the table
SELECT c.name, TYPE_NAME(c.user_type_id) AS data_type, c.max_length, c.precision, c.scale, c.is_nullable
FROM sys.columns c
WHERE c.object_id = OBJECT_ID('dbo.tbMCNMInventory')
ORDER BY c.column_id;
