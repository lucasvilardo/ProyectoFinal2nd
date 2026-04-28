using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EC;
using Persistencia;

namespace Logica
{
    internal class LogicaVuelo:ILogicaVuelo
    {
        private static LogicaVuelo instancia = null;
        private LogicaVuelo() { }
        public static LogicaVuelo GetInstancia()
        {
            if (instancia == null)
                instancia = new LogicaVuelo();
            return instancia;
        }

        public void AltaVuelo(EC.Vuelo unVue, EC.Empleado pLogueo)
        {

            if (unVue.FyhPar > DateTime.Now)
                FabricaPersistencia.GetPersistenciaVuelo().AltaVuelo(unVue, pLogueo);
            else
                throw new Exception("La fecha y hora de Partida debe ser mayor a la fecha actual.");
        }

        public void BajaVuelo(EC.Vuelo unVue, EC.Empleado pLogueo)
        {
            FabricaPersistencia.GetPersistenciaVuelo().BajaVuelo(unVue, pLogueo);
        }
        public void ModificarVuelo(EC.Vuelo unVue, EC.Empleado pLogueo)
        {
            if (unVue.FyhPar > DateTime.Now)
                FabricaPersistencia.GetPersistenciaVuelo().ModificarVuelo(unVue, pLogueo);
        }

        public EC.Vuelo Buscar(string pCodigo, EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaVuelo().Buscar(pCodigo, pLogueo));
        }

        public List<EC.Vuelo> ListadoVuelos(EC.Empleado pLogueo)
        {
            return (FabricaPersistencia.GetPersistenciaVuelo().ListadoVuelos(pLogueo));
        }
    }
}
