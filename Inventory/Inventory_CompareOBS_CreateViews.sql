/* =====================================================================
   MC Inventory compared to OBS  -  views in MCA_DB
   Servers : 192.168.1.22 and IT06-PC  (MachineDB on the same server, OBS = linked server [192.168.1.21].[Marunix])

   1. vw_GetMC_InventoryRM    : every counted row by location, converted to RM
   2. vw_GetMC_InventoryVsOBS : per RM Code, count vs MachineDB system stock by location, total vs OBS MC1

   Location  (MachineDB LocCode)  Source
   Inprocess (MC1)                tbInventory MC1 (POS / Semi / SD Document) + tbNGInprocess (NG not requested yet)
   KIT       (KIT3)               tbInventory KIT3 (POS / StockCard)
   MC SD     (WIR1)               tbSDMCStockInventory (Active)
   OBS location MC1 = MachineDB MC1 + KIT3 + WIR1

   Code that is not RM in OBS (mstitem.ItemType <> 2) is converted to RM by OBS mstbom
   (2 levels : FG -> WIP -> RM). A code with no BOM stays as it is, ConvertBy shows why.

   StockDate = last counting day (MAX RegDate of the count).
   OBS stock at StockDate  = prgstock MC1 today - OBS movements after StockDate.
   System stock at StockDate = tbSDMCAllTransaction up to the end of StockDate.
   ===================================================================== */
USE MCA_DB;
GO

CREATE OR ALTER VIEW dbo.vw_GetMC_InventoryRM AS
WITH
CntDate AS (   -- same in vw_GetMC_InventoryVsOBS
    SELECT CAST(MAX(D) AS date) AS StockDate
    FROM (SELECT MAX(RegDate) AS D FROM MachineDB.dbo.tbInventory WHERE CancelStatus = 0 AND LocCode IN ('MC1', 'KIT3')
          UNION ALL
          SELECT MAX(RegDate) FROM MachineDB.dbo.tbSDMCStockInventory WHERE Status = 'Active') T
),
Counted AS (
    SELECT 'Inprocess' AS Location, I.LocCode, I.SubLoc, I.CountingMethod AS CountType,
           CAST(I.LabelNo AS nvarchar(50)) AS LabelNo, I.ItemCode AS CountCode, CAST(I.Qty AS float) AS CountQty
    FROM MachineDB.dbo.tbInventory I
    WHERE I.LocCode = 'MC1' AND I.CancelStatus = 0

    UNION ALL   -- NG not requested yet, registered up to the counting day (LabelNo = MCSeqNo)
    SELECT 'Inprocess', 'MC1', NULL, 'NG', CAST(N.MCSeqNo AS nvarchar(50)), N.RMCode, N.Qty
    FROM MachineDB.dbo.tbNGInprocess N
    CROSS JOIN CntDate D
    WHERE N.ReqStatus = 0 AND N.Qty <> 0 AND N.RegDate < DATEADD(DAY, 1, CAST(D.StockDate AS datetime))

    UNION ALL
    SELECT 'KIT', I.LocCode, I.SubLoc, I.CountingMethod, CAST(I.LabelNo AS nvarchar(50)), I.ItemCode, CAST(I.Qty AS float)
    FROM MachineDB.dbo.tbInventory I
    WHERE I.LocCode = 'KIT3' AND I.CancelStatus = 0

    UNION ALL
    SELECT 'MC SD', 'WIR1', NULL, 'Wire', CAST(S.LabelNo AS nvarchar(50)), S.Code, S.Qty
    FROM MachineDB.dbo.tbSDMCStockInventory S
    WHERE S.Status = 'Active'
),
Item AS (      -- OBS item master (ItemType nvarchar(1) : '0' = FG, '1' = WIP, '2' = RM)
    SELECT I.ItemCode, I.ItemName, I.ItemType, T.MatTypeName
    FROM [192.168.1.21].[Marunix].dbo.mstitem I
    LEFT JOIN [192.168.1.21].[Marunix].dbo.MstMatType T ON I.MatTypeCode = T.MatTypeCode
),
Bom AS (       -- OBS BOM : usage of LowItemCode for 1 UpItemCode
    SELECT UpItemCode, LowItemCode, LowQty / NULLIF(UpQty, 0) AS Usage
    FROM [192.168.1.21].[Marunix].dbo.mstbom
    WHERE DelFlag = 0
)
SELECT D.StockDate, C.Location, C.LocCode, C.SubLoc, C.CountType, C.LabelNo,
       C.CountCode, I0.ItemName AS CountName, C.CountQty,
       COALESCE(B2.LowItemCode, B1.LowItemCode, C.CountCode) AS RMCode,
       IR.ItemName AS RMName, IR.MatTypeName AS RMType,
       C.CountQty * COALESCE(B1.Usage, 1) * COALESCE(B2.Usage, 1) AS RMQty,
       CASE WHEN IR.ItemCode IS NULL    THEN 'Not in OBS'
            WHEN IR.ItemType <> '2'     THEN 'Not RM (no BOM)'
            WHEN B1.UpItemCode IS NULL  THEN 'RM'
            WHEN B2.UpItemCode IS NULL  THEN 'BOM'
            ELSE 'BOM 2 levels' END AS ConvertBy
