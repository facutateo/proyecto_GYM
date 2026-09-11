using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Socio
    {
        DAL.MP_Socios mp = new DAL.MP_Socios();

        public int AltaSocio(BE.Socio socio)
        {
            try
            {
                if (mp.ExisteDNI(socio.DNI))
                {
                    Console.Write("El dni ya esta registrado");
                    throw new Exception();
                }
            }
            catch(Exception)
            {
                return 0;
            }
            return mp.AltaSocio(socio);
        }

        public int BajaSocio(string dni)
        {
            return mp.BajaSocio(dni);
        }

        public BE.Socio BuscarSocio(string dni)
        {
            if (mp.ExisteDNI(dni))
            {
                return mp.BuscarSocio(dni);
            }
            return new BE.Socio();
        }

        public int ModificarSocio(BE.Socio socio)
        {
            return mp.ModificarSocio(socio);
        }

        public bool ExisteDNI(string dni)
        {
            return mp.ExisteDNI(dni);
        }

        public List<BE.Socio> ListarSocio()
        {
            return mp.ListarSocios();
        }
    }
}
