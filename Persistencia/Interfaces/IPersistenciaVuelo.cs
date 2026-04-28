using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public interface IPersistenciaVuelo
    {
        void AltaVuelo(EC.Vuelo pVue, EC.Empleado pLogueo);
        void BajaVuelo(EC.Vuelo pVue, EC.Empleado pLogueo);
        void ModificarVuelo(EC.Vuelo pVue, EC.Empleado pLogueo);
        EC.Vuelo Buscar(string pCodigo, EC.Empleado pLogueo);
        List<EC.Vuelo> ListadoVuelos(EC.Empleado pLogueo);
    }
}
