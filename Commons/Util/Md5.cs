/*************************************************************
 * e-Crea
 *************************************************************
 * Este arquivo...
 * 
 *
 * All rights reserved ©.	
 * 
 * Criado por: João
 * Modificado por: 
 * Data da modificação: 
 * Observação: 
 * ***********************************************************
*/

using System;
using System.Text;

namespace Commons.Util
{

    using System.Security.Cryptography;

    public static partial class Util {

        /// <summary>
        /// Classe com funções utilitárias
        /// </summary>
        public static class Md5 {

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entrada"></param>
            /// <returns></returns>
            public static string Codifique(string entrada) {
                return Codifique(Encoding.UTF8.GetBytes(entrada));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entradaBinaria"></param>
            /// <returns></returns>
            public static string Codifique(byte[] entradaBinaria) {
                MD5CryptoServiceProvider provedorMd5 = new MD5CryptoServiceProvider();                
                byte[] stringBinaria = provedorMd5.ComputeHash(entradaBinaria);
                StringBuilder saidaMd5 = new StringBuilder();
                foreach (byte caracter in stringBinaria) {
                    saidaMd5.Append(caracter.ToString("x2").ToLower());
                }
                return saidaMd5.ToString();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="entrada"></param>
            /// <param name="stringMd5"></param>
            /// <returns></returns>
            public static bool Compare(string entrada, string stringMd5) {
                return StringComparer.OrdinalIgnoreCase.Compare(Codifique(entrada), stringMd5) == 0;
            }
        }
    }
}