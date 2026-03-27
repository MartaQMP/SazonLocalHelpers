using System.Security.Cryptography;
using System.Text;

namespace SazonLocalHelpers.Helpers
{
    public class HelperAuth
    {
        public static byte[] GenerarSalt()
        {
            byte[] salt = new byte[50];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        public static byte[] EncryptPassword(string password, byte[] salt)
        {
            SHA256 managed = SHA256.Create();
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] combinedBytes = new byte[passwordBytes.Length + salt.Length];
            Buffer.BlockCopy(passwordBytes, 0, combinedBytes, 0, passwordBytes.Length);
            Buffer.BlockCopy(salt, 0, combinedBytes, passwordBytes.Length, salt.Length);
            for (int i = 1; i <= 15; i++)
            {
                combinedBytes = managed.ComputeHash(combinedBytes);
            }
            managed.Clear();
            return combinedBytes;
        }

        public static bool CompararPasswords(byte[] a, byte[] b)
        {
            bool iguales = true;
            if (a.Length != b.Length)
            {
                iguales = false;
            }else
            {
                for (int i = 0; i < a.Length; i++)
                {
                    if (!a[i].Equals(b[i]))
                    {
                        iguales = false;
                        break;
                    }
                }
            }
            return iguales;
        }
    }
}
