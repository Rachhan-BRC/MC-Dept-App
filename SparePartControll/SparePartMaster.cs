namespace MachineDeptApp
{
    //MstMCSparePart can hold the same Code once per supplier (IPO, Local, ...).
    //Stock, requests and invoices are kept per Code only, so any join to the master
    //by Code must use one master row per Code, or the rows come out repeated.
    internal static class SparePartMaster
    {
        //Which master row stands for the Code: the IPO row first, then the oldest one
        public const string PreferredOrder = "CASE WHEN Supplier = 'IPO' THEN 0 ELSE 1 END, RegDate";

        //A derived table with all master columns, one row per Code of this dept.
        //Use it in place of MstMCSparePart: "... LEFT JOIN " + SparePartMaster.OnePerCode(dept) + " M ON M.Code = R.Code"
        public static string OnePerCode(string dept)
        {
            return "(SELECT * FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY Code ORDER BY " + PreferredOrder + ") AS rn " +
                "FROM MstMCSparePart WHERE Dept = '" + dept.Replace("'", "''") + "') AllSup WHERE rn = 1)";
        }
    }
}
