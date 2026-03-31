using System.Data.SqlClient;
using System.Data;

namespace ModeloDatos
{
    public class AccesoDatos
    {
        public int Insert(int idtipo , string nombretipo)
        {
            SqlCommand _comando = TipoVehiculoCRUD.CrearComandoProc();
            _comando.Parameters.AddWithValue("@Idtipo", idtipo);
            _comando.Parameters.AddWithValue("@Nombretipo", nombretipo);
            return TipoVehiculoCRUD.EjecutarComandoInsert(_comando);
        }
        public static DataTable ObtenerTiposVehiculo()
        {
            SqlCommand _comando = TipoVehiculoCRUD.CrearComando();
            _comando.CommandText = "SELECT * FROM Tipo_Vehiculo";
            return TipoVehiculoCRUD.EjecutarComandoSelect(_comando);
        }
        // operacion update
        public int updateTipoVehi(int idtipo, string nombretipo)
        {
            SqlCommand _comando = TipoVehiculoCRUD.crearProcAct();
            _comando.Parameters.AddWithValue("IdTipo", idtipo);
            _comando.Parameters.AddWithValue("@NombreTipo", nombretipo );

            return TipoVehiculoCRUD.EjecutarcomandoUpdate(_comando);
        }
        // operacion para delete

        public int deleteTipoVehi(int idtipo)
        {
            SqlCommand _comando = TipoVehiculoCRUD.crearProcDelet();
            _comando.Parameters.AddWithValue("IdTipo", idtipo );

            return TipoVehiculoCRUD.EjecutaromandoDelete(_comando);
        }

        //**************************** Crear conductor **********************************
        public int InsertConductor(int id, string nombre, string tipoLic, int idVehiculo, int idTipoConductor)
        {
            SqlCommand _comando = ConductoresCRUD.CrearComandoProc();
            _comando.Parameters.AddWithValue("@Id", id);
            _comando.Parameters.AddWithValue("@Nombre", nombre);
            _comando.Parameters.AddWithValue("@TipoLicencia", tipoLic);
            _comando.Parameters.AddWithValue("@IdVehiculo", idVehiculo);
            _comando.Parameters.AddWithValue("@IdTipoConductor", idTipoConductor);
            return ConductoresCRUD.EjecutarComandoInsert(_comando);
        }
        public static DataTable ObtenerConductores()
        {
            SqlCommand _comando = TipoVehiculoCRUD.CrearComando();
            _comando.CommandText = "SELECT * FROM conductor";
            return TipoVehiculoCRUD.EjecutarComandoSelect(_comando);
        }

    }
}
