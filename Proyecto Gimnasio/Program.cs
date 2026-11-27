using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Gimnasio
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Se pide el login y, si el usuario cierra sesión desde el menú, se vuelve a pedir
            while (true)
            {
                GUI_Login login = new GUI_Login();
                if (login.ShowDialog() != DialogResult.OK)
                {
                    break;
                }
                GUI_Inicial inicial = new GUI_Inicial();
                Application.Run(inicial);
                if (!inicial.CerroSesion)
                {
                    break;
                }
            }
        }
    }
}
