using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public static class Encriptacion
    {
        // Devuelve el hash SHA-256 en hexadecimal (mayúsculas), igual que
        // CONVERT(nvarchar(64), HASHBYTES('SHA2_256', ...), 2) en SQL Server
        public static string Hashear(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return BitConverter.ToString(bytes).Replace("-", "");
            }
        }
    }
}
