using System.Security.Cryptography;
using System.Text;

namespace CafeteriaElEspumoso.Utilidades
{
    public static class Seguridad
    {
        /// <summary>Devuelve el hash SHA-256 en hexadecimal mayúscula (64 caracteres),
        /// igual al que guarda la base de datos.</summary>
        public static string CalcularHash(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder resultado = new StringBuilder();

                foreach (byte valor in bytes)
                {
                    resultado.Append(valor.ToString("X2"));
                }

                return resultado.ToString();
            }
        }
    }
}
