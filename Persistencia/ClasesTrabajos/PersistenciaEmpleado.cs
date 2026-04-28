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
    internal class PersistenciaEmpleado:IPersistenciaEmpleado
    {
        private static PersistenciaEmpleado instancia = null;
        private PersistenciaEmpleado() { }
        public static PersistenciaEmpleado GetInstancia()
        {
            if (instancia == null)
                instancia = new PersistenciaEmpleado();
            return instancia;
        }

        public EC.Empleado Logueo(string pUsu, string pPass)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn());
            Empleado unEmp = null;

            SqlCommand comando = new SqlCommand("Logueo", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@usuario", pUsu);
            comando.Parameters.AddWithValue("@pass", pPass);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    lector.Read();
                    string usu = (string)lector["Usuario"];
                    string pass = (string)lector["Pass"];
                    string nomCompleto = (string)lector["NomCompleto"];
                    unEmp = new Empleado(usu, pass, nomCompleto);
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
            return unEmp;
        }

        public void AltaEmpleado(Empleado unEmp, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("AltaEmpleado", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@usu", unEmp.Usuario);
            comando.Parameters.AddWithValue("@pass", unEmp.Pass);
            comando.Parameters.AddWithValue("@nomCompleto", unEmp.NomCompleto);
           

            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {                 
                cnn.Open();

                comando.ExecuteNonQuery();

               
                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("Empleado ya existente.");
                else if (codcli == -2)
                    throw new Exception("Error ingresando el Empleado.");
                else if (codcli == -3)
                    throw new Exception("Error creando el Usuario de Login.");
                else if (codcli == -4)
                    throw new Exception("Error creando el Usuario de SQL.");
                else if (codcli == -5)
                    throw new Exception("Error en el Alta del Usuario.");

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

        public void ModificarEmpleado(Empleado unEmp, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));

            SqlCommand comando = new SqlCommand("ModificarEmpleado", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@usu", unEmp.Usuario);
            comando.Parameters.AddWithValue("@pass", unEmp.Pass);
            comando.Parameters.AddWithValue("@nomCompleto", unEmp.NomCompleto);


            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();

                comando.ExecuteNonQuery();

                int codcli = Convert.ToInt32(ParmRetorno.Value);
                if (codcli == -1)
                    throw new Exception("Empleado no existente.");
                else if (codcli == -2)
                    throw new Exception("Error modificando el Empleado.");
                else if (codcli == -3)
                    throw new Exception("Error modificando el Login del Empleado.");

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

        public Empleado Buscar(string pUsu, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Empleado unEmp = null;

            SqlCommand comando = new SqlCommand("BuscarEmpleado", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@usu", pUsu);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    lector.Read();
                    string usu = (string)lector["Usuario"];
                    string pass = (string)lector["Pass"];
                    string nomCompleto = (string)lector["NomCompleto"];
                    unEmp = new Empleado(usu, pass, nomCompleto);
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
            return unEmp;
        }

        public List<EC.Empleado> ListadoEmpleados(EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Empleado unEmp = null;
            List<EC.Empleado> lista = new List<EC.Empleado>();

            SqlCommand comando = new SqlCommand("ListadoEmpleados", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    while (lector.Read())
                    {

                        string usu = (string)lector["Usuario"];
                        string pass = (string)lector["Pass"];
                        string nomCompleto = (string)lector["NomCompleto"];
                        unEmp = new Empleado(usu, pass, nomCompleto);
                        lista.Add(unEmp);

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
