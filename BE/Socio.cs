using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Socio
    {
		private int idSocio;

		public int IDSocio
		{
			get { return idSocio; }
			set { idSocio = value; }
		}
		private string nombre;

		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }
		}
		private string apellido;

		public string Apellido
		{
			get { return apellido; }
			set { apellido = value; }
		}
		private string genero;

		public string Genero
		{
			get { return genero; }
			set { genero = value; }
		}
		private int edad;

		public int Edad
		{
			get { return edad; }
			set { edad = value; }
		}
		private string dni;

		public string DNI
		{
			get { return dni; }
			set { dni = value; }
		}
		private string celular;

		public string Celular
		{
			get { return celular; }
			set { celular = value; }
		}
		private MailAddress mail;

		public MailAddress Mail
		{
			get { return mail; }
			set { mail = value; }
		}

		private DateTime fechaAlta;

		public DateTime FechaAlta
		{
			get { return fechaAlta; }
			set { fechaAlta = value; }
		}

		private string estado;

		public string Estado
		{
			get { return estado; }
			set { estado = value; }
		}



	}
}
