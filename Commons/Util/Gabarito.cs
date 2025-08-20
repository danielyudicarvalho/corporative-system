// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©. 
//  * 
//  * Criado por: João
// *  Data da criação: 10/09/2015
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

using System;
using System.IO;
using System.Text;

namespace Commons.Util
{

    public static partial class Util {

        /// <summary>
        /// 
        /// </summary>
        public static class Gabarito {

            /// <summary>
            /// 
            /// </summary>
            /// <param name="caminhoArquivo"></param>
            /// <returns></returns>
            public static string Carregar(string caminhoArquivo) {
                StreamReader leitor = null;
                try {
                    leitor = new StreamReader(caminhoArquivo);
                    StringBuilder arquivoLayout = new StringBuilder();
                    while(!leitor.EndOfStream) {
                        arquivoLayout.AppendLine(leitor.ReadLine());
                    }
                    return arquivoLayout.ToString();
                } catch(Exception) {
                    return String.Empty;
                } finally {
                    if (leitor != null)
                        leitor.Close();
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="caminhoArquivo"></param>
            /// <returns></returns>
            public static bool Apagar(string caminhoArquivo) {
                try {
                    File.Delete(caminhoArquivo);                    
                } catch(Exception) {
                    ;
                }
                return File.Exists(caminhoArquivo);                
            }
        }
    }
}
