using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class Conexion
    {
        internal static string Cnn(EC.Empleado pUsu = null)
        {
            if (pUsu == null)
                return "Data Source =LUCIO\\SQLEXPRESS" +
                    "; Initial Catalog = BDPaquetes; Integrated Security = true"; 
            else
                return "Data Source =LUCIO\\SQLEXPRESS; Initial Catalog = BDPaquetes; User="
                                   + pUsu.Usuario + "; Password='" + pUsu.Pass + "'"; 

        }
    }
}
