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
    internal class PersistenciaPaquete:IPersistenciaPaquete
    {
        private static PersistenciaPaquete instancia = null;
        private PersistenciaPaquete() { }
        public static PersistenciaPaquete GetInstancia()
        {
            if (instancia == null)
                instancia = new PersistenciaPaquete();
            return instancia;
        }

        public void AltaPaquete(EC.Paquete unPaq, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            SqlTransaction tran = null;

            SqlCommand comando = new SqlCommand("AltaPaquete", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("@titulo", unPaq.Titulo);
            comando.Parameters.AddWithValue("@descripcion", unPaq.Descripcion);
            comando.Parameters.AddWithValue("@cantDias", unPaq.CantDias);
            comando.Parameters.AddWithValue("@precio1", unPaq.Precio1);
            comando.Parameters.AddWithValue("@precio2", unPaq.Precio2);
            comando.Parameters.AddWithValue("@precio3", unPaq.Precio3);
            comando.Parameters.AddWithValue("@usuario", unPaq.UnEmp.Usuario);
            comando.Parameters.AddWithValue("@codigoVueloIda", unPaq.UnVueloIda.Codigo);
            comando.Parameters.AddWithValue("@codigoVueloVuelta", unPaq.UnVueloVuelta.Codigo);
            comando.Parameters.AddWithValue("@codigoEstado", unPaq.UnEst.Codigo);


            SqlParameter ParmRetorno = new SqlParameter("@Retorno", SqlDbType.Int);
            ParmRetorno.Direction = ParameterDirection.ReturnValue;
            comando.Parameters.Add(ParmRetorno);

            try
            {
                cnn.Open();
                tran = cnn.BeginTransaction();
                comando.Transaction = tran;

                comando.ExecuteNonQuery();
                int codPaquete = Convert.ToInt32(ParmRetorno.Value);


                if (codPaquete == -1)
                    throw new Exception("El Empleado asociado no existe.");
                else if (codPaquete == -2)
                    throw new Exception("Los Vuelos asociados no existen.");
                else if (codPaquete == -3)
                    throw new Exception("El Estado asociado no existe.");
                else if (codPaquete == -4)
                    throw new Exception("Ocurrió un error ingresado el Paquete.");


                foreach (EC.Alojamiento alojam in unPaq.ListaAlojamientos)
                {
                    var aloj = PersistenciaAlojamiento.GetInstancia();
                    aloj.AltaAlojamiento(codPaquete, alojam.UnHospe, alojam.NroNoches, tran);
                }
                tran.Commit();

            }
            catch (Exception ex)
            {
                tran.Rollback();
                throw new Exception(ex.Message);
            }
            finally
            {
                cnn.Close();
            }
        }

        public List<EC.Paquete> ListarPaquetes(EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Paquete unPaq = null;
            List<EC.Paquete> lista = new List<EC.Paquete>();

            SqlCommand comando = new SqlCommand("ListarPaquetes", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    while (lector.Read())
                    {

                        int codigo = (int)lector["Codigo"];
                        string titulo = (string)lector["Titulo"];
                        string descripcion = (string)lector["Descripcion"];
                        int cantDias = (int)lector["CantDias"];
                        int precio1 = (int)lector["Precio1"];
                        int precio2 = (int)lector["Precio2"];
                        int precio3 = (int)lector["Precio3"];
                        string usu = (string)lector["Usuario"];
                        string codVueloIda = (string)lector["CodigoVueloIda"];
                        string codVueloVuelta = (string)lector["CodigoVueloVuelta"];
                        string codEstado = (string)lector["CodigoEstado"];

                        Empleado unEmp = PersistenciaEmpleado.GetInstancia().Buscar(usu, pLogueo);
                        Vuelo unVueIda = PersistenciaVuelo.GetInstancia().BuscarTodoVuelo(codVueloIda, pLogueo);
                        Vuelo unVueVuelta = PersistenciaVuelo.GetInstancia().BuscarTodoVuelo(codVueloVuelta, pLogueo);
                        Estado unEst = PersistenciaEstado.GetInstancia().BuscarTodosEst(codEstado, pLogueo);

                        List<EC.Alojamiento> listaAloja = PersistenciaAlojamiento.GetInstancia().ListarAlojamientosXPaq(codigo, pLogueo);

                        unPaq = new Paquete(codigo, titulo, descripcion, cantDias, precio1, precio2, precio3, unEmp, unVueIda, unVueVuelta, unEst, listaAloja);
                        lista.Add(unPaq);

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

        public List<EC.Paquete> ListarPaXHospe(Hospedaje pHos, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Paquete unPaq = null;
            List<EC.Paquete> lista = new List<EC.Paquete>();

            SqlCommand comando = new SqlCommand("ListarPaXHospe", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigoInterno", pHos.CodigoInterno);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    while (lector.Read())
                    {

                        int codigo = (int)lector["Codigo"];
                        string titulo = (string)lector["Titulo"];
                        string descripcion = (string)lector["Descripcion"];
                        int cantDias = (int)lector["CantDias"];
                        int precio1 = (int)lector["Precio1"];
                        int precio2 = (int)lector["Precio2"];
                        int precio3 = (int)lector["Precio3"];
                        string usu = (string)lector["Usuario"];
                        string codVueloIda = (string)lector["CodigoVueloIda"];
                        string codVueloVuelta = (string)lector["CodigoVueloVuelta"];
                        string codEstado = (string)lector["CodigoEstado"];

                        Empleado unEmp = PersistenciaEmpleado.GetInstancia().Buscar(usu, pLogueo);
                        Vuelo unVueIda = PersistenciaVuelo.GetInstancia().BuscarTodoVuelo(codVueloIda, pLogueo);
                        Vuelo unVueVuelta = PersistenciaVuelo.GetInstancia().BuscarTodoVuelo(codVueloVuelta, pLogueo);
                        Estado unEst = PersistenciaEstado.GetInstancia().BuscarTodosEst(codEstado, pLogueo);

                        List<EC.Alojamiento> listaAloja = PersistenciaAlojamiento.GetInstancia().ListarAlojamientosXPaq(codigo, pLogueo);

                        unPaq = new Paquete(codigo, titulo, descripcion, cantDias, precio1, precio2, precio3, unEmp, unVueIda, unVueVuelta, unEst, listaAloja);

                        lista.Add(unPaq);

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

        public EC.Paquete BuscarPaquete(int pCodigo, EC.Empleado pLogueo)
        {
            SqlConnection cnn = new SqlConnection(Conexion.Cnn(pLogueo));
            Paquete unPaq = null;

            SqlCommand comando = new SqlCommand("BuscarPaquete", cnn);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@codigo", pCodigo);

            try
            {
                cnn.Open();
                SqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    lector.Read();
                    int codigo = (int)lector["Codigo"];
                    string titulo = (string)lector["Titulo"];
                    string descripcion = (string)lector["Descripcion"];
                    int cantDias = (int)lector["CantDias"];
                    int precio1 = (int)lector["Precio1"];
                    int precio2 = (int)lector["Precio2"];
                    int precio3 = (int)lector["Precio3"];
                    string usu = (string)lector["Usuario"];
                    string codVueloIda = (string)lector["CodigoVueloIda"];
                    string codVueloVuelta = (string)lector["CodigoVueloVuelta"];
                    string codEstado = (string)lector["CodigoEstado"];

                    Empleado unEmp = PersistenciaEmpleado.GetInstancia().Buscar(usu, pLogueo);
                    Vuelo unVueIda = PersistenciaVuelo.GetInstancia().BuscarTodoVuelo(codVueloIda, pLogueo);
                    Vuelo unVueVuelta = PersistenciaVuelo.GetInstancia().BuscarTodoVuelo(codVueloVuelta, pLogueo);
                    Estado unEst = PersistenciaEstado.GetInstancia().BuscarTodosEst(codEstado, pLogueo);

                    List<EC.Alojamiento> listaAloja = PersistenciaAlojamiento.GetInstancia().ListarAlojamientosXPaq(codigo, pLogueo);

                    unPaq = new Paquete(codigo, titulo, descripcion, cantDias, precio1, precio2, precio3, unEmp, unVueIda, unVueVuelta, unEst, listaAloja);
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
            return unPaq;
        }
    }
}
