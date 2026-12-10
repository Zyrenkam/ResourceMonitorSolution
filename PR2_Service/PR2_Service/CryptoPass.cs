using System;
using System.Security.Cryptography;
using System.Text;

namespace PR2_Service
{
    internal class CryptoPass
    {
        public static string Encrypt(string plainText)
        {
            // шифрование пароля
            if (string.IsNullOrEmpty(plainText)) return "";

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.LocalMachine);

            return Convert.ToBase64String(encryptedBytes);
        }

        public static string Decrypt(string encryptedText)
        {
            // дешифрование пароля
            if (string.IsNullOrEmpty(encryptedText)) return "";

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.LocalMachine);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch
            {
                return "Ошибка_расшифровки";
            }
        }
    }
}
