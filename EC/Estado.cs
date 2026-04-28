using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EC
{
    public class Estado
    {
        private string codigo;
        private string nomEstado;
        private string pais;
        
        public string Codigo
        {
            get { return codigo; }
            set
            {
                    codigo = value;
            }
        }

        public string NomEstado
        {
            get { return nomEstado; }
            set
            {
                    nomEstado = value;
            }
        }

        public string Pais
        {
            get { return pais; }
            set
            {
                    pais = value;
            }
        }

       

        public Estado(string pCodigo, string pNomEstado, string pPais)
        {
            Codigo = pCodigo;
            NomEstado = pNomEstado;
            Pais = pPais;
        }

        public Estado() { }

        public void Validar()
        {
            if (this.Codigo.Trim().Length != 4)
                throw new Exception("El largo del Codigo de Estado es incorrecto.");
            if (!System.Text.RegularExpressions.Regex.IsMatch(this.Codigo.Trim(), @"^[a-zA-Z]{4}$"))
                throw new Exception("El formato del Codigo de Estado es incorrecto.");

            if (this.NomEstado.Trim().Length > 30 || this.NomEstado.Trim().Length == 0)
                throw new Exception("Error en largo del Nombre de Estado.");
            if (this.Pais.Trim().Length > 30 || this.Pais.Trim().Length == 0)
                throw new Exception("Error en largo del Pais.");
        }
    }
}
