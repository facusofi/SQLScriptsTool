using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLScripts
{
    public class Scripts
    {

        public void RunAll()
        {

            string cnnString = new Connection().GetConnectionString();

            Logger.GetInstance().AddLog(true, "RunAll", "Preparándose para ejecutar...");

            if (cnnString != "")
            {
                this.RunScript(cnnString, ConfigurationManager.AppSettings["Script00"].ToString());
            }

        }

        private void RunScript(string cnnString, string cmdScript)
        {

            try
            {
                if (cmdScript != "")
                {
                    using (SqlConnection sqlcon = new SqlConnection(cnnString))
                    {
                        using (SqlCommand cmd = new SqlCommand(cmdScript, sqlcon))
                        {

                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Connection.Open();
                            cmd.ExecuteNonQuery();

                        }
                    }

                    Logger.GetInstance().AddLog(true, "Scripts", "Se ejecutó - " + cmdScript);
                }

            }

            catch (Exception ex)
            {
                Logger.GetInstance().AddLog(false, "Scripts", ex.Message);
            }

        }
    }
}
