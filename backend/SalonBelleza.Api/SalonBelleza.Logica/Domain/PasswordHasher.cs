using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace SalonBelleza.Logica.Domain
{
    public static class PasswordHasher
    {
        // SHA256 en hexadecimal (minúsculas), igual que los datos semilla
        public static string Hash(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static bool Verificar(string password, string hashGuardado)
        {
            return Hash(password) == hashGuardado;
        }
    }

}
