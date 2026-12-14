/*
  MachineDB.dbo.tbMCNMInventory : the MC stock count of OBS location MCNM (MC None Movement)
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

  Database : MachineDB, the database of the MC app (SystemSetting.ini : IT06-PC for test, 192.168.1.22 for the real one),
  so the SQL login of the app reads / writes it like every other MachineDB table.
  The table was first made in MCDeptDB.dbo.tbMCNMInventory : when that one is there, its rows are copied here with their ID
  (= the Label No printed on the labels) and the next label goes on after the last one. The old table is left as it is
  (to remove it : the end of the script). Give the PCs the new MC app right after : the old one still writes to MCDeptDB.
  Run it as a sysadmin (SSMS). It can be run again safely : nothing is created or copied twice.
*/

USE MachineDB;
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

-- The rows of the old table MCDeptDB.dbo.tbMCNMInventory that are not here yet, with their ID.
-- In EXEC : a server without MCDeptDB must not stop the script.
IF OBJECT_ID(N'MCDeptDB.dbo.tbMCNMInventory', 'U') IS NOT NULL
BEGIN
    DECLARE @Copied int, @Clash int;
    EXEC sp_executesql N'
        SET XACT_ABORT ON;
        BEGIN TRAN;
        SET IDENTITY_INSERT dbo.tbMCNMInventory ON;
        INSERT INTO dbo.tbMCNMInventory (ID, Code, Name, Maker, Type, Unit, Summary, Qty, Remark, Status, RegBy, RegDate, UpdateBy, UpdateDate)
        SELECT O.ID, O.Code, O.Name, O.Maker, O.Type, O.Unit, O.Summary, O.Qty, O.Remark, O.Status, O.RegBy, O.RegDate, O.UpdateBy, O.UpdateDate
        FROM MCDeptDB.dbo.tbMCNMInventory O
        WHERE NOT EXISTS (SELECT 1 FROM dbo.tbMCNMInventory N WHERE N.ID = O.ID);
        SET @Copied = @@ROWCOUNT;
        SET IDENTITY_INSERT dbo.tbMCNMInventory OFF;
        COMMIT;
        -- the same Label No here and there but not the same label : saved in the old table by an old MC app after the move
        SELECT @Clash = COUNT(*)
        FROM MCDeptDB.dbo.tbMCNMInventory O
        JOIN dbo.tbMCNMInventory N ON N.ID = O.ID
        WHERE N.Code <> O.Code OR N.RegDate <> O.RegDate;',
        N'@Copied int OUTPUT, @Clash int OUTPUT', @Copied = @Copied OUTPUT, @Clash = @Clash OUTPUT;
    PRINT N'MCDeptDB.dbo.tbMCNMInventory -> MachineDB.dbo.tbMCNMInventory : ' + CAST(@Copied AS nvarchar(10)) + N' row(s) copied';
    IF @Clash > 0
        PRINT N'CHECK : ' + CAST(@Clash AS nvarchar(10)) + N' label(s) of MCDeptDB have a Label No already used here by another label : not copied';
END
GO

-- Check : the columns of the table, and its rows
SELECT c.name, TYPE_NAME(c.user_type_id) AS data_type, c.max_length, c.precision, c.scale, c.is_nullable
FROM sys.columns c
WHERE c.object_id = OBJECT_ID('dbo.tbMCNMInventory')
ORDER BY c.column_id;

SELECT COUNT(*) AS Labels, SUM(CASE WHEN Status = N'Active' THEN 1 ELSE 0 END) AS Active, MAX(ID) AS LastLabelNo,
       IDENT_CURRENT('dbo.tbMCNMInventory') AS IdentityNow
FROM dbo.tbMCNMInventory;
GO

/* When the new MC app runs on every PC and the rows above are right, the old table can go
   (MCDeptDB was made only for it : drop the database too if nothing else is in it) :
DROP TABLE MCDeptDB.dbo.tbMCNMInventory;
DROP DATABASE MCDeptDB;
*/
