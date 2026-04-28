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
    internal class PersistenciaEstado:IPersistenciaEstado
    {
        private static PersistenciaEstado instancia = null;
        private PersistenciaEstado() { }
        public static PersistenciaEstado GetInstancia()
        {
            if (instancia == null)
                instancia = new PersistenciaEstado();
            return instancia;
        }
        public void AltaEstado(EC.Estado unEst, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("AltaEstado", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", unEst.Codigo);
            comando.Parameters.AddWithValue("@nomEstado", unEst.NomEstado);
            comando.Parameters.AddWithValue("@pais", unEst.Pais);


            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();

                comando.ExecuteNonQuery();


                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("Estado ya existente.");
                else if (codcli == -2)
                    throw new Exception("Error ingresando el Estado.");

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
        public void BajaEstado(EC.Estado unEst, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("BajaEstado", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", unEst.Codigo);

            SqlParameter retorno = new SqlParameter("@Retorno", System.Data.SqlDbType.Int);
            retorno.Direction = System.Data.ParameterDirection.ReturnValue;
            comando.Parameters.Add(retorno);

            try
            {
                cnn.Open();
                comando.ExecuteNonQuery();
                if ((int)retorno.Value == -1)
                    throw new Exception("El Estado no existe");
                else if ((int)retorno.Value == -2)
                    throw new Exception("Error dando de Baja el Estado");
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
        public void ModificarEstado(EC.Estado unEst, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("ModificarEstado", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", unEst.Codigo);
            comando.Parameters.AddWithValue("@nomEstado", unEst.NomEstado);
            comando.Parameters.AddWithValue("@pais", unEst.Pais);


            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();

                comando.ExecuteNonQuery();

                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("No existe el Estado.");
                else if (codcli == -2)
                    throw new Exception("Error modificando el Estado.");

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
        public EC.Estado Buscar(string pCodigo, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Estado unEst = null;

            SqlCommand comando = new SqlCommand("BuscarEstado", cnn);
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
                    string pais = (string)lector["Pais"];
                    string nomEstado = (string)lector["NomEstado"];
                    unEst = new Estado(codigo, pais, nomEstado);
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
            return unEst;
        }

        internal EC.Estado BuscarTodosEst(string pCodigo, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Estado unEst = null;

            SqlCommand comando = new SqlCommand("BuscarTodosEst", cnn);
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
                    string pais = (string)lector["Pais"];
                    string nomEstado = (string)lector["NomEstado"];
                    unEst = new Estado(codigo, pais, nomEstado);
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
            return unEst;
        }
        public List<EC.Estado> ListadoEstados(EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Estado unEst = null;
            List<EC.Estado> lista = new List<EC.Estado>();

            SqlCommand comando = new SqlCommand("ListadoEstados", cnn);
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
                        string pais = (string)lector["Pais"];
                        string nomEstado = (string)lector["NomEstado"];
                        unEst = new Estado(codigo, nomEstado, pais);
                        lista.Add(unEst);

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
