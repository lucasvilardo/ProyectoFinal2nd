using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EC;
using Persistencia;

namespace Logica
{
    internal class LogicaHospedaje:ILogicaHospedaje
    {
        private static LogicaHospedaje instancia = null;
        private LogicaHospedaje() { }
        public static LogicaHospedaje GetInstancia()
        {
            if (instancia == null)
                instancia = new LogicaHospedaje();
            return instancia;
        }

        public void AltaHospedaje(EC.Hospedaje unHos, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaHospedaje().AltaHospedaje(unHos, pLogueo);
        }

        public void BajaHospedaje(EC.Hospedaje unHos, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaHospedaje().BajaHospedaje(unHos, pLogueo);
        }
        public void ModificarHospedaje(EC.Hospedaje unHos, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaHospedaje().ModificarHospedaje(unHos, pLogueo);
        }

        public EC.Hospedaje Buscar(string pCodigoInt, EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaHospedaje().Buscar(pCodigoInt, pLogueo));
        }

        public List<EC.Hospedaje> ListaHospedajes(EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaHospedaje().ListaHospedajes(pLogueo));
        }
    }
}
