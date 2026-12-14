/* =====================================================================
   MCNM Inventory compared to OBS  -  view in MCA_DB
   = the "ទិន្នន័យសរុប (Combine Data)" tab and the 4 tiles of the MCNM Inventory Report
     (Inventory\MCNM\MCNMInventoryReportForm), made like vw_GetRM_RM1InventoryVsOBS (the RM warehouse report)
   Servers : 192.168.1.22 and IT06-PC  (MachineDB and PEDeptDB on the same server, OBS = linked server [192.168.1.21].[Marunix])
   Run it in SSMS as the login PPN : the linked server to OBS is mapped for PPN only.

   vw_GetMC_MCNMInventoryVsOBS : one row per material code that was counted (an Active label) or that OBS has in MCNM
     ItemCode, ItemName, Maker   the newest Active label of the code, else OBS (mstitem)
     RMType                      PEDeptDB.dbo.tbRawMaterial.Type, else the type of the label, else OBS (MstMatType)
     Unit                        the label, else OBS
     Labels                      how many Active labels the code has (0 : not counted)
     InventoryQty                the Active labels added up (MachineDB.dbo.tbMCNMInventory) ; NULL : not counted
     OBS_StockQty                OBS stock of location MCNM (MC None Movement) now : prgstock TypeCode 1
                                 minus the transactions dated after today, lots / boxes still above 0 ; NULL : none in OBS
     GAP                         InventoryQty - OBS_StockQty (an empty one counts as 0)
     Result                      Matching (GAP = 0) / Over (GAP > 0) / Minus (GAP < 0), the tiles of the report

   As in the report there is no date range : every Active label counts, deleted labels are left out.
   The labels themselves (the "ទិន្នន័យឡាប៊ែល (Label Data)" tab) are the rows of MachineDB.dbo.tbMCNMInventory.
   It can be run again safely (CREATE OR ALTER). Run MCNMInventory_CreateTable.sql first : the view reads its table.
   ===================================================================== */
USE MCA_DB;
GO

