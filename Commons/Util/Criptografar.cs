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
namespace Commons.Util
{
    public class Criptografar
    {
        private static readonly string _chave = " 1234567890abcdefghijklmnopqrstuvwxyz@.|";
        private static readonly string _decifragem = " |.@zyxwvutsrqponmlkjihgfedcba0987654321";

        public static string Criptografa(string conteudo)
        {
            var criptografado = string.Empty;

            for (int i = 0; i < conteudo.Length; i++)
            {
                var letra = conteudo.Substring(i, 1);
                var posicaoChave = _chave.IndexOf(letra);
                if (posicaoChave < 0)
                {
                    criptografado += letra;
                }
                else
                {
                    criptografado += _decifragem.Substring(posicaoChave, 1);
                }
            }

            return criptografado;
        }
    }
}

