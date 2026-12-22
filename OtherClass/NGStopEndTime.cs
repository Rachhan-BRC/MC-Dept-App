using System;
using System.Data.SqlClient;

namespace MachineDeptApp
{
    //End time (UpdateDate) of the stop info records in tbNGTypeDetails
    //A new record is saved with UpdateDate = RegDate >> that means "not ended yet"
    internal static class NGStopEndTime
    {
        //Is this POS already RUN on this MC (MC1 / MC2 / MC3)? Call it BEFORE changing the status, with an open connection
        public static bool IsRunning(SqlConnection con, string MCNo, string POSNo)
        {
            string query = "SELECT CASE @MC WHEN 'MC1' THEN MC1Status WHEN 'MC2' THEN MC2Status WHEN 'MC3' THEN MC3Status END " +
                           "FROM tbPOSDetailofMC WHERE PosCNo = @POSC;";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@MC", MCNo);
                cmd.Parameters.AddWithValue("@POSC", POSNo);
                object Status = cmd.ExecuteScalar();
                return Status != null && Status != DBNull.Value && Convert.ToDouble(Status) == 1;
            }
        }

        //POS changed to RUN / FINISH >> stamp the end time on its records that are not ended yet (ended records keep their time)
        //Do not call it when the POS was already RUN: the stop ended earlier, so the duration would include the running time
        //An error here is only logged: the new status is already saved
        public static void Close(SqlConnection con, string MCNo, string POSNo, string UpdateBy)
        {
            try
            {
                con.Open();
                string query = "UPDATE tbNGTypeDetails SET UpdateDate = @UpdateDate, UpdateBy = @UpdateBy " +
                               "WHERE MC = @MC AND POSC = @POSC AND UpdateDate = RegDate;";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UpdateDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@UpdateBy", UpdateBy);
                    cmd.Parameters.AddWithValue("@MC", MCNo);
                    cmd.Parameters.AddWithValue("@POSC", POSNo);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                ErrorReportAsTxt.PrintError = "tbNGTypeDetails: " + ex.Message;
                new ErrorReportAsTxt().Output();
            }
            con.Close();
        }
    }
}
