using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EC
{
    public class Alojamiento
    {
        private int nroNoches;
        private Hospedaje unHospe;

        public int NroNoches
        {
            get { return nroNoches; }
            set { nroNoches = value; }
        }

        public Hospedaje UnHospe
        {
            get { return unHospe; }
            set { unHospe = value; }
        }

        public Alojamiento(int pNroNoches, Hospedaje pUnHospe)
        {
            NroNoches = pNroNoches;
            UnHospe = pUnHospe;
        }

        public Alojamiento() { }

        public void Validar()
        {
            if (this.NroNoches <= 0)
                throw new Exception("El número de Noches debe ser mayor a 0.");
            if (this.unHospe == null)
                throw new Exception("Debe indicar el Hospedaje.");
        }
    }
}
