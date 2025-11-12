using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShamanExpressDLL;

namespace SQLScripts
{
    public class Connection
    {

        public string GetConnectionString()
        {
            StartUp init = new StartUp();

            if (init.GetValoresHardkey(false))
            {

                if (init.GetVariablesConexion())
                {
                    return modDatabase.GetConnectionString();
                }
                else
                {
                    Logger.GetInstance().AddLog(false, "GetConnectionString", "No se pudieron recuperar las variables de conexión - " + init.MyLastExec.ErrorDescription);
                }
            }
            else
            {
                Logger.GetInstance().AddLog(false, "GetConnectionString", "No se encuentran los valores HKey - " + init.MyLastExec.ErrorDescription);
            }

            return "";

        }

    }
}
