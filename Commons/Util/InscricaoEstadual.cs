/*************************************************************
 * Sistema eCrea
 *************************************************************
 * Este arquivo...
 *  
 * All rights reserved ©.	
 * 
 * Criado por: 
 * Modificado por: 
 * Data da modificação: 
 * Observação: 
 * ***********************************************************
*/

using System;

namespace Commons.Util
{

    public static partial class Util
    {

        public static class InscricaoEstadual
        {

            [Flags]
            public enum Tipo
            {
                PESSOA_JURÍDICA = 1,
                PRODUTOR_RURAL = 2,
                INSCRIÇÃO_SANITÁRIA = 3
            }
                      
            public enum ETipoInscricao
            {
                INSCRIÇÃO_ESTADUAL,
                INSCRIÇÃO_SANITÁRIA
            }

            /// <summary>
            ///Ficha Sanitaria ( IE de Produtor Rural)
            ///MS  IE entre 285000000 e 290000000
            ///
            ///Pessoa Juridica (Frigorifico/Revenda)
            /// MS IE entre 280000000 e 285000000
            /// 
            /// IMPORTANTE: Esta validação não abrange IEs de Unidades IAGRO/Agulha Oficial,
            /// pois estas não são cadastradas na SEFAZ.
            /// Não há validação para este caso.
            /// </summary>
            /// <param name="inscricao"></param>
            /// <param name="tipo"></param>
            /// <returns></returns>
            public static bool Validar(string inscricao, Tipo tipo)
            {
                if (string.IsNullOrEmpty(inscricao))
                    return false;

                int ie;
                if (!int.TryParse(inscricao, out ie))
                    return false;

                //Renato - 23/06/2010 - Adição da Inscrição Sanitária para Produtor por CPF
                //if (ie < 280000000 || ie >= 290000000)
                //    return false;
                if ((ie < 280000000 || ie >= 290000000) && (ie < 820000000 || ie >= 830000000))
                    return false;

                //int[] array = new int[7];
                //for (int i = 2; i < 9; i++)
                //    array[i-2] = int.Parse(inscricao[i].ToString());
                int[] array = new int[9];
                for (int i = 0; i < 9; i++)
                    array[i] = int.Parse(inscricao[i].ToString());

                //int total = ((array[0] * 7) + (array[1] * 6) + (array[2] * 5) + (array[3] * 4) + (array[4] * 3) + (array[5] * 2) + (8 * 8) + (2 * 9)) % 11;
                int total = ((array[0] * 9) + (array[1] * 8) + (array[2] * 7) + (array[3] * 6) + (array[4] * 5) + (array[5] * 4) + (array[6] * 3) + (array[7] * 2)) % 11;
                int digitoVerificador;

                if (total == 0 || total == 1)
                    digitoVerificador = 0;
                else
                    digitoVerificador = 11 - total;

                //if (digitoVerificador != array[6])
                if (digitoVerificador != array[8])
                    return false;

                switch (tipo)
                {
                    case Tipo.PESSOA_JURÍDICA:
                        if (ie >= 280000000 && ie < 285000000)
                            return true;
                        break;
                    case Tipo.PRODUTOR_RURAL:
                        if (ie >= 285000000 && ie < 290000000)
                            return true;
                        break;
                    case Tipo.INSCRIÇÃO_SANITÁRIA:
                        if (ie >= 820000000 && ie <= 830000000)
                            return true;
                        break;
                }
                return false;
            }

            /// <summary>
            /// Método para validar Inscrição estadual passando como parâmetro apenas o número da inscrição.
            /// Validção únicamente do dígito verificador.
            /// </summary>
            /// <param name="inscricao">Inscrição Estadual</param>
            /// <returns></returns>
            public static bool Validar(string inscricao)
            {
                if (string.IsNullOrEmpty(inscricao))
                    return false;

                int ie;
                if (!int.TryParse(inscricao, out ie))
                    return false;

                //Renato - 23/06/2010 - Adição da Inscrição Sanitária para Produtor por CPF
                //if (ie < 280000000 || ie >= 290000000)
                //    return false;
                if ((ie < 280000000 || ie >= 290000000) && (ie < 820000000 || ie >= 830000000))
                    return false;

                //Exceção de faixa numérica para IEs de escritórios e agulhas oficiais da IAGRO.
                if (ie >= 280000010 && ie <= 280000900)
                    return true;

                //int[] array = new int[7];
                //for (int i = 2; i < 9; i++)
                //    array[i - 2] = int.Parse(inscricao[i].ToString());
                int[] array = new int[9];
                for (int i = 0; i < 9; i++)
                    array[i] = int.Parse(inscricao[i].ToString());

                //int total = ((array[0] * 7) + (array[1] * 6) + (array[2] * 5) + (array[3] * 4) + (array[4] * 3) + (array[5] * 2) + (8 * 8) + (2 * 9)) % 11;
                int total = ((array[0] * 9) + (array[1] * 8) + (array[2] * 7) + (array[3] * 6) + (array[4] * 5) + (array[5] * 4) + (array[6] * 3) + (array[7] * 2)) % 11;
                int digitoVerificador;

                if (total == 0 || total == 1)
                    digitoVerificador = 0;
                else
                    digitoVerificador = 11 - total;

                //if (digitoVerificador != array[6])
                if (digitoVerificador != array[8])
                    return false;

                return true;
            }        

            public static ETipoInscricao VerificaTipoInscricao(string inscricao)
            {
                int ie;
                int.TryParse(inscricao, out ie);

                if (ie >= 280000000 && ie < 285000000)
                    return ETipoInscricao.INSCRIÇÃO_ESTADUAL;

                if (ie >= 285000000 && ie < 290000000)
                    return ETipoInscricao.INSCRIÇÃO_ESTADUAL;

                if (ie >= 820000000 && ie <= 830000000)
                    return ETipoInscricao.INSCRIÇÃO_SANITÁRIA;

                return ETipoInscricao.INSCRIÇÃO_ESTADUAL;
            }

            public static string GerarDigitoVerificador(int numeroIS)
            {
                string ISGerada = string.Empty;
                int ISTemporaria = 82000000 + numeroIS;
                int aux = 1;
                int divisor = 10000000;
                int fator = 0, digito = 0, anterior = 0, soma = 0;

                while (aux <= 8)
                {
                    digito = ((ISTemporaria / divisor) - (anterior * 10));
                    anterior = (ISTemporaria / divisor);

                    switch (aux)
                    {
                        case 1: soma += digito * 9; break;
                        case 2: soma += digito * 8; break;
                        case 3: soma += digito * 7; break;
                        case 4: soma += digito * 6; break;
                        case 5: soma += digito * 5; break;
                        case 6: soma += digito * 4; break;
                        case 7: soma += digito * 3; break;
                        case 8: soma += digito * 2; break;
                    }

                    switch (fator)
                    {
                        case 0: fator = 10; break;
                        default: fator *= 10; break;
                    }

                    divisor /= 10;
                    aux += 1;
                }

                if (soma % 11 == 0 || soma % 11 == 1)
                    soma = 0;
                else soma = 11 - (soma % 11);

                ISGerada = ((ISTemporaria * 10) + soma).ToString();

                return ISGerada;

            }

            public static string Formatar(string inscricao) {

                if (string.IsNullOrEmpty(inscricao))
                    return string.Empty;
                
                return string.Format("{0}.{1}.{2}-{3}", inscricao.Substring(0,2), inscricao.Substring(2,3), inscricao.Substring(5,3), inscricao.Substring(8,1));
            }

        }
    }
}
