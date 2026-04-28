using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EC
{
    public class Empleado
    {
        private string usuario;
        private string pass;
        private string nomCompleto;

        public string Usuario
        {
            get { return usuario; }
            set 
            {
                    usuario = value; 
            }
        }

        public string Pass
        {

            get { return pass; }
            set 
            {
                    pass = value; 
            }
        }

        public string NomCompleto
        {

            get { return nomCompleto; }
            set
            {
                    nomCompleto = value;
            }
        }

        public Empleado(string pUsuario, string pPass, string pNomCompleto)
        {
            Usuario = pUsuario;
            Pass = pPass;
            NomCompleto = pNomCompleto;
        }

        public Empleado() { }

        public void Validar()
        {
            if ((this.Usuario.Trim().Length > 15) || (this.Usuario.Trim().Length == 0))
                throw new Exception("El largo del Usuario es incorrecto.");
            if ((this.NomCompleto.Trim().Length > 15) || (this.NomCompleto.Trim().Length == 0))
                throw new Exception("El largo del Nombre Completo es incorrecto.");
            if ((this.Pass.Trim().Length > 10) || (this.Pass.Trim().Length < 5))
                throw new Exception("El largo de la Contraseña es incorrecto.");
            if (!System.Text.RegularExpressions.Regex.IsMatch(this.Pass, @"[a-zA-Z]") ||
                !System.Text.RegularExpressions.Regex.IsMatch(this.Pass, @"[0-9]") ||
                !System.Text.RegularExpressions.Regex.IsMatch(this.Pass, @"[^a-zA-Z0-9]"))
                throw new Exception("El formato de la Contraseña es incorrecto");
        }
    }
}
