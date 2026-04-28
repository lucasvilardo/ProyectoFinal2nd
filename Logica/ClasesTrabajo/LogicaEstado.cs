using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EC;
using Persistencia;

namespace Logica
{
    internal class LogicaEstado:ILogicaEstado
    {
        private static LogicaEstado instancia = null;
        private LogicaEstado() { }
        public static LogicaEstado GetInstancia()
        {
            if (instancia == null)
                instancia = new LogicaEstado();
            return instancia;
        }

        public void AltaEstado(EC.Estado unEst, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaEstado().AltaEstado(unEst, pLogueo);
        }

        public void BajaEstado(EC.Estado unEst, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaEstado().BajaEstado(unEst, pLogueo);
        }
        public void ModificarEstado(EC.Estado unEst, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaEstado().ModificarEstado(unEst, pLogueo);
        }

        public EC.Estado Buscar(string pCodigo, EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaEstado().Buscar(pCodigo, pLogueo));
        }

        public List<EC.Estado> ListadoEstados(EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaEstado().ListadoEstados(pLogueo));
        }
    }
}