CREATE OR ALTER VIEW dbo.vw_GetMC_MCNMInventoryVsOBS AS
WITH
Lbl AS (       -- Active labels, the newest of each code first (the report keeps its name / maker / type)
    SELECT UPPER(LTRIM(RTRIM(L.Code))) AS ItemKey, LTRIM(RTRIM(L.Code)) AS Code,
           L.Name, L.Maker, L.Type, L.Unit, L.Qty,
           ROW_NUMBER() OVER (PARTITION BY UPPER(LTRIM(RTRIM(L.Code))) ORDER BY L.RegDate DESC, L.ID DESC) AS Newest
    FROM MachineDB.dbo.tbMCNMInventory L
    WHERE L.Status = N'Active'
),
Cnt AS (       -- count by code
    SELECT ItemKey, COUNT(*) AS Labels, SUM(Qty) AS Qty,
           MAX(CASE WHEN Newest = 1 THEN Code  END) AS Code,
           MAX(CASE WHEN Newest = 1 THEN Name  END) AS Name,
           MAX(CASE WHEN Newest = 1 THEN Maker END) AS Maker,
           MAX(CASE WHEN Newest = 1 THEN Type  END) AS Type,
           MAX(CASE WHEN Newest = 1 THEN Unit  END) AS Unit
    FROM Lbl
    GROUP BY ItemKey
),
ObsLot AS (    -- OBS stock of MCNM now, one OPENQUERY : the filter on the location runs on OBS
    SELECT ItemCode, StockQty, ItemName, Maker, MatType, Unit
    FROM OPENQUERY([192.168.1.21], '
        SELECT s.ItemCode, SUM(s.Quantity - ISNULL(t.Qty, 0)) AS StockQty,
               MAX(ISNULL(i.ItemName, N'''')) AS ItemName, MAX(ISNULL(i.Resv1, N'''')) AS Maker,
               MAX(ISNULL(mt.MatTypeName, N'''')) AS MatType, MAX(ISNULL(i.UnitCode, N'''')) AS Unit
        FROM Marunix.dbo.prgstock s
        LEFT JOIN (SELECT LocCode, ItemCode, LotNo, BoxNO, SUM(RealValueQty) AS Qty
                   FROM Marunix.dbo.prgalltransaction
                   WHERE TypeCode = N''1'' AND LocCode = N''MCNM''
                     AND TransactionDate >= DATEADD(DAY, 1, CAST(CAST(GETDATE() AS date) AS datetime))
                   GROUP BY LocCode, ItemCode, LotNo, BoxNO) t
               ON t.LocCode = s.LocCode AND t.ItemCode = s.ItemCode AND t.LotNo = s.LotNo AND t.BoxNO = s.BoxNO
        LEFT JOIN Marunix.dbo.mstitem i ON i.ItemCode = s.ItemCode AND i.TypeCode = s.TypeCode
        LEFT JOIN Marunix.dbo.MstMatType mt ON mt.MatTypeCode = i.MatTypeCode
        WHERE s.TypeCode = N''1'' AND s.LocCode = N''MCNM'' AND s.Quantity - ISNULL(t.Qty, 0) > 0
        GROUP BY s.ItemCode')
),
OBS AS (       -- the same code written with other spaces / case is one code
    SELECT UPPER(LTRIM(RTRIM(ItemCode))) AS ItemKey, MAX(LTRIM(RTRIM(ItemCode))) AS Code,
           SUM(StockQty) AS Qty, MAX(ItemName) AS Name, MAX(Maker) AS Maker, MAX(MatType) AS Type, MAX(Unit) AS Unit
    FROM ObsLot
    GROUP BY UPPER(LTRIM(RTRIM(ItemCode)))
),
PE AS (        -- RM type of the PE department, as the RM warehouse report
    SELECT UPPER(LTRIM(RTRIM(Code))) AS ItemKey, MAX(LTRIM(RTRIM(Type))) AS RMType
    FROM PEDeptDB.dbo.tbRawMaterial
    WHERE LTRIM(RTRIM(ISNULL(Code, N''))) <> N'' AND LTRIM(RTRIM(ISNULL(Type, N''))) <> N''
    GROUP BY UPPER(LTRIM(RTRIM(Code)))
),
AllKey AS (
    SELECT ItemKey FROM Cnt UNION SELECT ItemKey FROM OBS
),
R AS (
    SELECT COALESCE(C.Code, O.Code)                                     AS ItemCode,
           COALESCE(NULLIF(C.Name, N''), O.Name, N'')                   AS ItemName,
           COALESCE(NULLIF(C.Maker, N''), O.Maker, N'')                 AS Maker,
           COALESCE(P.RMType, NULLIF(C.Type, N''), O.Type, N'')         AS RMType,
           COALESCE(NULLIF(C.Unit, N''), O.Unit, N'')                   AS Unit,
           ISNULL(C.Labels, 0)                                          AS Labels,
           CAST(C.Qty AS decimal(18, 2))                                AS InventoryQty,
           CAST(ROUND(O.Qty, 2) AS decimal(18, 2))                      AS OBS_StockQty
    FROM AllKey K
    LEFT JOIN Cnt C ON C.ItemKey = K.ItemKey
    LEFT JOIN OBS O ON O.ItemKey = K.ItemKey
    LEFT JOIN PE  P ON P.ItemKey = K.ItemKey
)
SELECT ItemCode, ItemName, Maker, RMType, Unit, Labels, InventoryQty, OBS_StockQty,
       CAST(ISNULL(InventoryQty, 0) - ISNULL(OBS_StockQty, 0) AS decimal(18, 2)) AS GAP,
       CASE WHEN ISNULL(InventoryQty, 0) = ISNULL(OBS_StockQty, 0) THEN 'Matching'
            WHEN ISNULL(InventoryQty, 0) > ISNULL(OBS_StockQty, 0) THEN 'Over'
            ELSE 'Minus' END AS Result
FROM R;
GO

/* Example
-- the Combine Data tab (same order)
SELECT * FROM MCA_DB.dbo.vw_GetMC_MCNMInventoryVsOBS ORDER BY ItemCode;
-- the materials that do not match, biggest gap first
SELECT * FROM MCA_DB.dbo.vw_GetMC_MCNMInventoryVsOBS WHERE Result <> 'Matching' ORDER BY ABS(GAP) DESC;
-- the 4 tiles : Total RM / Matching / Over / Minus
SELECT COUNT(*) AS TotalRM,
       SUM(CASE WHEN Labels > 0          THEN 1 ELSE 0 END) AS Counted,
       SUM(CASE WHEN Result = 'Matching' THEN 1 ELSE 0 END) AS Matching,
       SUM(CASE WHEN Result = 'Over'     THEN 1 ELSE 0 END) AS [Over],
       SUM(CASE WHEN Result = 'Minus'    THEN 1 ELSE 0 END) AS Minus
FROM MCA_DB.dbo.vw_GetMC_MCNMInventoryVsOBS;
*/
