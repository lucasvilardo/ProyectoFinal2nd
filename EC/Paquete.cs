using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EC
{
    public class Paquete
    {
        private int codigo;
        private string titulo;
        private string descripcion;
        private int cantDias;
        private int precio1;
        private int precio2;
        private int precio3;
        private Empleado unEmp;
        private Vuelo unVueloIda;
        private Vuelo unVueloVuelta;
        private Estado unEst;
        private List<Alojamiento> listaAlojamientos;


        public int Codigo
        {
            get { return codigo; }
            set
            {
                    codigo = value;
            }
        }

        public string Titulo
        {
            get { return titulo; }
            set
            {
                    titulo = value;
            }
        }

        public string Descripcion
        {
            get { return descripcion; }
            set
            {
                    descripcion = value;
            }
        }

        public int CantDias
        {
            get { return cantDias; }
            set
            {
                    cantDias = value;
            }
        }

        public int Precio1
        {
            get { return precio1; }
            set
            {
                    precio1 = value;
            }
        }

        public int Precio2
        {
            get { return precio2; }
            set
            {
                    precio2 = value;
            }
        }

        public int Precio3
        {
            get { return precio3; }
            set
            {
                    precio3 = value;
            }
        }

        public Empleado UnEmp
        {
            get { return unEmp; }
            set
            {
                    unEmp = value;
            }
        }

        public Vuelo UnVueloIda
        {
            get { return unVueloIda; }
            set
            {
                    unVueloIda = value;
            }
        }

        public Vuelo UnVueloVuelta
        {
            get { return unVueloVuelta; }
            set
            {
                    unVueloVuelta = value;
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

        public List<Alojamiento> ListaAlojamientos
        {
            get { return listaAlojamientos; }
            set { listaAlojamientos = value; }
        }

        public Paquete(int pCodigo, string pTitulo, string pDescripcion, int pCantDias, int pPrecio1, int pPrecio2, int pPrecio3, Empleado pEmp, Vuelo pVueloIda, Vuelo pVueloVuelta, Estado pEstado, List<Alojamiento> pListaAloja)
        {
            Codigo = pCodigo;
            Titulo = pTitulo;
            Descripcion = pDescripcion;
            CantDias = pCantDias;
            Precio1 = pPrecio1;
            Precio2 = pPrecio2;
            Precio3 = pPrecio3;
            unEmp = pEmp;
            unVueloIda = pVueloIda;
            unVueloVuelta = pVueloVuelta;
            unEst = pEstado;
            ListaAlojamientos = pListaAloja;
            
        }

        public Paquete() { }

        public void Validar()
        {
            
            if ((this.Titulo.Trim().Length == 0) || (this.Titulo.Trim().Length == 30))
                throw new Exception("Error en el largo del Titulo.");
            if ((this.Descripcion.Trim().Length == 0) || (this.Descripcion.Trim().Length == 60))
                throw new Exception("Error en el largo de la Descripción.");
            if (this.CantDias <= 0)
                throw new Exception("La cantidad de días debe ser mayor a 0 .");
            if (this.Precio1 <= 0)
                throw new Exception("El Precio del paquete de una persona debe ser mayor a 0.");
            if (this.Precio2 <= 0)
                throw new Exception("El Precio del paquete de dos personas debe ser mayor a 0.");
            if (this.Precio3 <= 0)
                throw new Exception("El Precio del paquete de tres personas debe ser mayor a 0.");
            if (this.UnEmp == null)
                throw new Exception("Debe haber un Empleado asociado.");
            if (this.UnVueloIda == null)
                throw new Exception("Debe haber un Vuelo de Ida asociado.");
            if (this.UnVueloVuelta == null)
                throw new Exception("Debe haber un Vuelo de Vuelta asociado.");
            if (this.UnVueloIda == this.UnVueloVuelta)
                throw new Exception("Los Vuelos de Ida y de Vuelta no deben ser el mismo");
            if (this.UnEst == null)
                throw new Exception("Debe haber un Estado asociado.");
            if (this.ListaAlojamientos.Count == 0)
                throw new Exception("No hay Alojamiento elegido.");

        }
    }
}
