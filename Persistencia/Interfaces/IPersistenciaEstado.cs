using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public interface IPersistenciaEstado
    {
        void AltaEstado(EC.Estado pEst, EC.Empleado pLogueo);
        void BajaEstado(EC.Estado pEst, EC.Empleado pLogueo);
        void ModificarEstado(EC.Estado pEst, EC.Empleado pLogueo);
        EC.Estado Buscar(string pCodigo, EC.Empleado pLogueo);
        List<EC.Estado> ListadoEstados(EC.Empleado pLogueo);
    }
}
