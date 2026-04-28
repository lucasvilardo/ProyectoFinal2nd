using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public class FabricaPersistencia
    {
        public static IPersistenciaEmpleado GetPersistenciaEmpleado()
        {
            return (PersistenciaEmpleado.GetInstancia());
        }

        public static IPersistenciaEstado GetPersistenciaEstado()
        {
            return (PersistenciaEstado.GetInstancia());
        }

        public static IPersistenciaHospedaje GetPersistenciaHospedaje()
        {
            return (PersistenciaHospedaje.GetInstancia());
        }

        public static IPersistenciaVuelo GetPersistenciaVuelo()
        {
            return (PersistenciaVuelo.GetInstancia());
        }

        public static IPersistenciaPaquete GetPersistenciaPaquete()
        {
            return (PersistenciaPaquete.GetInstancia());
        }
    }
}
