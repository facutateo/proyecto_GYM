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

        // true si el DNI existe pero el socio tiene baja lógica (estado = 0)
        public bool EstaDadoDeBaja(string dni)
        {
            if (!mp.ExisteDNI(dni))
            {
                return false;
            }
            BE.Socio socio = mp.BuscarSocio(dni);
            return socio != null && !socio.Estado;
        }

        // Vuelve a dar de alta a un socio con baja lógica: actualiza sus datos,
        // lo deja activo y toma la fecha de hoy como nueva fecha de alta.
        // Se conserva el mismo idSocio, así no se pierde su historial.
        public int ReactivarSocio(BE.Socio datos)
        {
            BE.Socio existente = mp.BuscarSocio(datos.DNI);
            if (existente == null)
            {
                throw new Exception("No existe un socio con ese DNI");
            }
            if (existente.Estado)
            {
                throw new Exception("El socio ya está activo");
            }
            datos.IdSocio = existente.IdSocio;
            datos.Estado = true;
            int fa = mp.ModificarSocio(datos);
            if (fa == 0)
            {
                return 0;
            }
            return mp.RenovarSocio(existente.IdSocio, DateTime.Today);
        }

        public List<BE.Socio> ListarSocio()
        {
            return mp.ListarSocios();
        }
    }
}
