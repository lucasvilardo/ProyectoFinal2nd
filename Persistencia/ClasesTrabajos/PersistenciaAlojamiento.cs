using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EC;
using System.Data.SqlClient;
using System.Data;

namespace Persistencia
{
    internal class PersistenciaAlojamiento
    {
        private static PersistenciaAlojamiento instancia = null;
        private PersistenciaAlojamiento() { }
        public static PersistenciaAlojamiento GetInstancia()
        {
            if (instancia == null)
                instancia = new PersistenciaAlojamiento();
            return instancia;
        }

        internal List<EC.Alojamiento> ListarAlojamientosXPaq(int pCodPaq, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Alojamiento unAlo = null;
            
            List<EC.Alojamiento> lista = new List<EC.Alojamiento>();

            SqlCommand comando = new SqlCommand("ListarAlojamientosXPaq", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", pCodPaq);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    while (lector.Read())
                    {

                        string codigoInterno = (string)lector["CodigoInterno"];
                        int nroNoches = (int)lector["NroNoches"];

                        Hospedaje unHos = PersistenciaHospedaje.GetInstancia().BuscarTodosHospedaje(codigoInterno, pLogueo);

                        unAlo = new Alojamiento(nroNoches, unHos);

                        lista.Add(unAlo);

                    }
                }
                lector.Close();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
            return lista;
        }

        internal void AltaAlojamiento(int pCodPa, Hospedaje pHos, int pNroNoches, SqlTransaction tran)
        {
            

            SqlCommand comando = new SqlCommand("AltaAlojamiento", tran.Connection);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@codigoHospedaje", pHos.CodigoInterno);
            comando.Parameters.AddWithValue("@codigoPaquete", pCodPa);
            comando.Parameters.AddWithValue("@nroNoches", pNroNoches);

            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                
                comando.Transaction = tran;
                comando.ExecuteNonQuery();


                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("No existe el Codigo del Paquete.");
                else if (codcli == -2)
                    throw new Exception("No existe el Codigo del Hospedaje.");
                else if (codcli == -3)
                    throw new Exception("Ya existe el Alojamiento.");
                else if (codcli == -3)
                    throw new Exception("Error ingresando el Alojamiento.");
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
            
        }
    }
}
