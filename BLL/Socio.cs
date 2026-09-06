using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Socio
    {
        DAL.MP_Socios ma = new DAL.MP_Socios();

        public int AltaSocio(BE.Socio socio)
        {
            int fa = 0;
            fa= ma.AltaSocio(socio);
            return fa;
        }

        public int BajaSocio(BE.Socio socio)
        {
         
            return ma.BajaSocio(socio);

        }
    }
}
