using ModeloDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class AccesoLogica
    {
        //insert

        public int Insert(int idtipo , string nombretipo)
        {
            AccesoDatos acceso = new AccesoDatos();
            return acceso.Insert(idtipo , nombretipo);
        }
        // get all optener todos los tipos 
        public static DataTable ObtenerTiposVehiculo()
        {
            return AccesoDatos.ObtenerTiposVehiculo();
        }
        //update 
        public int Update(int idtipo, string nombretipo)
        {
            AccesoDatos acceso = new AccesoDatos();
            return acceso.updateTipoVehi(idtipo , nombretipo);
        }
        // delete 
        public int delete(int idtipo)
        {
            AccesoDatos acceso=new AccesoDatos();
            return acceso.deleteTipoVehi(idtipo);
        }
        // ****************************** Conductor ******************************
        public int InsertConductor(int id, string nombre, string tipoLic, int idVehiculo, int idTipoConductor)
        {
            AccesoDatos acceso = new AccesoDatos();
            return acceso.InsertConductor(id, nombre, tipoLic, idVehiculo, idTipoConductor);
        }
        public static DataTable ObtenerConductores()
        {
            return AccesoDatos.ObtenerConductores();
        }
    }
}
