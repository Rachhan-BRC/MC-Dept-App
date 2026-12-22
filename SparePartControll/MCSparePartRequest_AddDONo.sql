-- Adds DO_No (OBS delivery / invoice no.) to the spare part request table.
-- Written by InvoiceForm when a DO is received, rebuilt by Transaction when a receive is deleted,
-- searched and shown in RequestForm. A request received in several deliveries keeps every DO No.,
-- separated by ', ' (e.g. CB26-101, CB26-386).
-- RUN THIS BEFORE using the new program version. Safe to run more than once.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF COL_LENGTH('dbo.MCSparePartRequest', 'DO_No') IS NULL
    ALTER TABLE dbo.MCSparePartRequest ADD DO_No NVARCHAR(255) NULL;
GO

-- Fill DO_No of the MC requests received before this column existed, from the receive transactions
UPDATE R
SET R.DO_No = D.DO_No
FROM dbo.MCSparePartRequest R
CROSS APPLY (
    SELECT STUFF((
        SELECT ', ' + T.Invoice
        FROM dbo.SparePartTrans T
        WHERE T.Dept = R.Dept AND T.Code = R.Code AND T.PO_No = R.PO_No
            AND T.Stock_In > 0 AND ISNULL(T.Invoice, '') <> ''
        GROUP BY T.Invoice
        ORDER BY MIN(T.RegDate)
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(255)'), 1, 2, '') AS DO_No
) D
WHERE R.Dept = 'MC' AND R.DO_No IS NULL AND D.DO_No IS NOT NULL;
GO
