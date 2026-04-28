using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EC;
using Persistencia;

namespace Logica
{
    internal class LogicaPaquete:ILogicaPaquete
    {
        private static LogicaPaquete instancia = null;
        private LogicaPaquete() { }
        public static LogicaPaquete GetInstancia()
        {
            if (instancia == null)
                instancia = new LogicaPaquete();
            return instancia;
        }

        public void AltaPaquete(EC.Paquete unPaq, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaPaquete().AltaPaquete(unPaq, pLogueo);
        }

        public List<EC.Paquete> ListarPaquetes(EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaPaquete().ListarPaquetes(pLogueo));
        }
        public List<EC.Paquete> ListarPaXHospe(EC.Hospedaje pHos, EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaPaquete().ListarPaXHospe(pHos, pLogueo));
        }

        public EC.Paquete BuscarPaquete(int pCodigo, EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaPaquete().BuscarPaquete(pCodigo, pLogueo));
        }

    }
}
