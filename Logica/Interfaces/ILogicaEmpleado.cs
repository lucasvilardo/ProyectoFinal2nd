using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{ 
    public interface ILogicaEmpleado
    {
        EC.Empleado Logueo(string pUsu, string pPass);
        void AltaEmpleado(EC.Empleado pEmp, EC.Empleado pLogueo);
        void ModificarEmpleado(EC.Empleado pEmp, EC.Empleado pLogueo);
        EC.Empleado Buscar(string pUsu, EC.Empleado pLogueo);
        List<EC.Empleado> ListadoEmpleados(EC.Empleado pLogueo);

    }
}
