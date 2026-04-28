using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EC;
using Persistencia;


namespace Logica
{
    internal class LogicaEmpleado:ILogicaEmpleado
    {
        private static LogicaEmpleado instancia = null;
        private LogicaEmpleado() { }
        public static LogicaEmpleado GetInstancia()
        {
            if (instancia == null)
                instancia = new LogicaEmpleado();
            return instancia;
        }

        public EC.Empleado Logueo(string pUsu, string pPass)
        {
           return (FabricaPersistencia.GetPersistenciaEmpleado().Logueo(pUsu, pPass));
        }

        public void AltaEmpleado(EC.Empleado unEmp, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaEmpleado().AltaEmpleado(unEmp, pLogueo);
        }

        public void ModificarEmpleado(EC.Empleado unEmp, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaEmpleado().ModificarEmpleado(unEmp, pLogueo);
        }

        public EC.Empleado Buscar(string pUsu, EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaEmpleado().Buscar(pUsu, pLogueo));
        }

        public List<EC.Empleado> ListadoEmpleados(EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaEmpleado().ListadoEmpleados(pLogueo));
        }





    }
}
