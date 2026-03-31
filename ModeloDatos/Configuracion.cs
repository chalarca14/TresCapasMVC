using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModeloDatos
{
    public class Configuracion
    {
        static string cadenaConexion = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=DBVehiculos; User ID=Chalarca14; Password=Chalarca1403";
        public static string CadenaConexion
        {
            get { return cadenaConexion; }
        }
    }
}
