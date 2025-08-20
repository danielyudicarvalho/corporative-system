using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Commons.Log;


namespace Commons.Util
{
    public static class Cryptography
    {
        private static byte[] chave = { };
        private static readonly byte[] iv = { 12, 34, 56, 78, 90, 102, 114, 126 };

        private const string chaveCriptografia = "LzTi1&fot#%Mundo";

        //Criptografa o Cookie
        public static string Criptografar(string valor)
        {
            try
            {
                var des = new DESCryptoServiceProvider();
                var ms = new MemoryStream();

                var input = Encoding.UTF8.GetBytes(valor); chave = Encoding.UTF8.GetBytes(chaveCriptografia.Substring(0, 8));

                var cs = new CryptoStream(ms, des.CreateEncryptor(chave, iv), CryptoStreamMode.Write);

                cs.Write(input, 0, input.Length);
                cs.FlushFinalBlock();

                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }
        //Desencriptar o cookie
        public static string Desencriptar(string valor)
        {
            try
            {
                var des = new DESCryptoServiceProvider();
                var ms = new MemoryStream();

                var input = Convert.FromBase64String(valor.Replace(" ", "+"));

                chave = Encoding.UTF8.GetBytes(chaveCriptografia.Substring(0, 8));

                var cs = new CryptoStream(ms, des.CreateDecryptor(chave, iv), CryptoStreamMode.Write);
                cs.Write(input, 0, input.Length);
                cs.FlushFinalBlock();

                return Encoding.UTF8.GetString(ms.ToArray());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }
    }
}
