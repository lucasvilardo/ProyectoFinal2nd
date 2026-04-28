using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public interface IPersistenciaHospedaje
    {
        void AltaHospedaje(EC.Hospedaje pHosp, EC.Empleado pLogueo);
        void BajaHospedaje(EC.Hospedaje pHosp, EC.Empleado pLogueo);
        void ModificarHospedaje(EC.Hospedaje pHosp, EC.Empleado pLogueo);
        EC.Hospedaje Buscar(string pCodigoInt, EC.Empleado pLogueo);
        List<EC.Hospedaje> ListaHospedajes(EC.Empleado pLogueo);
    }
}
