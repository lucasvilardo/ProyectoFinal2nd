using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class FabricaLogica
    {   
        public static ILogicaEmpleado GetLogicaEmpleado()
        {
            return (LogicaEmpleado.GetInstancia());
        }
        public static  ILogicaEstado GetLogicaEstado()
        {
            return (LogicaEstado.GetInstancia());
        }
        public static ILogicaHospedaje GetLogicaHospedaje()
        {
            return (LogicaHospedaje.GetInstancia());
        }
        public static ILogicaVuelo GetLogicaVuelo()
        {
            return (LogicaVuelo.GetInstancia());
        }
        public static ILogicaPaquete GetLogicaPaquete()
        {
            return (LogicaPaquete.GetInstancia());
        }
    }
}
