using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EC
{
    public class Hospedaje
    {
        private string codigoInterno;
        private string nombre;
        private string calle;
        private string localidad;
        private string tipo;
        private int precio;
        private Estado unEst;

        public string CodigoInterno
        {
            get { return codigoInterno; }
            set
            {
                    codigoInterno = value;
            }
        }

        public string Nombre
        {
            get { return nombre; }
            set
            {
                    nombre = value;
            }
        }

        public string Calle
        {
            get { return calle; }
            set
            {
                    calle = value;
            }
        }

        public string Localidad
        {
            get { return localidad; }
            set 
            {
                    localidad = value;
            }
        }

        public string Tipo
        {
            get { return tipo; }
            set
            {
                    tipo = value;
            }
        }

        public int Precio
        {
            get { return precio; }
            set
            {
                    precio = value;
            }
        }

        public Estado UnEst
        {
            get { return unEst; }
            set
            {
                    unEst = value;
            }
        }

        public Hospedaje(string pCodigoInterno, string pNombre, string pCalle, string pLocalidad, string pTipo, int pPrecio, Estado pUnEst)
        {
            CodigoInterno = pCodigoInterno;
            Nombre = pNombre;
            Calle = pCalle;
            Localidad = pLocalidad;
            Tipo = pTipo;
            Precio = pPrecio;
            UnEst = pUnEst;
        }

        public Hospedaje() { }

        public void Validar()
        {
            if (this.CodigoInterno.Trim().Length > 10 || this.CodigoInterno.Trim().Length == 0)
                throw new Exception("Error en largo del Codigo Interno.");
            if (this.Nombre.Trim().Length > 30 || this.Nombre.Trim().Length == 0)
                throw new Exception("Error en largo del Nombre del Hospedaje.");
            if (this.Calle.Trim().Length > 30 || this.Calle.Trim().Length == 0)
                throw new Exception("Error en largo de la Calle del Hospedaje.");
            if (this.Localidad.Trim().Length > 30 || this.Localidad.Trim().Length == 0)
                throw new Exception("Error en largo de la Descripcion del Hospedaje.");
            if (this.Tipo.Trim() != "HotelSTD" && this.Tipo.Trim() != "Posada" && this.Tipo.Trim() != "All Inclusive")
                throw new Exception("Error en el tipo de Hospedaje.");
            if (this.Precio <= 0)
                throw new Exception("El precio debe ser positivo.");
            if (this.UnEst == null)
                throw new Exception("Debe tener un Estado asociado.");
        }
    }
}
