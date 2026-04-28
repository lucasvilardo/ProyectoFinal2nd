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
    internal class PersistenciaVuelo:IPersistenciaVuelo
    {
        private static PersistenciaVuelo instancia = null;
        private PersistenciaVuelo() { }
        public static PersistenciaVuelo GetInstancia()
        {
            if (instancia == null)
                instancia = new PersistenciaVuelo();
            return instancia;
        }
        public void AltaVuelo(EC.Vuelo unVue, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("AltaVuelo", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", unVue.Codigo);
            comando.Parameters.AddWithValue("@fyHLleg", unVue.FyhLleg);
            comando.Parameters.AddWithValue("@fyHPar", unVue.FyhPar);
            comando.Parameters.AddWithValue("@precioIndi", unVue.PrecioIndi);
            comando.Parameters.AddWithValue("@codigoLlegada", unVue.UnEstLlegada.Codigo);
            comando.Parameters.AddWithValue("@codigoPartida", unVue.UnEstPartida.Codigo);

            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();

                comando.ExecuteNonQuery();

                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("Vuelo ya existente.");
                else if (codcli == -2)
                    throw new Exception("Los Estados asociados no existen.");
                else if (codcli == -3)
                    throw new Exception("Error ingresando el Vuelo.");

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
        }

        public void BajaVuelo(EC.Vuelo unVue, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("BajaVuelo", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", unVue.Codigo);

            SqlParameter retorno = new SqlParameter("@Retorno", System.Data.SqlDbType.Int);
            retorno.Direction = System.Data.ParameterDirection.ReturnValue;
            comando.Parameters.Add(retorno);

            try
            {
                cnn.Open();
                comando.ExecuteNonQuery();

                if ((int)retorno.Value == -1)
                    throw new Exception("El Vuelo no existe");
                else if ((int)retorno.Value == -2)
                    throw new Exception("Error dando de Baja el Vuelo");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
        }

        public void ModificarVuelo(EC.Vuelo unVue, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("ModificarVuelo", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", unVue.Codigo);
            comando.Parameters.AddWithValue("@fyHLleg", unVue.FyhLleg);
            comando.Parameters.AddWithValue("@fyHPar", unVue.FyhPar);
            comando.Parameters.AddWithValue("@precioIndi", unVue.PrecioIndi);
            comando.Parameters.AddWithValue("@codigoLlegada", unVue.UnEstLlegada.Codigo);
            comando.Parameters.AddWithValue("@codigoPartida", unVue.UnEstPartida.Codigo);

            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();

                comando.ExecuteNonQuery();

                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("No existe el Vuelo.");
                else if (codcli == -2)
                    throw new Exception("No existe el Estado de llegada.");
                else if (codcli == -3)
                    throw new Exception("No existe el Estado de partida.");
                else if (codcli == -4)
                    throw new Exception("Error modificando el Vuelo.");

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
        }

        public EC.Vuelo Buscar(string pCodigo, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Vuelo unVue = null;

            SqlCommand comando = new SqlCommand("BuscarVuelo", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", pCodigo);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    lector.Read();
                    string codigo = (string)lector["Codigo"];
                    DateTime fyhPar = (DateTime)lector["FyHPar"];
                    DateTime fyhLleg = (DateTime)lector["FyHLleg"];
                    int precioIndi = (int)lector["PrecioIndi"];
                    string codigoPar = (string)lector["CodigoPartida"];
                    string codigoLleg = (string)lector["CodigoLlegada"];

                    Estado estadoPar = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoPar, pLogueo);
                    Estado estadoLleg = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoLleg, pLogueo);

                    unVue = new Vuelo(codigo, fyhPar, fyhLleg, precioIndi, estadoPar, estadoLleg);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
            return unVue;
        }

        internal EC.Vuelo BuscarTodoVuelo(string pCodigo, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Vuelo unVue = null;

            SqlCommand comando = new SqlCommand("BuscarTodoVuelos", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", pCodigo);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    lector.Read();
                    string codigo = (string)lector["Codigo"];
                    DateTime fyhPar = (DateTime)lector["FyHPar"];
                    DateTime fyhLleg = (DateTime)lector["FyHLleg"];
                    int precioIndi = (int)lector["PrecioIndi"];
                    string codigoPar = (string)lector["CodigoPartida"];
                    string codigoLleg = (string)lector["CodigoLlegada"];

                    Estado estadoPar = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoPar, pLogueo);
                    Estado estadoLleg = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoLleg, pLogueo);

                    unVue = new Vuelo(codigo, fyhPar, fyhLleg, precioIndi, estadoPar, estadoLleg);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
            return unVue;
        }

        public List<EC.Vuelo> ListadoVuelos(EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Vuelo unVue = null;
            List<EC.Vuelo> lista = new List<EC.Vuelo>();

            SqlCommand comando = new SqlCommand("ListadoVuelos", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    while (lector.Read())
                    {

                        string codigo = (string)lector["Codigo"];
                        DateTime fyhPar = (DateTime)lector["FyHPar"];
                        DateTime fyhLleg = (DateTime)lector["FyHLleg"];
                        int precioIndi = (int)lector["PrecioIndi"];
                        string codigoPar = (string)lector["CodigoPartida"];
                        string codigoLleg = (string)lector["CodigoLlegada"];

                        Estado estadoPar = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoPar, pLogueo);
                        Estado estadoLleg = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoLleg, pLogueo);

                        unVue = new Vuelo(codigo, fyhPar, fyhLleg, precioIndi, estadoPar, estadoLleg);
                        lista.Add(unVue);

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
    }
}
