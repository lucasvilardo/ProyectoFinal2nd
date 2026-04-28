using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EC
{
    public class Vuelo
    {
        private string codigo;
        private DateTime fyhPar;
        private DateTime fyhLleg;
        private double precioIndi;
        private Estado unEstPartida;
        private Estado unEstLlegada;


        public string Codigo
        {
            get { return codigo; }
            set
            {
                    codigo = value;
            }
        }

        public DateTime FyhPar
        {
            get { return fyhPar; }
            set
            {
                    fyhPar = value;

            }
        }

        public DateTime FyhLleg
        {
            get { return fyhLleg; }
            set
            {
                    fyhLleg = value;
            }
        }

        public double PrecioIndi
        {
            get { return precioIndi; }
            set
            {
                    precioIndi = value;
            }
        }

        public Estado UnEstPartida
        {
            get { return unEstPartida; }
            set
            {
                    unEstPartida = value;
            }
        }

        public Estado UnEstLlegada
        {
            get { return unEstLlegada; }
            set
            {
                    unEstLlegada = value;
            }
        }

        public Vuelo(string pCodigo, DateTime pFyhPar, DateTime pFyhLleg, int pPrecioIndi, Estado pCodigoEstPar, Estado pCodigoEstLleg)
        {
            Codigo = pCodigo;
            FyhPar = pFyhPar;
            FyhLleg = pFyhLleg;
            PrecioIndi = pPrecioIndi;
            UnEstPartida = pCodigoEstPar;
            UnEstLlegada = pCodigoEstLleg;
        }

        public Vuelo() { }

        public void Validar()
        {
            if (this.Codigo.Trim().Length == 0 || this.Codigo.Trim().Length > 10)
                throw new Exception("El largo del Codigo de Vuelo es incorrecto.");
            if (this.PrecioIndi <= 0)
                throw new Exception("El Precio Individual debe ser mayor a 0.");
            if (this.UnEstPartida == null)
                throw new Exception("Debe haber un Estado de Partida.");
            if (this.UnEstLlegada == null)
                throw new Exception("Debe haber un Estado de Llegada.");
            if (this.fyhLleg <= this.FyhPar)
                throw new Exception("La fecha y hora del Vuelo de Llegada tiene que ser mayor a la de Partida.");
        }
    }
}
