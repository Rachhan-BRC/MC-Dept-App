-- Adds Description to the spare part master (shown in MstSparePart, edited in RegUpdateForm,
-- printed in the Description column of the Spare Part Purchase Request sheet)
IF COL_LENGTH('dbo.MstMCSparePart', 'Description') IS NULL
    ALTER TABLE dbo.MstMCSparePart ADD Description NVARCHAR(255) NULL;
