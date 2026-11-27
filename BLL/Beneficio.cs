using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Beneficio
    {
        MP_Beneficio mp = new MP_Beneficio();

        public int AltaBeneficio(BE.Beneficio beneficio)
        {
            ValidarBeneficio(beneficio);
            return mp.AltaBeneficio(beneficio);
        }

        public int BajaBeneficio(BE.Beneficio beneficio)
        {
            return mp.BajaBeneficio(beneficio);
        }

        public int ModificarBeneficio(BE.Beneficio beneficio)
        {
            ValidarBeneficio(beneficio);
            return mp.ModificarBeneficio(beneficio);
        }

        public List<BE.Beneficio> ListarBeneficio()
        {
            return mp.ListarBeneficio();
        }

        private void ValidarBeneficio(BE.Beneficio beneficio)
        {
            if (string.IsNullOrWhiteSpace(beneficio.Descripcion) || string.IsNullOrWhiteSpace(beneficio.Comercio))
            {
                throw new Exception("Debe completar la descripción y el comercio");
            }
            if (beneficio.Descuento <= 0 || beneficio.Descuento > 100)
            {
                throw new Exception("El descuento debe estar entre 0 y 100");
            }
        }
    }
}
