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
    internal class  PersistenciaHospedaje:IPersistenciaHospedaje
    {
        private static PersistenciaHospedaje instancia = null;
        private PersistenciaHospedaje() { }
        public static PersistenciaHospedaje GetInstancia()
        {
            if (instancia == null)
                instancia = new PersistenciaHospedaje();
            return instancia;
        }
        public void AltaHospedaje(EC.Hospedaje unHos, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("AltaHospedaje", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigoInterno", unHos.CodigoInterno);
            comando.Parameters.AddWithValue("@nombre", unHos.Nombre);
            comando.Parameters.AddWithValue("@calle", unHos.Calle);
            comando.Parameters.AddWithValue("@localidad", unHos.Localidad);
            comando.Parameters.AddWithValue("@tipo", unHos.Tipo);
            comando.Parameters.AddWithValue("@precio", unHos.Precio);
            comando.Parameters.AddWithValue("@codigo", unHos.UnEst.Codigo);


            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();

                comando.ExecuteNonQuery();


                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("Hospedaje ya existente.");
                else if (codcli == -2)
                    throw new Exception("No existe el Estado asociado.");
                else if (codcli == -3)
                    throw new Exception("Error ingresando el Hospedaje.");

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

        public void BajaHospedaje(EC.Hospedaje unHos, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("BajaHospedaje", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", unHos.CodigoInterno);

            SqlParameter retorno = new SqlParameter("@Retorno", System.Data.SqlDbType.Int);
            retorno.Direction = System.Data.ParameterDirection.ReturnValue;
            comando.Parameters.Add(retorno);

            try
            {
                cnn.Open();
                comando.ExecuteNonQuery();
                if ((int)retorno.Value == -1)
                    throw new Exception("El Hospedaje no existe");
                else if ((int)retorno.Value == -2)
                    throw new Exception("Error dando de Baja el Hospedaje");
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

        public void ModificarHospedaje(EC.Hospedaje unHos, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("ModificarHospedaje", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigoInterno", unHos.CodigoInterno);
            comando.Parameters.AddWithValue("@nombre", unHos.Nombre);
            comando.Parameters.AddWithValue("@calle", unHos.Calle);
            comando.Parameters.AddWithValue("@localidad", unHos.Localidad);
            comando.Parameters.AddWithValue("@tipo", unHos.Tipo);
            comando.Parameters.AddWithValue("@precio", unHos.Precio);
            comando.Parameters.AddWithValue("@codigo", unHos.UnEst.Codigo);

            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();

                comando.ExecuteNonQuery();

                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("No existe el Hospedaje.");
                else if (codcli == -2)
                    throw new Exception("No existe el Estado asociado.");
                else if (codcli == -3)
                    throw new Exception("Error modificando el Hospedaje.");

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

        public EC.Hospedaje Buscar(string pCodigoInt, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Hospedaje unHos = null;

            SqlCommand comando = new SqlCommand("BuscarHospedaje", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigoInterno", pCodigoInt);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    lector.Read();
                    string codigoInterno = (string)lector["CodigoInterno"];
                    string nombre = (string)lector["Nombre"];
                    string calle = (string)lector["Calle"];
                    string localidad = (string)lector["Localidad"];
                    string tipo = (string)lector["Tipo"];
                    int precio = (int)lector["Precio"];
                    string codigoEstado = (string)lector["Codigo"];

                    Estado unEst = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoEstado, pLogueo);

                    unHos = new Hospedaje(codigoInterno, nombre, calle, localidad, tipo, precio, unEst);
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
            return unHos;
        }

        internal EC.Hospedaje BuscarTodosHospedaje(string pCodigoInt, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Hospedaje unHos = null;

            SqlCommand comando = new SqlCommand("BuscarTodosHospedaje", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigoInterno", pCodigoInt);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    lector.Read();
                    string codigoInterno = (string)lector["CodigoInterno"];
                    string nombre = (string)lector["Nombre"];
                    string calle = (string)lector["Calle"];
                    string localidad = (string)lector["Localidad"];
                    string tipo = (string)lector["Tipo"];
                    int precio = (int)lector["Precio"];
                    string codigoEstado = (string)lector["Codigo"];

                    Estado unEst = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoEstado, pLogueo);

                    unHos = new Hospedaje(codigoInterno, nombre, calle, localidad, tipo, precio, unEst);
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
            return unHos;
        }
        public List<EC.Hospedaje> ListaHospedajes(EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Hospedaje unHos = null;
            List<EC.Hospedaje> lista = new List<EC.Hospedaje>();

            SqlCommand comando = new SqlCommand("ListaHospedajes", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    while (lector.Read())
                    {

                        string codigoInterno = (string)lector["CodigoInterno"];
                        string nombre = (string)lector["Nombre"];
                        string calle = (string)lector["Calle"];
                        string localidad = (string)lector["Localidad"];
                        string tipo = (string)lector["Tipo"];
                        int precio = (int)lector["Precio"];
                        string codigoEstado = (string)lector["Codigo"];

                        Estado unEst = PersistenciaEstado.GetInstancia().BuscarTodosEst(codigoEstado, pLogueo);

                        unHos = new Hospedaje(codigoInterno, nombre, calle, localidad, tipo, precio, unEst);
                        lista.Add(unHos);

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
