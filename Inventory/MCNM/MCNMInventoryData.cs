using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace MachineDeptApp.Inventory.MCNM
{
    //The MC stock count of OBS location MCNM (MC None Movement), menu រាប់ស្តុក > MCNM Inventory (cloned from the QC app's Inventory).
    //One row per counted label in MCDeptDB.dbo.tbMCNMInventory (script Inventory\MCNM\MCNMInventory_CreateTable.sql).
    //The app connects to MachineDB (SystemSetting.ini); MCDeptDB is on the same SQL server, so the table is read with its 3-part name.
    //The Name / Maker / Type / Unit of a material code come from the item master of OBS (Marunix mstitem), the same source
    //as the RM warehouse count (RawMaterialWHDB.tbInventoryData), and are copied into the row when it is saved.
    internal class MCNMInventoryData
    {
        const int SqlNoSuchObject = 208;                //Invalid object name (the table / MCDeptDB was not created yet)
        const int SqlNoDatabaseAccess = 916;            //the login has no user in MCDeptDB
        const int ObsTimeoutSeconds = 5;                //OBS is another server : don't freeze the form for 15 s when it is off

        //Not a const only so that a test can point it at another table
        internal static string TableName = "MCDeptDB.dbo.tbMCNMInventory";

        public const string StatusActive = "Active";
        public const string StatusDeleted = "Deleted";

        //What Update / Delete did
        public enum ChangeResult
        {
            Done,               //changed / deleted
            NotFound,           //the label is not there any more, or it was already deleted (another user)
            Failed              //database error : see Error
        }

        //One material of the OBS item master
        public class MaterialInfo
        {
            public string Code = "";
            public string Name = "";
            public string Maker = "";
            public string Type = "";
            public string Unit = "";
        }

        //The OBS stock of one material in one location (LoadObsStock)
        public class StockInfo : MaterialInfo
        {
            public decimal Qty;
        }

        //The OBS location the Report compares the count with : MCNM = MC None Movement (OBS mstlocation.LocName)
        public const string CompareLocation = "MCNM";
        public const string CompareLocationName = "MC None Movement";

        //The Label No printed on a label (Template\MCNMInventoryTemplate.xlsx) : NM and the ID with at least 3 digits (NM001, NM015, NM1234)
        public const string LabelPrefix = "NM";

        public static string LabelText(object ID)
        {
            return LabelPrefix + Convert.ToInt32(ID, CultureInfo.InvariantCulture).ToString("000", CultureInfo.InvariantCulture);
        }

        //The barcode of a label, as the template makes it : NM015/0324 = Label No / material code. A scan reads the Label No from it.
        //No OBS code starts with NM (checked 2026-12-09; some start with MC, so MC can't be the prefix),
        //so the code box of the input form knows a label from a material.
        public static string LabelBarcode(int ID, string Code)
        {
            return LabelText(ID) + "/" + Code39Text(Code);
        }

        //What a Code 39 barcode can hold (upper case letters, digits, - . space $ / + %) : any other character is left out
        public static string Code39Text(string Text)
        {
            const string Allowed = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-. $/+%";
            StringBuilder Sb = new StringBuilder();
            foreach (char C in (Text ?? "").Trim().ToUpperInvariant())
            {
                if (Allowed.IndexOf(C) >= 0)
                    Sb.Append(C);
            }
            return Sb.ToString();
        }

        //True when the text is the barcode of a label : NM015/0324 (also *NM015/0324*, nm015/0324 or NM015 alone),
        //with its Label No and the material code written in it ("" when there is none)
        public static bool TryParseLabelBarcode(string Text, out int LabelNo, out string Code)
        {
            LabelNo = 0;
            Code = "";
            string Clean = CleanCode(Text);
            if (!Clean.StartsWith(LabelPrefix, StringComparison.Ordinal))
                return false;
            int Start = LabelPrefix.Length, End = Start;
            while (End < Clean.Length && Clean[End] >= '0' && Clean[End] <= '9')
                End++;
            if (End == Start || End - Start > 9 || End < Clean.Length && Clean[End] != '/')
                return false;
            if (!int.TryParse(Clean.Substring(Start, End - Start), NumberStyles.None, CultureInfo.InvariantCulture, out LabelNo) || LabelNo <= 0)
                return false;
            Code = End < Clean.Length ? Clean.Substring(End + 1).Trim() : "";
            return true;
        }

        readonly SQLConnect cnn = new SQLConnect();
        readonly SQLConnectOBS cnnOBS = new SQLConnectOBS();

        public MCNMInventoryData()
        {
            cnn.Connection();
            cnnOBS.Connection();
        }

        #region Material (OBS)

        //The material of a code, or null when OBS has no such code (Error stays "") or can't be read (Error says why).
        //A code that is in OBS more than once (another TypeCode) : the raw material (ItemType 2) wins.
        public MaterialInfo FindMaterial(string Code, out string Error)
        {
            Error = "";
            string Text = CleanCode(Code);
            if (Text.Length == 0)
                return null;

            MaterialInfo Found = null;
            SqlConnectionStringBuilder Builder = new SqlConnectionStringBuilder(cnnOBS.conOBS.ConnectionString) { ConnectTimeout = ObsTimeoutSeconds };
            using (SqlConnection Con = new SqlConnection(Builder.ConnectionString))
            {
                try
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT TOP 1 i.ItemCode, i.ItemName, ISNULL(i.Resv1, N''), ISNULL(mt.MatTypeName, N''), ISNULL(i.UnitCode, N'') " +
                        "\nFROM mstitem i " +
                        "\nLEFT JOIN MstMatType mt ON mt.MatTypeCode = i.MatTypeCode " +
                        "\nWHERE i.ItemCode = @Code AND i.DelFlag = 0 " +
                        "\nORDER BY CASE WHEN i.ItemType = N'2' THEN 0 ELSE 1 END, i.TypeCode", Con))
                    {
                        cmd.CommandTimeout = 15;
                        cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 50).Value = Text;
                        using (SqlDataReader Reader = cmd.ExecuteReader())
                        {
                            if (Reader.Read())
                            {
                                Found = new MaterialInfo
                                {
                                    Code = Text_(Reader, 0),
                                    Name = Text_(Reader, 1),
                                    Maker = Text_(Reader, 2),
                                    Type = Text_(Reader, 3),
                                    Unit = Text_(Reader, 4)
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Found = null;
                    Error = "Find material code (OBS) : " + ex.Message;
                }
            }
            return Found;
        }

        //Every raw material of the OBS item master (mstitem ItemType 2, not deleted), one per code, for the list that shows under
        //the code box while typing (MaterialSuggestBox). Null when OBS can't be read (Error says why).
        public List<MaterialInfo> LoadMaterials(out string Error)
        {
            Error = "";
            List<MaterialInfo> Items = new List<MaterialInfo>();
            SqlConnectionStringBuilder Builder = new SqlConnectionStringBuilder(cnnOBS.conOBS.ConnectionString) { ConnectTimeout = ObsTimeoutSeconds };
            using (SqlConnection Con = new SqlConnection(Builder.ConnectionString))
            {
                try
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT i.ItemCode, MAX(ISNULL(i.ItemName, N'')), MAX(ISNULL(i.Resv1, N'')), MAX(ISNULL(mt.MatTypeName, N'')), MAX(ISNULL(i.UnitCode, N'')) " +
                        "\nFROM mstitem i " +
                        "\nLEFT JOIN MstMatType mt ON mt.MatTypeCode = i.MatTypeCode " +
                        "\nWHERE i.DelFlag = 0 AND i.ItemType = N'2' " +
                        "\nGROUP BY i.ItemCode " +
                        "\nORDER BY i.ItemCode", Con))
                    {
                        cmd.CommandTimeout = 30;
                        using (SqlDataReader Reader = cmd.ExecuteReader())
                        {
                            while (Reader.Read())
                            {
                                Items.Add(new MaterialInfo
                                {
                                    Code = Text_(Reader, 0),
                                    Name = Text_(Reader, 1),
                                    Maker = Text_(Reader, 2),
                                    Type = Text_(Reader, 3),
                                    Unit = Text_(Reader, 4)
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Error = "Read the material list (OBS) : " + ex.Message;
                    return null;
                }
            }
            return Items;
        }

        //The stock of one OBS location today, one entry per item code (key : CleanCode of the code), read the way of the RM warehouse
        //Inventory Report (RawMaterialWHDB.vw_GetOBSStock) : prgstock TypeCode 1, minus the transactions dated after today
        //(prgalltransaction), only the lots / boxes still above 0, added up per code.
        //Null when OBS can't be read (Error says why). The Report compares the count with CompareLocation.
        public Dictionary<string, StockInfo> LoadObsStock(string LocCode, out string Error)
        {
            Error = "";
            Dictionary<string, StockInfo> Stock = new Dictionary<string, StockInfo>(StringComparer.OrdinalIgnoreCase);
            SqlConnectionStringBuilder Builder = new SqlConnectionStringBuilder(cnnOBS.conOBS.ConnectionString) { ConnectTimeout = ObsTimeoutSeconds };
            using (SqlConnection Con = new SqlConnection(Builder.ConnectionString))
            {
                try
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT s.ItemCode, SUM(s.Quantity - ISNULL(t.Qty, 0)), MAX(ISNULL(i.ItemName, N'')), MAX(ISNULL(i.Resv1, N'')), " +
                        "MAX(ISNULL(mt.MatTypeName, N'')), MAX(ISNULL(i.UnitCode, N'')) " +
                        "\nFROM prgstock s " +
                        "\nLEFT JOIN (SELECT LocCode, ItemCode, LotNo, BoxNO, SUM(RealValueQty) AS Qty FROM prgalltransaction " +
                        "\n           WHERE TypeCode = N'1' AND LocCode = @Loc AND CAST(TransactionDate AS date) > CAST(GETDATE() AS date) " +
                        "\n           GROUP BY LocCode, ItemCode, LotNo, BoxNO) t " +
                        "\n       ON t.LocCode = s.LocCode AND t.ItemCode = s.ItemCode AND t.LotNo = s.LotNo AND t.BoxNO = s.BoxNO " +
                        "\nLEFT JOIN mstitem i ON i.ItemCode = s.ItemCode AND i.TypeCode = s.TypeCode " +
                        "\nLEFT JOIN MstMatType mt ON mt.MatTypeCode = i.MatTypeCode " +
                        "\nWHERE s.TypeCode = N'1' AND s.LocCode = @Loc AND s.Quantity - ISNULL(t.Qty, 0) > 0 " +
                        "\nGROUP BY s.ItemCode", Con))
                    {
                        cmd.CommandTimeout = 30;
                        cmd.Parameters.Add("@Loc", SqlDbType.NVarChar, 10).Value = LocCode;
                        using (SqlDataReader Reader = cmd.ExecuteReader())
                        {
                            while (Reader.Read())
                            {
                                StockInfo Item = new StockInfo
                                {
                                    Code = Text_(Reader, 0),
                                    Qty = Reader.IsDBNull(1) ? 0 : Reader.GetDecimal(1),
                                    Name = Text_(Reader, 2),
                                    Maker = Text_(Reader, 3),
                                    Type = Text_(Reader, 4),
                                    Unit = Text_(Reader, 5)
                                };
                                string Key = CleanCode(Item.Code);
                                StockInfo Same;
                                if (Stock.TryGetValue(Key, out Same))
                                    Same.Qty += Item.Qty;           //the same code written with other spaces / case
                                else
                                    Stock.Add(Key, Item);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Error = "Read the OBS stock of " + LocCode + " : " + ex.Message;
                    return null;
                }
            }
            return Stock;
        }

        //The RM type of each material code as the PE department keeps it (PEDeptDB.dbo.tbRawMaterial.Type : Cable Tie, Connector,
        //Housing, Wire ...), the type the RM warehouse Inventory Report shows. Key : CleanCode of the code.
        //Null when it can't be read (Error says why) : the Report then shows the type of the label / of OBS.
        public Dictionary<string, string> LoadRmTypes(out string Error)
        {
            Error = "";
            Dictionary<string, string> Types = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Code, Type FROM PEDeptDB.dbo.tbRawMaterial", cnn.con))
                using (SqlDataReader Reader = cmd.ExecuteReader())
                {
                    while (Reader.Read())
                    {
                        string Key = CleanCode(Text_(Reader, 0));
                        string Type = Text_(Reader, 1);
                        if (Key.Length > 0 && Type.Length > 0)
                            Types[Key] = Type;
                    }
                }
                return Types;
            }
            catch (Exception ex)
            {
                Error = "Read the RM types (PEDeptDB) : " + ex.Message;
                return null;
            }
            finally
            {
                cnn.con.Close();
            }
        }

        //What a scanner or a person typed, as a code : no spaces around, no * of a Code 39 barcode, upper case
        public static string CleanCode(string Code)
        {
            return (Code ?? "").Trim().Trim('*').Trim().ToUpperInvariant();
        }

        #endregion

        #region Read

        //The labels counted from From to To (both days included), newest first.
        //The columns come back in this order : ID, Code, Name, Maker, Type, Unit, Summary, Qty, Remark, Status, RegBy, RegDate, UpdateBy, UpdateDate
        public DataTable Load(DateTime From, DateTime To, bool WithDeleted, out string Error)
        {
            Error = "";
            DataTable dt = new DataTable();
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ID, Code, Name, Maker, Type, Unit, Summary, Qty, Remark, Status, RegBy, RegDate, UpdateBy, UpdateDate " +
                    "\nFROM " + TableName +
                    "\nWHERE RegDate >= @From AND RegDate < @To" + (WithDeleted ? "" : " AND Status = @Active") +
                    "\nORDER BY RegDate DESC, ID DESC", cnn.con))
                {
                    cmd.Parameters.Add("@From", SqlDbType.DateTime).Value = From.Date;
                    cmd.Parameters.Add("@To", SqlDbType.DateTime).Value = To.Date.AddDays(1);
                    cmd.Parameters.Add("@Active", SqlDbType.NVarChar, 20).Value = StatusActive;
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Error = Describe("Load data", ex);
            }
            cnn.con.Close();
            return dt;
        }

        //Every label, the deleted ones too (the Report : Active labels are added up, every label is listed), with the columns of Load
        public DataTable LoadAll(out string Error)
        {
            return Load(new DateTime(2000, 1, 1), new DateTime(9000, 1, 1), true, out Error);
        }

        //The labels changed or deleted from From to To (by the day of the change), last change first, with the columns of Load.
        //Insert writes the same time in RegDate and UpdateDate : a label never changed is not in it.
        public DataTable LoadChanges(DateTime From, DateTime To, out string Error)
        {
            Error = "";
            DataTable dt = new DataTable();
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ID, Code, Name, Maker, Type, Unit, Summary, Qty, Remark, Status, RegBy, RegDate, UpdateBy, UpdateDate " +
                    "\nFROM " + TableName +
                    "\nWHERE UpdateDate >= @From AND UpdateDate < @To AND (Status = @Deleted OR UpdateDate <> RegDate)" +
                    "\nORDER BY UpdateDate DESC, ID DESC", cnn.con))
                {
                    cmd.Parameters.Add("@From", SqlDbType.DateTime).Value = From.Date;
                    cmd.Parameters.Add("@To", SqlDbType.DateTime).Value = To.Date.AddDays(1);
                    cmd.Parameters.Add("@Deleted", SqlDbType.NVarChar, 20).Value = StatusDeleted;
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Error = Describe("Load the changes", ex);
            }
            cnn.con.Close();
            return dt;
        }

        //One label by its Label No (Active or Deleted), with the columns of Load. Null when there is no such label or on an error (Error says why).
        public DataRow LoadLabel(int LabelNo, out string Error)
        {
            Error = "";
            DataTable dt = new DataTable();
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ID, Code, Name, Maker, Type, Unit, Summary, Qty, Remark, Status, RegBy, RegDate, UpdateBy, UpdateDate " +
                    "\nFROM " + TableName + " WHERE ID = @ID", cnn.con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = LabelNo;
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Error = Describe("Find the label", ex);
            }
            cnn.con.Close();
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        #endregion

        #region Write

        //Returns the ID (= Label No) of the new label, 0 when it was not saved (Error says why)
        public int Insert(MaterialInfo Material, string Summary, decimal Qty, string Remark, out string Error)
        {
            Error = "";
            int NewID = 0;
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO " + TableName + " (Code, Name, Maker, Type, Unit, Summary, Qty, Remark, Status, RegBy, RegDate, UpdateBy, UpdateDate) " +
                    "\nVALUES (@Code, @Name, @Maker, @Type, @Unit, @Summary, @Qty, @Remark, @Active, @By, @Now, @By, @Now); " +
                    "\nSELECT CAST(SCOPE_IDENTITY() AS int);", cnn.con))
                {
                    AddMaterial(cmd, Material, Summary, Qty, Remark);
                    cmd.Parameters.Add("@Active", SqlDbType.NVarChar, 20).Value = StatusActive;
                    cmd.Parameters.Add("@By", SqlDbType.NVarChar, 100).Value = CurrentUser();
                    cmd.Parameters.Add("@Now", SqlDbType.DateTime).Value = DateTime.Now;
                    NewID = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                NewID = 0;
                Error = Describe("Save", ex);
            }
            cnn.con.Close();
            return NewID;
        }

        //Changes a label (Edit). A deleted label can't be changed.
        public ChangeResult Update(int ID, MaterialInfo Material, string Summary, decimal Qty, string Remark, out string Error)
        {
            Error = "";
            ChangeResult Result = ChangeResult.Failed;
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE " + TableName + " SET Code = @Code, Name = @Name, Maker = @Maker, Type = @Type, Unit = @Unit, " +
                    "Summary = @Summary, Qty = @Qty, Remark = @Remark, UpdateBy = @By, UpdateDate = @Now " +
                    "\nWHERE ID = @ID AND Status = @Active; " +
                    "\nSELECT @@ROWCOUNT;", cnn.con))
                {
                    AddMaterial(cmd, Material, Summary, Qty, Remark);
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
                    cmd.Parameters.Add("@Active", SqlDbType.NVarChar, 20).Value = StatusActive;
                    cmd.Parameters.Add("@By", SqlDbType.NVarChar, 100).Value = CurrentUser();
                    cmd.Parameters.Add("@Now", SqlDbType.DateTime).Value = DateTime.Now;
                    Result = Convert.ToInt32(cmd.ExecuteScalar()) == 1 ? ChangeResult.Done : ChangeResult.NotFound;
                }
            }
            catch (Exception ex)
            {
                Result = ChangeResult.Failed;
                Error = Describe("Save changes", ex);
            }
            cnn.con.Close();
            return Result;
        }

        //Delete : the label is marked Deleted (who and when go into UpdateBy / UpdateDate), it is not removed from the table,
        //so the List can still show it (Status = Deleted) and the reports leave it out.
        public ChangeResult Delete(int ID, out string Error)
        {
            Error = "";
            ChangeResult Result = ChangeResult.Failed;
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE " + TableName + " SET Status = @Deleted, UpdateBy = @By, UpdateDate = @Now WHERE ID = @ID AND Status = @Active; " +
                    "\nSELECT @@ROWCOUNT;", cnn.con))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
                    cmd.Parameters.Add("@Active", SqlDbType.NVarChar, 20).Value = StatusActive;
                    cmd.Parameters.Add("@Deleted", SqlDbType.NVarChar, 20).Value = StatusDeleted;
                    cmd.Parameters.Add("@By", SqlDbType.NVarChar, 100).Value = CurrentUser();
                    cmd.Parameters.Add("@Now", SqlDbType.DateTime).Value = DateTime.Now;
                    Result = Convert.ToInt32(cmd.ExecuteScalar()) == 1 ? ChangeResult.Done : ChangeResult.NotFound;
                }
            }
            catch (Exception ex)
            {
                Result = ChangeResult.Failed;
                Error = Describe("Delete", ex);
            }
            cnn.con.Close();
            return Result;
        }

        private static void AddMaterial(SqlCommand cmd, MaterialInfo Material, string Summary, decimal Qty, string Remark)
        {
            cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 50).Value = Cut(Material.Code, 50);
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = Cut(Material.Name, 200);
            cmd.Parameters.Add("@Maker", SqlDbType.NVarChar, 100).Value = Cut(Material.Maker, 100);
            cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 100).Value = Cut(Material.Type, 100);
            cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 10).Value = Cut(Material.Unit, 10);
            cmd.Parameters.Add("@Summary", SqlDbType.NVarChar, 500).Value = Cut(Summary, 500);
            SqlParameter QtyParam = cmd.Parameters.Add("@Qty", SqlDbType.Decimal);
            QtyParam.Precision = 18;
            QtyParam.Scale = 2;
            QtyParam.Value = Math.Round(Qty, 2, MidpointRounding.AwayFromZero);
            cmd.Parameters.Add("@Remark", SqlDbType.NVarChar, 500).Value = Cut(Remark, 500);
        }

        #endregion

        #region Count breakdown (Summary)

        //The total of a count breakdown such as 4804+25000, 12*500+36, 12x500 + 3x20, (10+2)*50.
        //Takes + - * / x × ÷ and brackets, Khmer digits (០-៩), spaces, and commas between thousands (25,000).
        //False with a short reason when the text is not a breakdown, or the total is not more than 0.
        public static bool TryEvaluate(string Text, out decimal Total, out string Error)
        {
            Total = 0;
            Error = "";
            string Clean = NormalizeSummary(Text);
            if (Clean.Length == 0)
            {
                Error = "Type the count";
                return false;
            }

            try
            {
                Parser P = new Parser(Clean);
                decimal Value = P.Expression();
                if (!P.AtEnd)
                    throw new FormatException("Check the sign near \"" + P.Rest + "\"");
                Value = Math.Round(Value, 2, MidpointRounding.AwayFromZero);
                if (Value <= 0)
                {
                    Error = "The total must be more than 0";
                    return false;
                }
                Total = Value;
                return true;
            }
            catch (DivideByZeroException)
            {
                Error = "Division by 0";
            }
            catch (OverflowException)
            {
                Error = "The number is too big";
            }
            catch (FormatException ex)
            {
                Error = ex.Message;
            }
            return false;
        }

        //The breakdown as it is saved : Khmer digits as 0-9, x × as *, ÷ as /, no spaces, no thousands commas
        public static string NormalizeSummary(string Text)
        {
            StringBuilder Sb = new StringBuilder();
            foreach (char C in (Text ?? ""))
            {
                if (C >= '០' && C <= '៩')
                    Sb.Append((char)('0' + (C - '០')));      //Khmer digits
                else if (C >= '０' && C <= '９')
                    Sb.Append((char)('0' + (C - '０')));      //full-width digits
                else if (C == 'x' || C == 'X' || C == '×' || C == '✕' || C == '✖')
                    Sb.Append('*');
                else if (C == '÷')
                    Sb.Append('/');
                else if (C == '＋')
                    Sb.Append('+');
                else if (C == '−' || C == '－')
                    Sb.Append('-');
                else if (C == ',' || char.IsWhiteSpace(C) || C == '​' || C == '‌' || C == '‍' || C == '﻿')
                    continue;
                else if (C == '=')
                    break;                                          //12*5 = 60 : what follows = is the result someone wrote, not part of it
                else
                    Sb.Append(C);
            }
            return Sb.ToString();
        }

        //Recursive descent : Expression = Term { (+|-) Term } ; Term = Factor { (*|/) Factor } ; Factor = (+|-) Factor | Number | ( Expression )
        private class Parser
        {
            readonly string S;
            int Pos;

            public Parser(string S) { this.S = S; }

            public bool AtEnd { get { return Pos >= S.Length; } }
            public string Rest { get { return S.Substring(Math.Max(0, Pos - 1), Math.Min(6, S.Length - Math.Max(0, Pos - 1))); } }

            public decimal Expression()
            {
                decimal Value = Term();
                while (!AtEnd && (S[Pos] == '+' || S[Pos] == '-'))
                {
                    char Op = S[Pos++];
                    decimal Right = Term();
                    Value = Op == '+' ? Value + Right : Value - Right;
                }
                return Value;
            }

            decimal Term()
            {
                decimal Value = Factor();
                while (!AtEnd && (S[Pos] == '*' || S[Pos] == '/'))
                {
                    char Op = S[Pos++];
                    decimal Right = Factor();
                    if (Op == '/' && Right == 0)
                        throw new DivideByZeroException();
                    Value = Op == '*' ? Value * Right : Value / Right;
                }
                return Value;
            }

            decimal Factor()
            {
                if (AtEnd)
                    throw new FormatException("A number is missing at the end");
                char C = S[Pos];
                if (C == '+') { Pos++; return Factor(); }
                if (C == '-') { Pos++; return -Factor(); }
                if (C == '(')
                {
                    Pos++;
                    decimal Value = Expression();
                    if (AtEnd || S[Pos] != ')')
                        throw new FormatException("A ) is missing");
                    Pos++;
                    return Value;
                }
                int Start = Pos;
                while (!AtEnd && (char.IsDigit(S[Pos]) && S[Pos] < 128 || S[Pos] == '.'))
                    Pos++;
                if (Pos == Start)
                    throw new FormatException("\"" + S[Pos] + "\" is not a number or a sign (+ - * /)");
                decimal Number;
                if (!decimal.TryParse(S.Substring(Start, Pos - Start), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out Number))
                    throw new FormatException("\"" + S.Substring(Start, Pos - Start) + "\" is not a number");
                return Number;
            }
        }

        #endregion

        #region Helpers

        //29804 -> 29,804 ; 12.5 -> 12.5 (no .00)
        public static string FormatQty(decimal Qty)
        {
            return Qty.ToString("#,##0.##", CultureInfo.InvariantCulture);
        }

        public static string FormatQty(object Qty)
        {
            return Qty is decimal ? FormatQty((decimal)Qty) : Qty == null || Qty is DBNull ? "" : FormatQty(Convert.ToDecimal(Qty, CultureInfo.InvariantCulture));
        }

        private static string Text_(SqlDataReader Reader, int Index)
        {
            return Reader.IsDBNull(Index) ? "" : Convert.ToString(Reader.GetValue(Index), CultureInfo.InvariantCulture).Trim();
        }

        private static string Cut(string Text, int Max)
        {
            Text = (Text ?? "").Trim();
            return Text.Length > Max ? Text.Substring(0, Max) : Text;
        }

        public static string CurrentUser()
        {
            //RegBy / UpdateBy are NOT NULL
            return MenuFormV2.UserForNextForm ?? "";
        }

        private static string Describe(string Step, Exception ex)
        {
            SqlException SqlEx = ex as SqlException;
            if (SqlEx != null && SqlEx.Number == SqlNoSuchObject)
                return Step + " : the table " + TableName + " does not exist in the database yet.\n" +
                       "Run Inventory\\MCNM\\MCNMInventory_CreateTable.sql on this SQL server first (it creates MCDeptDB and the table).";
            if (SqlEx != null && SqlEx.Number == SqlNoDatabaseAccess)
                return Step + " : the SQL login of the program can't open MCDeptDB.\n" +
                       "Run Inventory\\MCNM\\MCNMInventory_CreateTable.sql on this SQL server (it gives the login access), or ask IT.\n\n" + ex.Message;
            return Step + " : " + ex.Message;
        }

        #endregion
    }
}
