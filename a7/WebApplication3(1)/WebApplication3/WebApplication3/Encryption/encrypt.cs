using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Encryption
{
    public class encrypt
    {
        public static string Encrypt(string password)
        {
            if (password == null)
            {
                return "password is empty!";
            }
            MD5 md5 = MD5.Create();
            byte[] pw = md5.ComputeHash(Encoding.Default.GetBytes(password));
            return Convert.ToBase64String(pw);
        }

        static void Main(string[] args)
        {
            Console.Write("Enter a password to encrypt: ");
            string password = Console.ReadLine();
            Console.WriteLine("Encrypted password: " + Encrypt(password));
            Console.ReadKey();
        }
    }

}
