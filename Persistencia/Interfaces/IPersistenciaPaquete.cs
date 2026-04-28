using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public interface IPersistenciaPaquete
    {
        void AltaPaquete(EC.Paquete pPaq, EC.Empleado pLogueo);
        List<EC.Paquete> ListarPaquetes(EC.Empleado pLogueo);
        List<EC.Paquete> ListarPaXHospe(EC.Hospedaje unHos, EC.Empleado pLogueo);
        EC.Paquete BuscarPaquete(int pCodigo, EC.Empleado pLogueo);
    }
}
