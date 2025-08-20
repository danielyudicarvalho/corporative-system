/*************************************************************
 * e-Crea
 *************************************************************
 * Este arquivo...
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
using System.Text.RegularExpressions;

namespace Commons.Util
{
    
    public static partial class Util {

        /// <summary>
        /// Classe estática para geração aleatória de senhas.
        /// </summary>
        public static class Senha
        {

            public const string ExpressaoRegularValidacao =
                "^((?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])|(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[^a-zA-Z0-9])|(?=.*?[A-Z])(?=.*?[0-9])(?=.*?[^a-zA-Z0-9])|(?=.*?[a-z])(?=.*?[0-9])(?=.*?[^a-zA-Z0-9])).{8,}$";


            /// <summary>
            /// O tamanho padrão das senhas geradas aleatoriamente.
            /// </summary>
            public const int TAMANHO_PADRAO = 6;

            /// <summary>
            /// Os tipos de caracteres que poderão aparecer em uma senha
            /// gerada aleatoriamente.
            /// </summary>
            [Flags]
            public enum EFormato {
                LETRA_MAIUSCULA = 1,
                LETRA_MINUSCULA = 2,
                NUMERO = 4,
                ESPECIAL = 8
            }

            /// <summary>
            /// Armazena o conjunto de letras minúsculas do alfabeto.
            /// </summary>
            private static char[] LETRAS_MINUSCULAS = { 
                'a','b','c','d','e','f','g','h',
                'i','j','k','l','m','n','o','p',
                'q','r','s','t','u','v','w','x',
                'y','z'
            };

            /// <summary>
            /// Armazena o conjunto de letras maiscúlas do alfabeto.
            /// </summary>
            private static char[] LETRAS_MAIUSCULAS = {
                'A','B','C','D','E','F','G','H',
                'I','J','K','L','M','N','O','P',
                'Q','R','S','T','U','V','W','X',
                'Y','Z'
            };

            /// <summary>
            /// Armazena o conjunto dos digitos do sistema arábico.
            /// </summary>
            private static int[] NUMEROS = { 
                0, 1, 2, 3, 4, 5, 6, 7, 8, 9 
            };

            /// <summary>
            /// Armazena parte do conjunto de caracteres ESPECIAIS do teclado.
            /// </summary>
            private static char[] ESPECIAIS = { 
                '#', '$', '[', '@', '*', '&', '+', '-', '?', '=', '!'
            };

            /// <summary>
            /// Computa/gera aleatoriamente uma senha. O tamanho da senha
            /// será aquele informado na constante Senha.TAMANHO_PADRAO.
            /// </summary>
            /// <returns>Uma senha de Util.Senha.TAMANHO_PADRAO caracteres.</returns>
            public static string Aleatorizar() {
                return Aleatorizar(TAMANHO_PADRAO);
            }

            /// <summary>
            /// Computa uma senha gerada aleatoriamente.
            /// </summary>
            /// <param name="tamanhoSenha">
            /// Corresponde ao número de caracteres desejados para a formação da senha.
            /// Se o parâmetro informado for menor ou igual a zero, será considerado o
            /// tamanho padrão definido pela constante Senha.TAMANHO_PADRAO.
            /// </param>
            /// <returns></returns>
            public static string Aleatorizar(int tamanhoSenha) {
                return Aleatorizar(
                    tamanhoSenha,
                    EFormato.ESPECIAL | 
                    EFormato.LETRA_MAIUSCULA |
                    EFormato.NUMERO
                );
            }

            public static bool Validar(string senha)
            {
                return new Regex(ExpressaoRegularValidacao).Match(senha).Success;
            }

            /// <summary>
            /// Computa uma senha gerada aleatoriamente.
            /// </summary>
            /// <param name="tamanhoSenha">
            /// Corresponde ao número de caracteres desejados para a formação da senha.
            /// Se o parâmetro informado for menor ou igual a zero, será considerado o
            /// tamanho padrão definido pela constante Senha.TAMANHO_PADRAO.
            /// </param>
            /// <param name="formato">Os possíveis formatos de caracteres para a geração. 
            /// </param>
            /// <returns></returns>
            public static string Aleatorizar(int tamanhoSenha, EFormato formato) {
                if (tamanhoSenha <= 0)
                    tamanhoSenha = TAMANHO_PADRAO;
                Random acaso = new Random(DateTime.Now.Millisecond);
                StringBuilder senha = new StringBuilder(tamanhoSenha);
                for (int i = 0; i < senha.Capacity; ) {
                    int tipoCaracter = (int)Math.Pow(2, acaso.Next(4));
                    if ((tipoCaracter & (int)formato) == 0)
                        continue;
                    switch(tipoCaracter) {
                        case (int)EFormato.LETRA_MAIUSCULA:
                            senha.Append(LETRAS_MAIUSCULAS[acaso.Next(LETRAS_MAIUSCULAS.Length)]);
                            i++;
                            break;
                        case (int)EFormato.LETRA_MINUSCULA:
                            senha.Append(LETRAS_MINUSCULAS[acaso.Next(LETRAS_MINUSCULAS.Length)]);
                            i++;
                            break;
                        case (int)EFormato.NUMERO:
                            senha.Append(NUMEROS[acaso.Next(NUMEROS.Length)]);
                            i++;
                            break;
                        case (int)EFormato.ESPECIAL:
                            senha.Append(ESPECIAIS[acaso.Next(ESPECIAIS.Length)]);
                            i++;
                            break;
                    }
                }
                return senha.ToString();            
            }
        }
    }
}