FROM Counted C
CROSS JOIN CntDate D
LEFT JOIN Item I0 ON I0.ItemCode = C.CountCode
LEFT JOIN Bom  B1 ON B1.UpItemCode = C.CountCode   AND (I0.ItemType IS NULL OR I0.ItemType <> '2')   -- not RM -> BOM level 1
LEFT JOIN Item I1 ON I1.ItemCode = B1.LowItemCode
LEFT JOIN Bom  B2 ON B2.UpItemCode = B1.LowItemCode AND (I1.ItemType IS NULL OR I1.ItemType <> '2')  -- still not RM -> BOM level 2
LEFT JOIN Item IR ON IR.ItemCode = COALESCE(B2.LowItemCode, B1.LowItemCode, C.CountCode);
GO

CREATE OR ALTER VIEW dbo.vw_GetMC_InventoryVsOBS AS
WITH
CntDate AS (   -- same in vw_GetMC_InventoryRM
    SELECT CAST(MAX(D) AS date) AS StockDate
    FROM (SELECT MAX(RegDate) AS D FROM MachineDB.dbo.tbInventory WHERE CancelStatus = 0 AND LocCode IN ('MC1', 'KIT3')
          UNION ALL
          SELECT MAX(RegDate) FROM MachineDB.dbo.tbSDMCStockInventory WHERE Status = 'Active') T
),
StockEnd AS (
    SELECT StockDate, DATEADD(DAY, 1, CAST(StockDate AS datetime)) AS EndTime FROM CntDate
),
Cnt AS (       -- count by location, in RM
    SELECT RMCode AS Code,
           SUM(CASE WHEN Location = 'Inprocess' AND CountType = 'POS'         THEN RMQty ELSE 0 END) AS InprocessPOS,
           SUM(CASE WHEN Location = 'Inprocess' AND CountType = 'Semi'        THEN RMQty ELSE 0 END) AS InprocessSemi,
           SUM(CASE WHEN Location = 'Inprocess' AND CountType = 'SD Document' THEN RMQty ELSE 0 END) AS InprocessSD,
           SUM(CASE WHEN Location = 'Inprocess' AND CountType = 'NG'          THEN RMQty ELSE 0 END) AS InprocessNG,
           SUM(CASE WHEN Location = 'Inprocess' THEN RMQty ELSE 0 END) AS InprocessCount,
           SUM(CASE WHEN Location = 'KIT'       THEN RMQty ELSE 0 END) AS KITCount,
           SUM(CASE WHEN Location = 'MC SD'     THEN RMQty ELSE 0 END) AS MCSDCount
    FROM dbo.vw_GetMC_InventoryRM
    GROUP BY RMCode
),
Sys AS (       -- MachineDB system stock by location at the end of StockDate
    SELECT T.Code,
           SUM(CASE WHEN T.LocCode = 'MC1'  THEN T.StockValue ELSE 0 END) AS SysMC1,
           SUM(CASE WHEN T.LocCode = 'KIT3' THEN T.StockValue ELSE 0 END) AS SysKIT3,
           SUM(CASE WHEN T.LocCode = 'WIR1' THEN T.StockValue ELSE 0 END) AS SysWIR1
    FROM MachineDB.dbo.tbSDMCAllTransaction T
    CROSS JOIN StockEnd E
    WHERE T.CancelStatus = 0 AND T.LocCode IN ('MC1', 'KIT3', 'WIR1')
      AND T.RegDate >= '2023-11-01' AND T.RegDate < E.EndTime
    GROUP BY T.Code
),
Item AS (
    SELECT I.ItemCode, I.ItemName, I.ItemType, T.MatTypeName
    FROM [192.168.1.21].[Marunix].dbo.mstitem I
    LEFT JOIN [192.168.1.21].[Marunix].dbo.MstMatType T ON I.MatTypeCode = T.MatTypeCode
),
OBSNow AS (
    SELECT ItemCode, SUM(Quantity) AS Qty
    FROM [192.168.1.21].[Marunix].dbo.prgstock
    WHERE TypeCode = 1 AND LocCode = 'MC1'
    GROUP BY ItemCode
),
OBSAfter AS (  -- OBS movements after StockDate (RealValueQty : + receive / - issue)
    SELECT A.ItemCode, A.Qty      -- CROSS APPLY : the date filter is sent to OBS, not 1.3M rows pulled back
    FROM StockEnd E
    CROSS APPLY (SELECT ItemCode, SUM(RealValueQty) AS Qty
                 FROM [192.168.1.21].[Marunix].dbo.prgalltransaction
                 WHERE TypeCode = 1 AND LocCode = 'MC1' AND TransactionDate >= E.EndTime
                 GROUP BY ItemCode) A
),
OBS AS (       -- OBS MC1 at the end of StockDate, RM only (OBS MC1 also has a row with empty ItemCode)
    SELECT X.Code, X.Qty
    FROM (SELECT COALESCE(N.ItemCode, A.ItemCode) AS Code, ISNULL(N.Qty, 0) - ISNULL(A.Qty, 0) AS Qty
          FROM OBSNow N
          FULL JOIN OBSAfter A ON N.ItemCode = A.ItemCode) X
    INNER JOIN Item I ON X.Code = I.ItemCode AND I.ItemType = '2'
),
AllCode AS (
    SELECT Code FROM Cnt UNION SELECT Code FROM Sys UNION SELECT Code FROM OBS
),
R AS (
    SELECT E.StockDate, C.Code, I.ItemName AS RMName, I.MatTypeName AS RMType,
           CAST(ROUND(ISNULL(N.InprocessPOS, 0), 2)   AS decimal(18, 2)) AS InprocessPOS,
           CAST(ROUND(ISNULL(N.InprocessSemi, 0), 2)  AS decimal(18, 2)) AS InprocessSemi,
           CAST(ROUND(ISNULL(N.InprocessSD, 0), 2)    AS decimal(18, 2)) AS InprocessSD,
           CAST(ROUND(ISNULL(N.InprocessNG, 0), 2)    AS decimal(18, 2)) AS InprocessNG,
           CAST(ROUND(ISNULL(N.InprocessCount, 0), 2) AS decimal(18, 2)) AS InprocessCount,
           CAST(ROUND(ISNULL(N.KITCount, 0), 2)       AS decimal(18, 2)) AS KITCount,
           CAST(ROUND(ISNULL(N.MCSDCount, 0), 2)      AS decimal(18, 2)) AS MCSDCount,
           CAST(ROUND(ISNULL(Y.SysMC1, 0), 2)         AS decimal(18, 2)) AS SysMC1,
           CAST(ROUND(ISNULL(Y.SysKIT3, 0), 2)        AS decimal(18, 2)) AS SysKIT3,
           CAST(ROUND(ISNULL(Y.SysWIR1, 0), 2)        AS decimal(18, 2)) AS SysWIR1,
           CAST(ROUND(ISNULL(O.Qty, 0), 2)            AS decimal(18, 2)) AS OBSStock
    FROM AllCode C
    CROSS JOIN StockEnd E
    LEFT JOIN Cnt  N ON C.Code = N.Code
    LEFT JOIN Sys  Y ON C.Code = Y.Code
    LEFT JOIN OBS  O ON C.Code = O.Code
    LEFT JOIN Item I ON C.Code = I.ItemCode
),
R2 AS (
    SELECT *,
           CAST(InprocessCount + KITCount + MCSDCount AS decimal(18, 2)) AS TotalCount,
           CAST(SysMC1 + SysKIT3 + SysWIR1 AS decimal(18, 2))            AS SysTotal
    FROM R
)
SELECT StockDate, Code, RMName, RMType,
       -- Inprocess (MC1)
       InprocessPOS, InprocessSemi, InprocessSD, InprocessNG, InprocessCount,
       SysMC1,  CAST(InprocessCount - SysMC1 AS decimal(18, 2)) AS DiffInprocess,
       -- KIT (KIT3)
       KITCount,  SysKIT3, CAST(KITCount - SysKIT3 AS decimal(18, 2))  AS DiffKIT,
       -- MC SD (WIR1)
       MCSDCount, SysWIR1, CAST(MCSDCount - SysWIR1 AS decimal(18, 2)) AS DiffMCSD,
       -- Total vs OBS MC1
       TotalCount, SysTotal, OBSStock,
       CAST(TotalCount - OBSStock AS decimal(18, 2)) AS DiffCountVsOBS,
       CAST(SysTotal - OBSStock AS decimal(18, 2))   AS DiffSystemVsOBS,
       CASE WHEN TotalCount = OBSStock THEN 'Matching'
            WHEN TotalCount > OBSStock THEN 'Over'
            ELSE 'Minus' END AS Result
FROM R2
WHERE TotalCount <> 0 OR SysTotal <> 0 OR OBSStock <> 0;
GO

/* Example
SELECT * FROM MCA_DB.dbo.vw_GetMC_InventoryVsOBS WHERE Result <> 'Matching' ORDER BY ABS(DiffCountVsOBS) DESC;
SELECT * FROM MCA_DB.dbo.vw_GetMC_InventoryRM WHERE RMCode = '3048' ORDER BY Location, CountType, LabelNo;
SELECT * FROM MCA_DB.dbo.vw_GetMC_InventoryRM WHERE ConvertBy NOT IN ('RM', 'BOM');   -- codes that could not become RM
*/
