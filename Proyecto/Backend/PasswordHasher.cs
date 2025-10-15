using System.Security.Cryptography;
using System.Text;

namespace Proyecto.Backend
{
    public static class PasswordHasher
    {
        /// <summary>
        /// Calcula el hash SHA256 de una contraseña.
        /// </summary>
        /// <param name="password">La contraseña en texto plano.</param>
        /// <returns>Una cadena con el hash en formato hexadecimal.</returns>
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convierte la contraseña en un arreglo de bytes
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

                // Calcula el hash
                byte[] hashBytes = sha256.ComputeHash(passwordBytes);

                // Convierte el arreglo de bytes del hash a una cadena hexadecimal
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    builder.Append(hashBytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
