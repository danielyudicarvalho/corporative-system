/************************************************************* 
 * * eCrea
 * * ***********************************************************
 * *  Este arquivo ... 
 * * * Criado por: 
 * * Data da Criação: 
 * * Modificado por: 
 * * Data da modificação: 
 * * Observação:  
 * * ************************************************************/

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Commons.Log;


namespace Commons.Util
{
    public static class Funcoes
    {

        /// <summary>
        /// Usa generics para pegar um método da classe
        /// </summary>
        /// <remarks>
        /// <para>Observações : Sem Observações </para>
        /// <para>Criação     : 14/02/2011 --> Renan Siravegna </para>
        /// <para>Alteração   : xx/xx/xxxx --> xxxxx </para>
        /// <para>Descrição   : xxxxx. </para>
        /// </remarks>
        /// <param name="current">Classe que possui o método.</param>
        /// <param name="getterName">Nome do método</param>
        /// <returns></returns> 
        public static object GetMethod(object current, string getterName)
        {
            try
            {
                //Caso possua ponto, é alguma propriedade de outra entidade
                //Então com base nisso, faz um split, pega os nomes e com eles
                //vai pegando os objetos relacionados e quando estiver na ultima
                //propriedade da lista, será a propriedade buscada e retornada.
                if (getterName.Contains('.'))
                {
                    //Armazena aqui cada objeto do relacionamento que o for ler
                    var aux_obj = current;

                    //Relacionamentos
                    var relationships = getterName.Split('.');
                    for (var i = 0; i < relationships.Length; i++)
                    {
                        //Adicionando "get_" caso nao tenha, porque é obrigatório.
                        if (!relationships[i].Contains("get_"))
                            relationships[i] = "get_" + relationships[i];

                        //Caso seja o ultimo, ja retorna o valor do atributo
                        if (i == relationships.Length - 1)
                            return aux_obj.GetType().GetMethod(relationships[i]).Invoke(aux_obj, null);

                        //Caso nao seja o último, é uma entidade de relacionamento. Poe na var auxiliar e passa para o próximo
                        aux_obj = aux_obj.GetType().GetMethod(relationships[i]).Invoke(aux_obj, null);
                    }
                }

                //Caso nao possua ponto, retorna direto o valor da propriedade
                else
                {
                    var cMi = current.GetType().GetMethod(getterName);
                    return cMi.Invoke(current, null);
                }
            }
            catch (Exception)
            { }

            return null;
        }

        public static int DigitoModulo11(long intNumero)
        {

            int[] intPesos = { 2, 3, 4, 5, 6, 7, 8, 9, 2, 3, 4, 5, 6, 7, 8, 9, 2 };
            var strText = intNumero.ToString();
            if (strText.Length > 17)
                throw new Exception("Número não suportado pela função!");
            var intSoma = 0;
            var intIdx = 0;
            for (var intPos = strText.Length - 1; intPos >= 0; intPos--)
            {
                intSoma += Convert.ToInt32(strText[intPos].ToString()) * intPesos[intIdx];
                intIdx++;
            }
            var intResto = intSoma * 10 % 11;
            var intDigito = intResto;
            if (intDigito > 9)
                intDigito = 0;
            return intDigito;
        }

        /// <summary>
        /// Percorre a classe "metaData" casando os campos e os valores dom os da classe "entidade"
        /// </summary>
        /// <param name="entidade">Entidade final, sempre direto da model</param>
        /// <param name="metaData">MetaData da View</param>
        /// <returns>Object da entidade final ja carregada com os campos da metaData</returns>
        public static Object CarregaClasseMetaData(Object entidade, Object metaData)
        {
            //Pegando types e methods da metadata
            var mType = metaData.GetType();
            var mMI = mType.GetMethods();

            foreach (var m in mMI)
            {
                //Pega somente os gets
                if (m.Name.Contains("get_"))
                {
                    var nomeProp = m.Name.Replace("get_", "");
                    var eMI = GetMethodInfo(entidade, "set_" + nomeProp);

                    if (eMI != null)
                    {
                        eMI.Invoke(entidade, new Object[1] { m.Invoke(metaData, null) });
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Usa generics para pegar um método da classe
        /// </summary>
        /// <param name="current">Classe que possui o método.</param>
        /// <param name="getterName">Nome do método</param>
        /// <returns>MethodInfo</returns> 
        public static MethodInfo GetMethodInfo(object entidade, string nomeMeth)
        {
            try
            {
                return entidade.GetType().GetMethod(nomeMeth);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return null;
        }

        public static object InterpretarNomeEnum(Type tipo, string nome)
        {
            return InterpretarNomeEnum(tipo, nome, true);
        }

        public static object InterpretarNomeEnum(Type tipo, string nome, bool upperCase)
        {
            nome = upperCase ? nome.ToUpper() : nome;

            nome = nome.Replace("\"", "_____________");
            nome = nome.Replace(": ", "____________");
            nome = nome.Replace(" / ", "___________");
            nome = nome.Replace(".", "__________");
            nome = nome.Replace(")", "_________");
            nome = nome.Replace(" - ", "________");
            nome = nome.Replace(", ", "_______");
            nome = nome.Replace(") ", "______");
            nome = nome.Replace(" (", "_____");
            nome = nome.Replace("´", "____");
            nome = nome.Replace("-", "___");
            nome = nome.Replace("/", "__");
            nome = nome.Replace(' ', '_');

            return Enum.IsDefined(tipo, nome) ? Enum.Parse(tipo, nome) : null;
        }

        public static int RetornaValorEnum(Type tipo, string nome)
        {
            try
            {
                return Convert.ToInt32(nome);
            }
            catch
            {
                return (int)InterpretarNomeEnum(tipo, nome);
            }
        }

        public static string Formatar(string formato, object arg1)
        {
            try
            {
                return string.Format(formato, arg1);
            }
            catch (Exception)
            {
                return formato ?? string.Empty;
            }
        }

        public static string Formatar(string formato, object arg1, object arg2)
        {
            try
            {
                return string.Format(formato, arg1, arg2);
            }
            catch (Exception)
            {
                return formato ?? string.Empty;
            }
        }

        public static string Formatar(string formato, object arg1, object arg2, object arg3)
        {
            try
            {
                return string.Format(formato, arg1, arg2, arg3);
            }
            catch (Exception)
            {
                return formato ?? string.Empty;
            }
        }

        public static string Formatar(string formato, params object[] argumentos)
        {
            try
            {
                return string.Format(formato, argumentos);
            }
            catch (Exception)
            {
                return formato ?? string.Empty;
            }
        }

        /// <summary>
        /// Metodo para formatar o texto de um enum
        /// </summary>
        /// <param name="nome"> string do enum </param>
        /// <returns></returns>
        public static string FormatarNomeEnum(string nome)
        {
            if (string.IsNullOrEmpty(nome))
                return string.Empty;

            var str = new StringBuilder(nome);

            // Não mudar a ordem
            str = str.Replace("_____________", string.Empty);
            str = str.Replace("____________", ": ");
            str = str.Replace("___________", " / ");
            str = str.Replace("__________", ".");
            str = str.Replace("_________", ")");
            str = str.Replace("________", " - ");
            str = str.Replace("_______", ", ");
            str = str.Replace("______", ") ");
            str = str.Replace("_____", " (");
            str = str.Replace("____", "´");
            str = str.Replace("___", "-");
            str = str.Replace("__", "/");
            //

            for (var j = 0; j < str.Length; j++)
            {
                if (str[j] == '_')
                    str[j] = ' ';
            }

            return str.ToString();
        }

        /// <summary>
        /// Método que formata o CEP
        /// </summary>
        /// <param name="str">CEP contribuinte.</param>
        /// <returns></returns>
        public static string FormatarCep(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return null;

            str = str.RemoveMascara();
            if (str.Length == 8)
                str = str.Substring(0, 2) + "." + str.Substring(2, 3) + "-" + str.Substring(5);

            return str;
        }

        /// <summary>
        /// Método que formata o Número de Telefone
        /// </summary>
        /// <param name="str">Numero Telefone.</param>
        /// <returns></returns>

        public static string FormatarNumeroTelefone(this string str)
        {
            if (str == null)
                return null;

            if (str.Length == 8)
                str = $"{str.Substring(0, 3)}-{str.Substring(3)}";

            if (str.Length == 9)
                str = $"{str.Substring(0, 4)}-{str.Substring(4)}";

            return str;
        }

        /// <summary>
        /// Método que identifica se a string é IE, CPF ou CNPJ e envia para formatação
        /// </summary>
        /// <param name="cnpj_cpf">CNPJ ou CPF do contribuinte.</param>
        /// <returns></returns>
        public static string FormatarIeCpfCnpj(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return null;

            str = str.RemoveMascara();
            str = str.Trim();

            if (str.Length == 9)
                return FormatarIE(str);

            if (str.Length == 11)
                return FormatarCPF(str);

            if (str.Length == 14)
                return FormatarCNPJ(str);

            return str;
        }

        /// <summary>
        /// Método que identifica se a string é IE, CPF ou CNPJ vindo do grande porte e envia para formatação.
        /// O CNPJ / CPF vindo do grande porte é arredondado com zeros, então deve-se identificar se é CPF
        /// ou CNPJ pelo tipo do contribuinte informado no segundo parâmetro.
        /// </summary>
        /// <param name="cnpj_cpf">CNPJ ou CPF do contribuinte.</param>
        /// <param name="tipo">Tipo do contribuinte. F - Física e J - Jurídica</param>
        /// <returns>CNPJ / CPF formatado</returns>
        public static string FormatarIeCpfCnpj(string cnpj_cpf, string tipo)
        {
            if (string.IsNullOrEmpty(cnpj_cpf))
                return cnpj_cpf;

            cnpj_cpf = cnpj_cpf.RemoveMascara();
            cnpj_cpf = tipo == "F" ? cnpj_cpf.Substring(cnpj_cpf.Length - 11, 11) : cnpj_cpf.Substring(cnpj_cpf.Length - 14, 14);

            return FormatarIeCpfCnpj(cnpj_cpf);
        }

        /// <summary>
        /// Método para formatação de CPF
        /// </summary>
        /// <param name="sCPF">CPF a ser formatado</param>
        /// <returns></returns>
        public static string FormatarCPF(this string sCPF)
        {
            if (string.IsNullOrEmpty(sCPF))
                return null;

            sCPF = sCPF.RemoveMascara();
            if (sCPF.Length == 11) return sCPF.Substring(0, 3) + "." + sCPF.Substring(3, 3) + "." + sCPF.Substring(6, 3) + "-" + sCPF.Substring(9, 2);

            return sCPF;
        }

        /// <summary>
        /// Método para formatação de Nº de protocolo
        /// </summary>
        /// <param name="sNumeroProtocolo">Nº de protocolo a ser formatado</param>
        /// <returns></returns>
        public static string FormatarProtocolo(this string sNumeroProtocolo)
        {
            if (string.IsNullOrEmpty(sNumeroProtocolo)) return null;

            sNumeroProtocolo = sNumeroProtocolo.RemoveMascara();
            if (sNumeroProtocolo.Length == 11) return sNumeroProtocolo.Substring(0, 4) + "/" + sNumeroProtocolo.Substring(4, 6) + "-" + sNumeroProtocolo.Substring(10, 1);

            return sNumeroProtocolo;
        }

        /// <summary>
        /// Método para formatação de Nº de RA
        /// </summary>
        /// <param name="sNumeroProtocolo">Nº de Ra a ser formatado</param>
        /// <returns></returns>
        public static string FormatarRA(this string sNumeroRa)
        {
            if (string.IsNullOrEmpty(sNumeroRa)) return null;

            sNumeroRa = sNumeroRa.RemoveMascara();
            if (sNumeroRa.Length == 14) return sNumeroRa.Substring(0, 4) + "/" + sNumeroRa.Substring(4, 4) + "/" + sNumeroRa.Substring(8, 6);
            return sNumeroRa;
        }

        /// <summary>
        /// Método para formatação de CNPJ
        /// </summary>
        /// <param name="sCNPJ">CNPJ a ser formatado</param>
        /// <returns></returns>
        public static string FormatarCNPJ(this string sCNPJ)
        {
            if (string.IsNullOrEmpty(sCNPJ)) return null;

            sCNPJ = sCNPJ.RemoveMascara();
            if (sCNPJ.Length == 14) return sCNPJ.Substring(0, 2) + "." + sCNPJ.Substring(2, 3) + "." + sCNPJ.Substring(5, 3) + "/" + sCNPJ.Substring(8, 4) + "-" + sCNPJ.Substring(12, 2);

            return sCNPJ;
        }

        /// <summary>
        /// Método para formatação de IE
        /// </summary>
        /// <param name="sIE">Inscrição Estadual a ser formatada</param>
        /// <returns></returns>
        public static string FormatarIE(string sIE)
        {
            if (string.IsNullOrWhiteSpace(sIE)) return sIE;

            sIE = sIE.RemoveMascara();
            if (sIE.Length == 9) return sIE.Substring(0, 2) + "." + sIE.Substring(2, 3) + "." + sIE.Substring(5, 3) + "-" + sIE.Substring(8, 1);

            return sIE;
        }

        public static string FormatarRG(this string rg)
        {
            var rgformatado = string.Empty;
            if (!string.IsNullOrWhiteSpace(rg))
                rgformatado = rg.Substring(0, 2) + "." + rg.Substring(2, 3) + "." + rg.Substring(5, 3) + "-" + rg.Substring(8, 1).ToUpper();

            return rgformatado;
        }

        public static string FormatarTituloEleitoral(this string titulo)
        {
            var tituloformatado = string.Empty;
            if (!string.IsNullOrWhiteSpace(titulo))
                tituloformatado = titulo.Substring(0, 2) + "." + titulo.Substring(2, 3) + "." + titulo.Substring(5, 3) + "-" + titulo.Substring(8, 1).ToUpper();

            return tituloformatado;
        }

        /// <summary>
        /// Método para formatação de placa nacional
        /// </summary>
        /// <param name="sCPF">Placa a ser formatada</param>
        /// <returns></returns>
        public static string FormatarPlacaNacional(string sPlaca)
        {
            if (sPlaca.Length == 7)
                return sPlaca.Substring(0, 3) + "-" + sPlaca.Substring(3, 4);
            return sPlaca;
        }

        public static bool ValidarCpfCnpj(this string sNumero)
        {
            if (string.IsNullOrEmpty(sNumero)) return false;

            if (sNumero.RemoveMascara().Length != 11 && sNumero.RemoveMascara().Length != 14) return false;

            if (sNumero.RemoveMascara().Length == 11) return ValidarCPF(sNumero);

            return ValidarCNPJ(sNumero);
        }

        public static bool ValidarCNPJ(string CNPJ)
        {
            if (string.IsNullOrEmpty(CNPJ))
            {
                return false;
            }

            var regEx =
                new Regex(
                @"^\d{14}|(\d{2}(.\d{3}){2}/\d{4}-\d{2})$",
                RegexOptions.IgnoreCase |
                RegexOptions.Singleline);

            if (!regEx.IsMatch(CNPJ))
            {
                return false;
            }
            var fmtCnpj = CNPJ.Replace(".", "").Replace("/", "").Replace("-", "");
            if (fmtCnpj.Equals("00000000000000") || fmtCnpj.Length != 14)
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtCnpj.Substring(0, 1)) * 5;
            total += int.Parse(fmtCnpj.Substring(1, 1)) * 4;
            total += int.Parse(fmtCnpj.Substring(2, 1)) * 3;
            total += int.Parse(fmtCnpj.Substring(3, 1)) * 2;
            total += int.Parse(fmtCnpj.Substring(4, 1)) * 9;
            total += int.Parse(fmtCnpj.Substring(5, 1)) * 8;
            total += int.Parse(fmtCnpj.Substring(6, 1)) * 7;
            total += int.Parse(fmtCnpj.Substring(7, 1)) * 6;
            total += int.Parse(fmtCnpj.Substring(8, 1)) * 5;
            total += int.Parse(fmtCnpj.Substring(9, 1)) * 4;
            total += int.Parse(fmtCnpj.Substring(10, 1)) * 3;
            total += int.Parse(fmtCnpj.Substring(11, 1)) * 2;
            digitoVerificador = total % 11;
            if (digitoVerificador < 2)
            {
                digitoVerificador = 0;
            }
            else
            {
                digitoVerificador = 11 - digitoVerificador;
            }

            if (int.Parse(fmtCnpj.Substring(12, 1)) != digitoVerificador)
            {
                return false;
            }
            total = 0;
            digitoVerificador = 0;
            total += int.Parse(fmtCnpj.Substring(0, 1)) * 6;
            total += int.Parse(fmtCnpj.Substring(1, 1)) * 5;
            total += int.Parse(fmtCnpj.Substring(2, 1)) * 4;
            total += int.Parse(fmtCnpj.Substring(3, 1)) * 3;
            total += int.Parse(fmtCnpj.Substring(4, 1)) * 2;
            total += int.Parse(fmtCnpj.Substring(5, 1)) * 9;
            total += int.Parse(fmtCnpj.Substring(6, 1)) * 8;
            total += int.Parse(fmtCnpj.Substring(7, 1)) * 7;
            total += int.Parse(fmtCnpj.Substring(8, 1)) * 6;
            total += int.Parse(fmtCnpj.Substring(9, 1)) * 5;
            total += int.Parse(fmtCnpj.Substring(10, 1)) * 4;
            total += int.Parse(fmtCnpj.Substring(11, 1)) * 3;
            total += int.Parse(fmtCnpj.Substring(12, 1)) * 2;
            digitoVerificador = total % 11;
            if (digitoVerificador < 2)
            {
                digitoVerificador = 0;
            }
            else
            {
                digitoVerificador = 11 - digitoVerificador;
            }
            if (int.Parse(fmtCnpj.Substring(13, 1)) != digitoVerificador)
            {
                return false;
            }
            return true;
        }

        public static bool EhIgual(this string palavra, string comparacao)
        {
            if (string.IsNullOrEmpty(palavra) && string.IsNullOrEmpty(comparacao)) return true;

            if (string.IsNullOrEmpty(palavra) || string.IsNullOrEmpty(comparacao)) return false;

            return palavra.Trim().Equals(comparacao.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static bool EhMatriz(string CNPJ)
        {
            if (string.IsNullOrEmpty(CNPJ))
                return false;

            CNPJ = CNPJ.RemoveMascara();

            if (CNPJ.Length != 14)
                return false;

            if (CNPJ.Substring(8, 4) == "0001")
                return true;

            return false;
        }

        public static bool ValidarCPF(this string CPF)
        {
            if (string.IsNullOrEmpty(CPF))
            {
                return false;
            }

            var regEx =
                new Regex(
                @"^\d{11}|((\d{3}.){2}\d{3}-\d{2})$",
                RegexOptions.IgnoreCase |
                RegexOptions.Singleline);

            if (!regEx.IsMatch(CPF))
            {
                return false;
            }
            var fmtCpf = CPF.Replace(".", "").Replace("-", "");
            if (fmtCpf.Equals("00000000000") || fmtCpf.Length != 11)
            {
                return false;
            }
            switch (CPF)
            {
                case "00000000000":
                case "11111111111":
                case "22222222222":
                case "33333333333":
                case "44444444444":
                case "55555555555":
                case "66666666666":
                case "77777777777":
                case "88888888888":
                case "99999999999": //Removido pois este cpf é o ADMINISTRADOR do sistema, ou seja, é um cpf VÁLIDO.
                    return false;
            }

            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtCpf.Substring(0, 1)) * 10;
            total += int.Parse(fmtCpf.Substring(1, 1)) * 9;
            total += int.Parse(fmtCpf.Substring(2, 1)) * 8;
            total += int.Parse(fmtCpf.Substring(3, 1)) * 7;
            total += int.Parse(fmtCpf.Substring(4, 1)) * 6;
            total += int.Parse(fmtCpf.Substring(5, 1)) * 5;
            total += int.Parse(fmtCpf.Substring(6, 1)) * 4;
            total += int.Parse(fmtCpf.Substring(7, 1)) * 3;
            total += int.Parse(fmtCpf.Substring(8, 1)) * 2;
            digitoVerificador = total % 11;
            if (digitoVerificador < 2)
            {
                digitoVerificador = 0;
            }
            else
            {
                digitoVerificador = 11 - digitoVerificador;
            }

            if (int.Parse(fmtCpf.Substring(9, 1)) != digitoVerificador)
            {
                return false;
            }
            total = 0;
            digitoVerificador = 0;
            total += int.Parse(fmtCpf.Substring(0, 1)) * 11;
            total += int.Parse(fmtCpf.Substring(1, 1)) * 10;
            total += int.Parse(fmtCpf.Substring(2, 1)) * 9;
            total += int.Parse(fmtCpf.Substring(3, 1)) * 8;
            total += int.Parse(fmtCpf.Substring(4, 1)) * 7;
            total += int.Parse(fmtCpf.Substring(5, 1)) * 6;
            total += int.Parse(fmtCpf.Substring(6, 1)) * 5;
            total += int.Parse(fmtCpf.Substring(7, 1)) * 4;
            total += int.Parse(fmtCpf.Substring(8, 1)) * 3;
            total += int.Parse(fmtCpf.Substring(9, 1)) * 2;
            digitoVerificador = total % 11;
            if (digitoVerificador < 2)
            {
                digitoVerificador = 0;
            }
            else
            {
                digitoVerificador = 11 - digitoVerificador;
            }
            if (int.Parse(fmtCpf.Substring(10, 1)) != digitoVerificador)
            {
                return false;
            }
            return true;
        }


        public static bool ValidarPlacaVeiculo(this string placa)
        {
            var str = placa.RemoveMascara();

            if (string.IsNullOrEmpty(str)) return false;

            if (str.Length != 7) return false;

            if (!Regex.IsMatch(str.Substring(0, 3), "[A-Z]"))
                return false;

            if (!Regex.IsMatch(str.Substring(3, 1), "[0-9]"))
                return false;

            if (!Regex.IsMatch(str.Substring(4, 1), "[A-Z0-9]"))
                return false;

            return Regex.IsMatch(str.Substring(5, 2), "[0-9]");
        }

        public static bool ValidarTituloEleitor(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo)) //Validação do preenchimento
            {
                return false; //Caso não seja informado o Título
            }

            long a;

            if (!long.TryParse(titulo, out a))
            {
                return false;
            }


            if (titulo.Length < 12)
            {
                //Completar 12 dígitos             
                titulo = "000000000000" + titulo;
                titulo = titulo.Substring(titulo.Length - 12);
            }
            else if (titulo.Length > 12)
            {
                return false; //Caso tenha mais que 12 dígitos
            }

            try
            {
                var qDig = titulo.Length - 1;

                //Gravar posição dos caracteres
                var dig1 = int.Parse(titulo.Substring(qDig - 11, 1));
                var dig2 = int.Parse(titulo.Substring(qDig - 10, 1));
                var dig3 = int.Parse(titulo.Substring(qDig - 9, 1));
                var dig4 = int.Parse(titulo.Substring(qDig - 8, 1));
                var dig5 = int.Parse(titulo.Substring(qDig - 7, 1));
                var dig6 = int.Parse(titulo.Substring(qDig - 6, 1));
                var dig7 = int.Parse(titulo.Substring(qDig - 5, 1));
                var dig8 = int.Parse(titulo.Substring(qDig - 4, 1));
                var dig9 = int.Parse(titulo.Substring(qDig - 3, 1));
                var dig10 = int.Parse(titulo.Substring(qDig - 2, 1));
                var dig11 = int.Parse(titulo.Substring(qDig - 1, 1));
                var dig12 = int.Parse(titulo.Substring(qDig, 1));


                var estado = titulo.Substring(titulo.Length - 4, 2);

                var exce = estado.Equals("01") || estado.Equals("02");




                //Cálculo para o primeiro dígito validador
                var dv1 = dig1 * 2 + dig2 * 3 + dig3 * 4 + dig4 * 5 + dig5 * 6 +
                          dig6 * 7 + dig7 * 8 + dig8 * 9;
                dv1 = dv1 % 11;

                if (dv1 == 10)
                {
                    dv1 = 0; //Se o resto for igual a 10, dv1 igual a zero
                }

                //Cálculo para o segundo dígito validador
                var dv2 = dig9 * 7 + dig10 * 8 + dv1 * 9;
                dv2 = dv2 % 11;

                if (dv2 == 10)
                {
                    dv2 = 0; //Se o resto for igual a 10, dv1 igual a zero
                }

                //Validação dos dígitos validadores, após o cálculo realizado

                var retorno = dig11 == dv1 && dig12 == dv2;

                if (!retorno && exce) return true;

                return retorno;

            }
            catch (Exception ex)
            {

                new NLogLogger().Error(ex);
                return false;
            }

        }

        public static bool ValidarTituloEleitor2(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo)) //Validação do preenchimento
            {
                return false; //Caso não seja informado o Título
            }

            long a;

            if (!long.TryParse(titulo, out a))
            {
                return false;
            }


            if (titulo.Length < 12)
            {
                //Completar 12 dígitos             
                titulo = "000000000000" + titulo;
                titulo = titulo.Substring(titulo.Length - 12);
            }
            else if (titulo.Length > 12)
            {
                return false; //Caso tenha mais que 12 dígitos
            }

            try
            {
                var qDig = titulo.Length - 1;

                //Gravar posição dos caracteres
                var dig1 = int.Parse(titulo.Substring(qDig - 11, 1));
                var dig2 = int.Parse(titulo.Substring(qDig - 10, 1));
                var dig3 = int.Parse(titulo.Substring(qDig - 9, 1));
                var dig4 = int.Parse(titulo.Substring(qDig - 8, 1));
                var dig5 = int.Parse(titulo.Substring(qDig - 7, 1));
                var dig6 = int.Parse(titulo.Substring(qDig - 6, 1));
                var dig7 = int.Parse(titulo.Substring(qDig - 5, 1));
                var dig8 = int.Parse(titulo.Substring(qDig - 4, 1));
                var dig9 = int.Parse(titulo.Substring(qDig - 3, 1));
                var dig10 = int.Parse(titulo.Substring(qDig - 2, 1));
                var dig11 = int.Parse(titulo.Substring(qDig - 1, 1));
                var dig12 = int.Parse(titulo.Substring(qDig, 1));


                var estado = titulo.Substring(titulo.Length - 4, 2);

                var exce = estado.Equals("01") || estado.Equals("02");


                //Cálculo para o primeiro dígito validador
                var dv1 = dig1 * 2 + dig2 * 3 + dig3 * 4 + dig4 * 5 + dig5 * 6 +
                          dig6 * 7 + dig7 * 8 + dig8 * 9;
                var resto = dv1 % 11;


                if (resto == 0)
                {
                    dv1 = exce ? 1 : 0;
                }
                else
                {
                    if (resto == 1)
                    {
                        dv1 = 0;
                    }
                    else
                    {
                        dv1 = 11 - resto;
                    }
                }

                //if (dv1 == 10)
                //{
                //    dv1 = 0; //Se o resto for igual a 10, dv1 igual a zero
                //}

                //Cálculo para o segundo dígito validador
                var dv2 = dig9 * 7 + dig10 * 8 + dv1 * 9;

                resto = dv2 % 11;


                switch (resto)
                {
                    case 0:
                        dv2 = exce ? 1 : 0;
                        break;
                    case 1:
                        dv2 = 0;
                        break;
                    default:
                        dv2 = 11 - resto;
                        break;
                }



                //if (dv2 == 10)
                //{
                //    dv2 = 0; //Se o resto for igual a 10, dv1 igual a zero
                //}

                //Validação dos dígitos validadores, após o cálculo realizado
                return dig11 == dv1 && dig12 == dv2;

            }
            catch (Exception ex)
            {

                new NLogLogger().Error(ex);
                return false;
            }

        }

        public static bool ValidaEmail(this string inputEmail)
        {
            try
            {
                var valido = Regex.IsMatch(inputEmail, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
                //if (valido)
                //{
                //    MailAddress mailAddress = new MailAddress(inputEmail);
                //    valido = Uri.CheckHostName(mailAddress.Host) != UriHostNameType.Unknown && Dns.GetHostEntry(mailAddress.Host) != null;
                //}

                return valido;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool ValidaTelefone(string inputTelefone)
        {
            try
            {
                return Regex.IsMatch(inputTelefone, @"^[0-9]{0,3}[0-9]{4,5}[0-9]{4}$") || Regex.IsMatch(inputTelefone, @"^[(]?[0-9]{0,3}[)]?[0-9]{4,5}[-]?[0-9]{4}$");
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// Danielli - Adaptação do Código de http://blog.lfgsistemas.com/?tag=enum
        /// para trazer o campo Description de um Enum passando o Enum e o código de identificação desejado
        /// </summary>
        /// <param name="elemento"></param>
        /// <returns></returns>
        public static string DescricaoEnum(Type enumerador, long codigo)
        {
            var enumValores = Enum.GetValues(enumerador);

            foreach (Enum elemento in enumValores)
            {
                if (Convert.ToInt64(elemento) == codigo)
                {
                    var infoElemento = elemento.GetType().GetField(elemento.ToString());
                    var atributos = (DescriptionAttribute[])infoElemento.GetCustomAttributes(typeof(DescriptionAttribute), false);

                    if (atributos.Length > 0)
                    {
                        if (atributos[0].Description != null)
                            return atributos[0].Description;
                        return string.Empty;
                    }

                    return elemento.ToString();
                }
            }
            return "";
        }

        /// <summary>
        /// Adaptação do Código de http://blog.lfgsistemas.com/?tag=enum
        /// para trazer o campo Description de um Enum passando o Enum e o código de identificação desejado
        /// </summary>
        /// <param name="elemento"></param>
        /// <returns></returns>
        public static string DescricaoEnum(Type enumerador, string codigo)
        {
            var enumValores = Enum.GetValues(enumerador);

            foreach (Enum elemento in enumValores)
            {
                if (elemento.ToString() == codigo)
                {
                    var infoElemento = elemento.GetType().GetField(elemento.ToString());
                    var atributos = (DescriptionAttribute[])infoElemento.GetCustomAttributes(typeof(DescriptionAttribute), false);

                    if (atributos.Length > 0)
                    {
                        if (atributos[0].Description != null)
                            return atributos[0].Description;
                        return string.Empty;
                    }
                    return elemento.ToString();
                }
            }
            return "";
        }

        /// <summary>
        /// Retorna a descrição de um enum.
        /// </summary>
        /// <param name="elemento"></param>
        /// <returns></returns>
        public static string DescricaoEnum(Enum elemento)
        {
            var infoElemento = elemento.GetType().GetField(elemento.ToString());
            var atributos = (DescriptionAttribute[])infoElemento.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (atributos.Length > 0)
            {
                if (atributos[0].Description != null)
                    return atributos[0].Description;
                return string.Empty;
            }
            return elemento.ToString();
        }

        /// <summary>
        /// Retorna a lista de enumeradores.
        /// </summary>
        /// <param name="enumerador"></param>
        /// <returns></returns>
        public static IList ListaElementosEnum(Type enumerador, bool adicionaSelecione)
        {
            var lista = new ArrayList();

            if (adicionaSelecione)
                lista.Add(new KeyValuePair<string, string>("", "Selecione..."));

            if (enumerador != null)
            {
                var enumValores = Enum.GetValues(enumerador);
                foreach (Enum valor in enumValores)
                    lista.Add(new KeyValuePair<int, string>(Convert.ToInt32(valor), DescricaoEnum(valor)));
            }
            return lista;
        }

        /// <summary>
        /// Retorna a lista de chave/valor para ser usada tanto em dropDownList e checkBoxList.
        /// </summary>
        /// <param name="enumerador"></param>
        /// <returns></returns>
        public static List<KeyValueHelper> ListaKeyValueOrder(Type enumerador, bool adicionaSelecione)
        {
            var listaKeyValue = new List<KeyValueHelper>();

            if (enumerador != null)
            {
                var enumValores = Enum.GetValues(enumerador);
                foreach (Enum valor in enumValores)
                    listaKeyValue.Add(new KeyValueHelper(Convert.ToInt32(valor), DescricaoEnum(valor)));
                listaKeyValue = listaKeyValue.OrderBy(p => p.text).ToList();
            }

            if (adicionaSelecione)
                listaKeyValue.Insert(0, new KeyValueHelper(null, "Selecione..."));

            return listaKeyValue;
        }

        /// <summary>
        /// Danielli - Retorna a lista de enumeradores.
        /// </summary>
        /// <param name="enumerador"></param>
        /// <returns></returns>
        public static int RetornaValorEnumDescricao(Type enumerador, string descricao)
        {
            if (enumerador != null)
            {
                var enumValores = Enum.GetValues(enumerador);
                foreach (Enum valor in enumValores)
                {
                    if (DescricaoEnum(valor).Trim() == descricao.Trim())
                        return Convert.ToInt32(valor);
                }

            }
            return 0;
        }

        public static string VerificaVazio(Object value, string casoVazio)
        {
            var valor = Convert.ToString(value);
            if (!string.IsNullOrEmpty(valor))
                return valor;
            return casoVazio;
        }

        public static string TiraAcentos(string texto)
        {
            const string comAcentos = "!@#$%¨&*()-?:{}][ÄÅÁÂÀÃäáâàãÉÊËÈéêëèÍÎÏÌíîïìÖÓÔÒÕöóôòõÜÚÛüúûùÇç";
            const string semAcentos = "_________________AAAAAAaaaaaEEEEeeeeIIIIiiiiOOOOOoooooUUUuuuuCc";
            for (var i = 0; i < comAcentos.Length; i++)
                texto = texto.Replace(comAcentos[i].ToString(), semAcentos[i].ToString()).Trim();

            return texto;
        }

        public static DateTime? CDataHora(DateTime? data)
        {
            DateTime? dataHora;
            if (data.HasValue)
                dataHora = Convert.ToDateTime($"{data:dd/MM/yyyy}" + " " + $"{DateTime.Now:HH:mm:ss}");
            else
                dataHora = null;
            return dataHora;
        }

        /// <summary>
        /// Calculo de prazo de trabalho baseado em horas (SLA)
        /// </summary>
        /// <param name="dataInicial">Data de inicio</param>
        /// <param name="horas">Quantidade de horas exigidas para o trabalho </param>
        /// <param name="inicioTurno">Inicio do turno</param>
        /// <param name="finalTurno">Final do turno </param>
        /// <param name="feriados">Lista com os feriados </param>
        /// <returns></returns>
        public static DateTime CalculaPrazo(DateTime dataInicial, double horas, TimeSpan inicioTurno, TimeSpan finalTurno, List<DateTime> feriados)
        {
            var pInicioTurno = new DateTime(1900, 1, 1).Add(inicioTurno);
            var pFinalTurno = new DateTime(1900, 1, 1).Add(finalTurno);

            var resultado = dataInicial;
            var horasADescontar = horas;
            var horasTrabalhadasPorDia = pFinalTurno.Subtract(pInicioTurno).TotalHours;

            //Se inicio ou fim estiver fora do turno de trabalho
            //Se for antes de começar a trabalhar, incremento as horas
            if (new DateTime(pInicioTurno.Year, pInicioTurno.Month, pInicioTurno.Day, resultado.Hour, resultado.Minute, resultado.Second) < pInicioTurno)
                resultado = new DateTime(resultado.Year, resultado.Month, resultado.Day, pInicioTurno.Hour, pInicioTurno.Minute, pInicioTurno.Second);

            //se for depois de terminar o turno, jogo pro início do dia seguinte
            if (new DateTime(pFinalTurno.Year, pFinalTurno.Month, pFinalTurno.Day, resultado.Hour, resultado.Minute, resultado.Second) > pFinalTurno)
                resultado = new DateTime(resultado.Year, resultado.Month, resultado.Day, pInicioTurno.Hour, pInicioTurno.Minute, pInicioTurno.Second).AddDays(1);

            while (horasADescontar > -1)
            {
                //Se o primeiro dia é sábado, domingo ou feriado, jogo a data para o inicio do próximo dia útil, para começar a contar
                if (horasADescontar == horas && (resultado.DayOfWeek == DayOfWeek.Saturday || resultado.DayOfWeek == DayOfWeek.Sunday || feriados.Contains(resultado)))
                {
                    var dataAux = resultado.AddDays(1);
                    resultado = new DateTime(dataAux.Year, dataAux.Month, dataAux.Day, pInicioTurno.Hour, pInicioTurno.Minute, pInicioTurno.Second);
                }
                //Se é sábado, domingo ou feriado, ando um dia pra frente
                else if (horasADescontar < horas && (resultado.DayOfWeek == DayOfWeek.Saturday || resultado.DayOfWeek == DayOfWeek.Sunday || feriados.Contains(resultado)))
                {
                    resultado = resultado.AddDays(1);
                }
                //se for dia normal, e quiser adicionar um tempo inferior ao turno de trabalho
                else if (horasADescontar > 0 && horasADescontar < horasTrabalhadasPorDia)
                {
                    var dataAux = resultado.AddHours(horasADescontar);
                    // se o tempo estourar o final do turno
                    if (new DateTime(1900, 1, 1, dataAux.Hour, dataAux.Minute, dataAux.Second) > pFinalTurno)
                    {
                        var aux = pFinalTurno.Subtract(new DateTime(1900, 1, 1, resultado.Hour, resultado.Minute, resultado.Second)).TotalHours;
                        horasADescontar -= aux;
                        resultado = new DateTime(resultado.Year, resultado.Month, resultado.Day, pInicioTurno.Hour, pInicioTurno.Minute, pInicioTurno.Second).AddDays(1);
                    }
                    else
                    {
                        resultado = resultado.AddHours(horasADescontar);
                        horasADescontar = 0;
                    }
                }
                //Ou se quiser adicionar um dia útil (X horas trabalhadas = 1 dia útil)
                else if (horasADescontar > 0)
                {
                    resultado = resultado.AddDays(1);
                    horasADescontar -= horasTrabalhadasPorDia;
                }
                //Se a data final for no fim de semana ou feriado
                else if (horasADescontar == 0)
                {
                    while (resultado.DayOfWeek == DayOfWeek.Saturday || resultado.DayOfWeek == DayOfWeek.Sunday || feriados.Contains(resultado))
                    {
                        resultado = resultado.AddDays(1);
                    }
                    horasADescontar = -1;
                }
            }

            return resultado;
        }

        public static bool ValidarPlacaNacional(string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (value.Length != 7)
                return false;

            //Regex regex = new Regex(@"^[a-zA-Z]{3}\-\d{4}$");
            var regex = new Regex(@"^[a-zA-Z]{3}\d{4}$");

            if (regex.IsMatch(value))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Valida Placa Estrangeira (7 digitos)
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool ValidarPlacaEstrangeira(string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            if (value.Length != 7)
                return false;

            var regex = new Regex(@"\d{7}$");

            if (regex.IsMatch(value))
            {
                return true;
            }

            return false;
        }

        public static bool ValidarIE(this string IE, string UF)
        {
            switch (UF.ToUpper())
            {
                case "EX":
                    return true;

                case "AC":
                    return ValidarIE_AC(IE);
                case "AL":
                    return ValidarIE_AL(IE);
                case "AP":
                    return ValidarIE_AP(IE);
                case "AM":
                    return ValidarIE_AM(IE);
                case "BA":
                    return ValidarIE_BA(IE);
                case "CE":
                    return ValidarIE_CE(IE);
                case "DF":
                    return ValidarIE_DF(IE);
                case "ES":
                    return ValidarIE_ES(IE);
                case "GO":
                    return ValidarIE_GO(IE);
                case "MA":
                    return ValidarIE_MA(IE);
                case "MT":
                    return ValidarIE_MT(IE);
                case "MS":
                    return ValidarIE_MS(IE);
                case "MG":
                    return ValidarIE_MG(IE);
                case "PA":
                    return ValidarIE_PA(IE);
                case "PB":
                    return ValidarIE_PB(IE);
                case "PR":
                    return ValidarIE_PR(IE);
                case "PE":
                    return ValidarIE_PE(IE);
                case "PI":
                    return ValidarIE_PI(IE);
                case "RJ":
                    return ValidarIE_RJ(IE);
                case "RN":
                    return ValidarIE_RN(IE);
                case "RS":
                    return ValidarIE_RS(IE);
                case "RO":
                    return ValidarIE_RO(IE);
                case "RR":
                    return ValidarIE_RR(IE);
                case "SC":
                    return ValidarIE_SC(IE);
                case "SP":
                    return ValidarIE_SP(IE);
                case "SE":
                    return ValidarIE_SE(IE);
                case "TO":
                    return ValidarIE_TO(IE);

                default:
                    throw new System.Exception("Chamada ao validador de IE com sigla de Estado incorreta");
            }
        }

        #region validar IE dos Estados

        internal static bool ValidarIE_AC(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 01.004.823/001-12
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,13}|(\d{2}(\.\d{3}){2}/\d{3}-\d{2})$",
                @"^\d{1,13}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace(".", "").Replace("/", "").Replace("-", "")).ToString("0000000000000");
            var fmtIE = long.Parse(IE).ToString("0000000000000");

            if (fmtIE.Equals("0000000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 4;
            total += int.Parse(fmtIE.Substring(1, 1)) * 3;
            total += int.Parse(fmtIE.Substring(2, 1)) * 2;
            total += int.Parse(fmtIE.Substring(3, 1)) * 9;
            total += int.Parse(fmtIE.Substring(4, 1)) * 8;
            total += int.Parse(fmtIE.Substring(5, 1)) * 7;
            total += int.Parse(fmtIE.Substring(6, 1)) * 6;
            total += int.Parse(fmtIE.Substring(7, 1)) * 5;
            total += int.Parse(fmtIE.Substring(8, 1)) * 4;
            total += int.Parse(fmtIE.Substring(9, 1)) * 3;
            total += int.Parse(fmtIE.Substring(10, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(11, 1)))
            {
                return false;
            }

            total = 0;
            digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 5;
            total += int.Parse(fmtIE.Substring(1, 1)) * 4;
            total += int.Parse(fmtIE.Substring(2, 1)) * 3;
            total += int.Parse(fmtIE.Substring(3, 1)) * 2;
            total += int.Parse(fmtIE.Substring(4, 1)) * 9;
            total += int.Parse(fmtIE.Substring(5, 1)) * 8;
            total += int.Parse(fmtIE.Substring(6, 1)) * 7;
            total += int.Parse(fmtIE.Substring(7, 1)) * 6;
            total += int.Parse(fmtIE.Substring(8, 1)) * 5;
            total += int.Parse(fmtIE.Substring(9, 1)) * 4;
            total += int.Parse(fmtIE.Substring(10, 1)) * 3;
            total += int.Parse(fmtIE.Substring(11, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(12, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_AL(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 240000048
            var regEx =
                new System.Text.RegularExpressions.Regex(
                @"^24\d{7}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = IE;

            /*
                if (fmtIE.Equals("000000000"))
                {
                    return false;
                }
                */
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            total *= 10;
            digitoVerificador = total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_AP(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 030123459
            var regEx =
                new System.Text.RegularExpressions.Regex(
                @"^0?3\d{7}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            int p = 0, d = 0;
            if (int.Parse(fmtIE.Substring(0, 8)) >= 03000001 &&
                int.Parse(fmtIE.Substring(0, 8)) <= 03017000)
            {
                p = 5;
                d = 0;
            }
            if (int.Parse(fmtIE.Substring(0, 8)) >= 03017001 &&
                int.Parse(fmtIE.Substring(0, 8)) <= 03019022)
            {
                p = 9;
                d = 1;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            total += p;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador == 10)
            {
                digitoVerificador = 0;
            }
            else if (digitoVerificador == 11)
            {
                digitoVerificador = d;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_AM(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 030123459
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,9}|\d{2}(\.\d{3}){2}-\d$",
                @"^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            if (total < 11)
            {
                digitoVerificador = 11 - total;
            }
            else
            {
                digitoVerificador = total % 11;
                if (digitoVerificador <= 1)
                {
                    digitoVerificador = 0;
                }
                else
                {
                    digitoVerificador = 11 - digitoVerificador;
                }
            }
            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_BA(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 123456-63, 50847204
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,8}|(\d{6}-\d{2})$",
                @"^\d{1,8}|^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            if (IE.Length == 9)
            {
                //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("00000000");
                var fmtIE = long.Parse(IE).ToString("000000000");

                if (fmtIE.Equals("000000000"))
                {
                    return false;
                }

                if (fmtIE.StartsWith("0") ||
                    fmtIE.StartsWith("1") ||
                    fmtIE.StartsWith("2") ||
                    fmtIE.StartsWith("3") ||
                    fmtIE.StartsWith("4") ||
                    fmtIE.StartsWith("5") ||
                    fmtIE.StartsWith("8"))
                {
                    var total = 0;
                    var digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 8;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(6, 1)) * 2;

                    digitoVerificador = 10 - total % 10;
                    if (digitoVerificador == 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
                    {
                        return false;
                    }

                    total = 0;
                    digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 9;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 8;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(6, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(8, 1)) * 2;
                    digitoVerificador = 10 - total % 10;
                    if (digitoVerificador == 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(7, 1)))
                    {
                        return false;
                    }

                    return true;
                }
                else
                {
                    var total = 0;
                    var digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 8;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(6, 1)) * 2;
                    digitoVerificador = 11 - total % 11;
                    if (digitoVerificador >= 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(7, 1)))
                    {
                        return false;
                    }

                    total = 0;
                    digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 9;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 8;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(6, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(8, 1)) * 2;
                    digitoVerificador = 11 - total % 11;
                    if (digitoVerificador >= 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(6, 1)))
                    {
                        return false;
                    }

                    return true;
                }
            }
            else
            {
                //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("00000000");
                var fmtIE = long.Parse(IE).ToString("00000000");

                if (fmtIE.Equals("00000000"))
                {
                    return false;
                }

                if (fmtIE.StartsWith("0") ||
                    fmtIE.StartsWith("1") ||
                    fmtIE.StartsWith("2") ||
                    fmtIE.StartsWith("3") ||
                    fmtIE.StartsWith("4") ||
                    fmtIE.StartsWith("5") ||
                    fmtIE.StartsWith("8"))
                {
                    var total = 0;
                    var digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 2;
                    digitoVerificador = 10 - total % 10;
                    if (digitoVerificador == 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(7, 1)))
                    {
                        return false;
                    }

                    total = 0;
                    digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 8;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(7, 1)) * 2;
                    digitoVerificador = 10 - total % 10;
                    if (digitoVerificador == 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(6, 1)))
                    {
                        return false;
                    }

                    return true;
                }
                else
                {
                    var total = 0;
                    var digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 2;
                    digitoVerificador = 11 - total % 11;
                    if (digitoVerificador >= 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(7, 1)))
                    {
                        return false;
                    }

                    total = 0;
                    digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(0, 1)) * 8;
                    total += int.Parse(fmtIE.Substring(1, 1)) * 7;
                    total += int.Parse(fmtIE.Substring(2, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(7, 1)) * 2;
                    digitoVerificador = 11 - total % 11;
                    if (digitoVerificador >= 10)
                    {
                        digitoVerificador = 0;
                    }
                    if (digitoVerificador != int.Parse(fmtIE.Substring(6, 1)))
                    {
                        return false;
                    }

                    return true;
                }
            }
        }

        internal static bool ValidarIE_CE(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 06000001-5
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,9}|\d{8}-\d$",
                @"^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("000000000");
            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_DF(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 07300001001-09
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^0?7(\d{11}|(\d{9}-\d{2}))$",
                @"^0?7(\d{11})$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("0000000000000");
            var fmtIE = long.Parse(IE).ToString("0000000000000");

            if (fmtIE.Equals("0000000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 4;
            total += int.Parse(fmtIE.Substring(1, 1)) * 3;
            total += int.Parse(fmtIE.Substring(2, 1)) * 2;
            total += int.Parse(fmtIE.Substring(3, 1)) * 9;
            total += int.Parse(fmtIE.Substring(4, 1)) * 8;
            total += int.Parse(fmtIE.Substring(5, 1)) * 7;
            total += int.Parse(fmtIE.Substring(6, 1)) * 6;
            total += int.Parse(fmtIE.Substring(7, 1)) * 5;
            total += int.Parse(fmtIE.Substring(8, 1)) * 4;
            total += int.Parse(fmtIE.Substring(9, 1)) * 3;
            total += int.Parse(fmtIE.Substring(10, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(11, 1)))
            {
                return false;
            }

            total = 0;
            digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 5;
            total += int.Parse(fmtIE.Substring(1, 1)) * 4;
            total += int.Parse(fmtIE.Substring(2, 1)) * 3;
            total += int.Parse(fmtIE.Substring(3, 1)) * 2;
            total += int.Parse(fmtIE.Substring(4, 1)) * 9;
            total += int.Parse(fmtIE.Substring(5, 1)) * 8;
            total += int.Parse(fmtIE.Substring(6, 1)) * 7;
            total += int.Parse(fmtIE.Substring(7, 1)) * 6;
            total += int.Parse(fmtIE.Substring(8, 1)) * 5;
            total += int.Parse(fmtIE.Substring(9, 1)) * 4;
            total += int.Parse(fmtIE.Substring(10, 1)) * 3;
            total += int.Parse(fmtIE.Substring(11, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(12, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_ES(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 999999990
            var regEx =
                new System.Text.RegularExpressions.Regex(
                @"^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("000000000");
            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_GO(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 10.987.654-7
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^(10|11|15)(\d{7}|((\.\d{3}){2}-\d))$",
                @"^(10|11|15)(\d{7})$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = IE.Replace(".", "").Replace("-", "");
            var fmtIE = IE;

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = total % 11;
            if (fmtIE.StartsWith("11094402"))
            {
                if (int.Parse(fmtIE.Substring(8, 1)) == 0 ||
                    int.Parse(fmtIE.Substring(8, 1)) == 1)
                {
                    return true;
                }

                return false;
            }
            if (digitoVerificador == 1)
            {
                if (int.Parse(fmtIE.Substring(0, 8)) >= 10103105 &&
                    int.Parse(fmtIE.Substring(0, 8)) <= 10119997)
                {
                    digitoVerificador = 1;
                }
                else
                {
                    digitoVerificador = 0;
                }
            }

            if (digitoVerificador > 1)
            {
                digitoVerificador = 11 - digitoVerificador;
            }

            return int.Parse(fmtIE.Substring(8, 1)) == digitoVerificador;
        }

        internal static bool ValidarIE_MA(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 120000385
            var regEx =
                new System.Text.RegularExpressions.Regex(
                @"^12(\d{7})$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = IE;
            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_MT(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 0013000001-9
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,11}|(\d{10}-\d)$",
                @"^\d{1,11}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = long.Parse(IE).ToString("00000000000");

            if (fmtIE.Equals("00000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 3;
            total += int.Parse(fmtIE.Substring(1, 1)) * 2;
            total += int.Parse(fmtIE.Substring(2, 1)) * 9;
            total += int.Parse(fmtIE.Substring(3, 1)) * 8;
            total += int.Parse(fmtIE.Substring(4, 1)) * 7;
            total += int.Parse(fmtIE.Substring(5, 1)) * 6;
            total += int.Parse(fmtIE.Substring(6, 1)) * 5;
            total += int.Parse(fmtIE.Substring(7, 1)) * 4;
            total += int.Parse(fmtIE.Substring(8, 1)) * 3;
            total += int.Parse(fmtIE.Substring(9, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(10, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_MS(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }


            //Ex: 
            var regEx =
                new Regex(
                @"^28(\d{7})$",
                RegexOptions.IgnoreCase |
                RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = IE;

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_MG(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //V1.0.9 - Essa opção de retorno foi criada.
            //Se a IE estadual informada tiver 7 dígito ela é de produtor Rural de MG que não tem validação
            /*
            if (IE.Length == 7)
            {
                return true;
            }
            */

            //Ex: 062.307.904/0081
            var regEx =
                new Regex(
                //@"^(PR)?(\d{1,13}|((\d{3}.){2}\d{3}/\d{4}))$",
                @"^(PR)?(\d{1,13})$",
                RegexOptions.IgnoreCase |
                RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }
            if (IE.ToUpper().StartsWith("PR"))
            {
                return true;
            }
            //string fmtIE = long.Parse(IE.Replace(".", "").Replace("/", "")).ToString("0000000000000");
            var fmtIE = long.Parse(IE).ToString("0000000000000");

            if (fmtIE.Equals("0000000000000"))
            {
                return false;
            }
            var valorTemp = 0;
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 1;
            valorTemp = int.Parse(fmtIE.Substring(1, 1)) * 2;
            total += valorTemp < 10 ? valorTemp : 1 + (valorTemp - 10);
            total += int.Parse(fmtIE.Substring(2, 1)) * 1;
            //total += (0 * 2);
            total += int.Parse(fmtIE.Substring(3, 1)) * 1;
            valorTemp = int.Parse(fmtIE.Substring(4, 1)) * 2;
            total += valorTemp < 10 ? valorTemp : 1 + (valorTemp - 10);
            total += int.Parse(fmtIE.Substring(5, 1)) * 1;
            valorTemp = int.Parse(fmtIE.Substring(6, 1)) * 2;
            total += valorTemp < 10 ? valorTemp : 1 + (valorTemp - 10);
            total += int.Parse(fmtIE.Substring(7, 1)) * 1;
            valorTemp = int.Parse(fmtIE.Substring(8, 1)) * 2;
            total += valorTemp < 10 ? valorTemp : 1 + (valorTemp - 10);
            total += int.Parse(fmtIE.Substring(9, 1)) * 1;
            valorTemp = int.Parse(fmtIE.Substring(10, 1)) * 2;
            total += valorTemp < 10 ? valorTemp : 1 + (valorTemp - 10);
            digitoVerificador = 10 - total % 10;
            if (digitoVerificador == 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(11, 1)))
            {
                return false;
            }

            total = 0;
            digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 3;
            total += int.Parse(fmtIE.Substring(1, 1)) * 2;
            total += int.Parse(fmtIE.Substring(2, 1)) * 11;
            total += int.Parse(fmtIE.Substring(3, 1)) * 10;
            total += int.Parse(fmtIE.Substring(4, 1)) * 9;
            total += int.Parse(fmtIE.Substring(5, 1)) * 8;
            total += int.Parse(fmtIE.Substring(6, 1)) * 7;
            total += int.Parse(fmtIE.Substring(7, 1)) * 6;
            total += int.Parse(fmtIE.Substring(8, 1)) * 5;
            total += int.Parse(fmtIE.Substring(9, 1)) * 4;
            total += int.Parse(fmtIE.Substring(10, 1)) * 3;
            total += int.Parse(fmtIE.Substring(11, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(12, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_PA(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 15-999999-5
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^15(\d{7}|(-\d{6}-\d))$",
                @"^15(\d{7})$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = IE;//.Replace("-", "");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_PB(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 06000001-5
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,9}|(\d{8}-\d)$",
                @"^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("000000000");
            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_PR(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 123.45678-5
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,10}|(\d{3}\.\d{5}-\d{2})$",
                @"^\d{1,10}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace(".", "").Replace("-", "")).ToString("0000000000");
            var fmtIE = long.Parse(IE).ToString("0000000000");

            if (fmtIE.Equals("0000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 3;
            total += int.Parse(fmtIE.Substring(1, 1)) * 2;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            total = 0;
            digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 4;
            total += int.Parse(fmtIE.Substring(1, 1)) * 3;
            total += int.Parse(fmtIE.Substring(2, 1)) * 2;
            total += int.Parse(fmtIE.Substring(3, 1)) * 7;
            total += int.Parse(fmtIE.Substring(4, 1)) * 6;
            total += int.Parse(fmtIE.Substring(5, 1)) * 5;
            total += int.Parse(fmtIE.Substring(6, 1)) * 4;
            total += int.Parse(fmtIE.Substring(7, 1)) * 3;
            total += int.Parse(fmtIE.Substring(8, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(9, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_PE(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 18.1.001.0000004-9
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,14}|(\d{2}\.\d\.\d{3}\.\d{7}-\d)|(\d{7}-\d{2})$",
                @"^\d{1,14}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = IE;//.Replace(".", "").Replace("-", "");

            if (fmtIE.Length > 9)
            {
                //Valida IE antiga
                fmtIE = long.Parse(fmtIE).ToString("00000000000000");

                if (fmtIE.Equals("00000000000000"))
                {
                    return false;
                }
                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 5;
                total += int.Parse(fmtIE.Substring(1, 1)) * 4;
                total += int.Parse(fmtIE.Substring(2, 1)) * 3;
                total += int.Parse(fmtIE.Substring(3, 1)) * 2;
                total += int.Parse(fmtIE.Substring(4, 1)) * 1;
                total += int.Parse(fmtIE.Substring(5, 1)) * 9;
                total += int.Parse(fmtIE.Substring(6, 1)) * 8;
                total += int.Parse(fmtIE.Substring(7, 1)) * 7;
                total += int.Parse(fmtIE.Substring(8, 1)) * 6;
                total += int.Parse(fmtIE.Substring(9, 1)) * 5;
                total += int.Parse(fmtIE.Substring(10, 1)) * 4;
                total += int.Parse(fmtIE.Substring(11, 1)) * 3;
                total += int.Parse(fmtIE.Substring(12, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador = digitoVerificador - 10;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(13, 1)))
                {
                    return false;
                }

                return true;
            }
            else
            {
                //Valida IE nova
                fmtIE = long.Parse(fmtIE).ToString("000000000");

                if (fmtIE.Equals("000000000"))
                {
                    return false;
                }
                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 8;
                total += int.Parse(fmtIE.Substring(1, 1)) * 7;
                total += int.Parse(fmtIE.Substring(2, 1)) * 6;
                total += int.Parse(fmtIE.Substring(3, 1)) * 5;
                total += int.Parse(fmtIE.Substring(4, 1)) * 4;
                total += int.Parse(fmtIE.Substring(5, 1)) * 3;
                total += int.Parse(fmtIE.Substring(6, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador = 0;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(7, 1)))
                {
                    return false;
                }

                total = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 9;
                total += int.Parse(fmtIE.Substring(1, 1)) * 8;
                total += int.Parse(fmtIE.Substring(2, 1)) * 7;
                total += int.Parse(fmtIE.Substring(3, 1)) * 6;
                total += int.Parse(fmtIE.Substring(4, 1)) * 5;
                total += int.Parse(fmtIE.Substring(5, 1)) * 4;
                total += int.Parse(fmtIE.Substring(6, 1)) * 3;
                total += int.Parse(fmtIE.Substring(7, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador = 0;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
                {
                    return false;
                }

                return true;
            }
        }

        internal static bool ValidarIE_PI(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 012345679
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,9}|(\d{8}-\d)$",
                @"^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("000000000");
            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_RJ(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 99.999.99-3
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,8}|(\d{2}\.\d{3}\.\d{2}-\d)$",
                @"^\d{1,8}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace(".", "").Replace("-", "")).ToString("00000000");
            var fmtIE = long.Parse(IE).ToString("00000000");

            if (fmtIE.Equals("00000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 2;
            total += int.Parse(fmtIE.Substring(1, 1)) * 7;
            total += int.Parse(fmtIE.Substring(2, 1)) * 6;
            total += int.Parse(fmtIE.Substring(3, 1)) * 5;
            total += int.Parse(fmtIE.Substring(4, 1)) * 4;
            total += int.Parse(fmtIE.Substring(5, 1)) * 3;
            total += int.Parse(fmtIE.Substring(6, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(7, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_RN(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 20.040.040-1 ou 20.0.040.040-0
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^20(\d{7}|((\.\d{3}){2}-\d))|(\d{8}|{\.\d(\.\d{3}){2}-\d)$",
                @"^20(\d{7,8})$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            var fmtIE = IE;//.Replace(".", "").Replace("-", "");

            if (fmtIE.Equals("000000000") ||
                fmtIE.Equals("0000000000"))
            {
                return false;
            }
            if (fmtIE.Length == 9)
            {
                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 9;
                total += int.Parse(fmtIE.Substring(1, 1)) * 8;
                total += int.Parse(fmtIE.Substring(2, 1)) * 7;
                total += int.Parse(fmtIE.Substring(3, 1)) * 6;
                total += int.Parse(fmtIE.Substring(4, 1)) * 5;
                total += int.Parse(fmtIE.Substring(5, 1)) * 4;
                total += int.Parse(fmtIE.Substring(6, 1)) * 3;
                total += int.Parse(fmtIE.Substring(7, 1)) * 2;
                digitoVerificador = total * 10 % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador = 0;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
                {
                    return false;
                }

                return true;
            }
            else //fmtIE.Length == 10
            {
                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 10;
                total += int.Parse(fmtIE.Substring(1, 1)) * 9;
                total += int.Parse(fmtIE.Substring(2, 1)) * 8;
                total += int.Parse(fmtIE.Substring(3, 1)) * 7;
                total += int.Parse(fmtIE.Substring(4, 1)) * 6;
                total += int.Parse(fmtIE.Substring(5, 1)) * 5;
                total += int.Parse(fmtIE.Substring(6, 1)) * 4;
                total += int.Parse(fmtIE.Substring(7, 1)) * 3;
                total += int.Parse(fmtIE.Substring(8, 1)) * 2;
                digitoVerificador = 11 - total * 10 % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador = 0;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(9, 1)))
                {
                    return false;
                }

                return true;
            }
        }

        internal static bool ValidarIE_RS(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 224/3658792
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,10}|(\d{3}/\d{7})$",
                @"^\d{1,10}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            //string fmtIE = long.Parse(IE.Replace("/", "")).ToString("0000000000");
            var fmtIE = long.Parse(IE).ToString("0000000000");

            if (fmtIE.Equals("0000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 2;
            total += int.Parse(fmtIE.Substring(1, 1)) * 9;
            total += int.Parse(fmtIE.Substring(2, 1)) * 8;
            total += int.Parse(fmtIE.Substring(3, 1)) * 7;
            total += int.Parse(fmtIE.Substring(4, 1)) * 6;
            total += int.Parse(fmtIE.Substring(5, 1)) * 5;
            total += int.Parse(fmtIE.Substring(6, 1)) * 4;
            total += int.Parse(fmtIE.Substring(7, 1)) * 3;
            total += int.Parse(fmtIE.Substring(8, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(9, 1)))
            {
                return false;
            }
            return true;
        }

        internal static bool ValidarIE_RO(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 101.62521-3 ou 0000000062521-3
            var regEx =
                new Regex(
                //@"^(\d{9}|(\d{3}\.\d{6}-\d))|(\d{1,14}|(\d{13}-\d))$",
                @"^(\d{2,14})$",
                RegexOptions.IgnoreCase |
                RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }
            var fmtIE = IE;//.Replace(".", "").Replace("-", "");

            if (fmtIE.Equals("00") ||
                fmtIE.Equals("000") ||
                fmtIE.Equals("0000") ||
                fmtIE.Equals("00000") ||
                fmtIE.Equals("000000") ||
                fmtIE.Equals("0000000") ||
                fmtIE.Equals("00000000") ||
                fmtIE.Equals("000000000") ||
                fmtIE.Equals("0000000000") ||
                fmtIE.Equals("00000000000") ||
                fmtIE.Equals("000000000000") ||
                fmtIE.Equals("0000000000000") ||
                fmtIE.Equals("00000000000000"))
            {
                return false;
            }
            if (fmtIE.Length == 9)
            {
                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(3, 1)) * 6;
                total += int.Parse(fmtIE.Substring(4, 1)) * 5;
                total += int.Parse(fmtIE.Substring(5, 1)) * 4;
                total += int.Parse(fmtIE.Substring(6, 1)) * 3;
                total += int.Parse(fmtIE.Substring(7, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador -= 10;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
                {
                    return false;
                }
                return true;
            }
            if (fmtIE.Length == 14)
            {
                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 6;
                total += int.Parse(fmtIE.Substring(1, 1)) * 5;
                total += int.Parse(fmtIE.Substring(2, 1)) * 4;
                total += int.Parse(fmtIE.Substring(3, 1)) * 3;
                total += int.Parse(fmtIE.Substring(4, 1)) * 2;
                total += int.Parse(fmtIE.Substring(5, 1)) * 9;
                total += int.Parse(fmtIE.Substring(6, 1)) * 8;
                total += int.Parse(fmtIE.Substring(7, 1)) * 7;
                total += int.Parse(fmtIE.Substring(8, 1)) * 6;
                total += int.Parse(fmtIE.Substring(9, 1)) * 5;
                total += int.Parse(fmtIE.Substring(10, 1)) * 4;
                total += int.Parse(fmtIE.Substring(11, 1)) * 3;
                total += int.Parse(fmtIE.Substring(12, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador -= 10;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(13, 1)))
                {
                    return false;
                }
                return true;
            }
            else // tenta formatar para validar
            {
                fmtIE = long.Parse(fmtIE).ToString("00000000000000");

                if (fmtIE.Equals("00000000000000"))
                {
                    return false;
                }

                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 6;
                total += int.Parse(fmtIE.Substring(1, 1)) * 5;
                total += int.Parse(fmtIE.Substring(2, 1)) * 4;
                total += int.Parse(fmtIE.Substring(3, 1)) * 3;
                total += int.Parse(fmtIE.Substring(4, 1)) * 2;
                total += int.Parse(fmtIE.Substring(5, 1)) * 9;
                total += int.Parse(fmtIE.Substring(6, 1)) * 8;
                total += int.Parse(fmtIE.Substring(7, 1)) * 7;
                total += int.Parse(fmtIE.Substring(8, 1)) * 6;
                total += int.Parse(fmtIE.Substring(9, 1)) * 5;
                total += int.Parse(fmtIE.Substring(10, 1)) * 4;
                total += int.Parse(fmtIE.Substring(11, 1)) * 3;
                total += int.Parse(fmtIE.Substring(12, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador -= 10;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(13, 1)))
                {
                    fmtIE = long.Parse(fmtIE).ToString("000000000");

                    if (fmtIE.Equals("000000000"))
                    {
                        return false;
                    }

                    total = 0;
                    digitoVerificador = 0;
                    total += int.Parse(fmtIE.Substring(3, 1)) * 6;
                    total += int.Parse(fmtIE.Substring(4, 1)) * 5;
                    total += int.Parse(fmtIE.Substring(5, 1)) * 4;
                    total += int.Parse(fmtIE.Substring(6, 1)) * 3;
                    total += int.Parse(fmtIE.Substring(7, 1)) * 2;
                    digitoVerificador = 11 - total % 11;
                    if (digitoVerificador >= 10)
                    {
                        digitoVerificador -= 10;
                    }

                    if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
                    {
                        return false;
                    }
                    return true;
                }
                return true;
            }
        }

        internal static bool ValidarIE_RR(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 24006628-1
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^24(\d{7}|(\d{6}-\d))$",
                @"^24(\d{7})$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }
            var fmtIE = IE;//.Replace("-", "");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 1;
            total += int.Parse(fmtIE.Substring(1, 1)) * 2;
            total += int.Parse(fmtIE.Substring(2, 1)) * 3;
            total += int.Parse(fmtIE.Substring(3, 1)) * 4;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 6;
            total += int.Parse(fmtIE.Substring(6, 1)) * 7;
            total += int.Parse(fmtIE.Substring(7, 1)) * 8;
            digitoVerificador = total % 9;

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_SC(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 251.040.852
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,9}|((\d{3}\.){2}\d{3})$",
                @"^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }
            //string fmtIE = long.Parse(IE.Replace(".", "")).ToString("000000000");
            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_SP(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,12}|((\d{3}.){3}\d{3})$",
                @"^\d{1,12}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }

            string fmtIE;
            try
            {
                //fmtIE = long.Parse(IE.Replace(".", "")).ToString("000000000000");
                fmtIE = long.Parse(IE).ToString("000000000000");
            }
            catch
            {
                return false;
            }

            if (fmtIE.Equals("000000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 1;
            total += int.Parse(fmtIE.Substring(1, 1)) * 3;
            total += int.Parse(fmtIE.Substring(2, 1)) * 4;
            total += int.Parse(fmtIE.Substring(3, 1)) * 5;
            total += int.Parse(fmtIE.Substring(4, 1)) * 6;
            total += int.Parse(fmtIE.Substring(5, 1)) * 7;
            total += int.Parse(fmtIE.Substring(6, 1)) * 8;
            total += int.Parse(fmtIE.Substring(7, 1)) * 10;
            digitoVerificador = total % 11;
            if (digitoVerificador == 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }
            total = 0;
            digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 3;
            total += int.Parse(fmtIE.Substring(1, 1)) * 2;
            total += int.Parse(fmtIE.Substring(2, 1)) * 10;
            total += int.Parse(fmtIE.Substring(3, 1)) * 9;
            total += int.Parse(fmtIE.Substring(4, 1)) * 8;
            total += int.Parse(fmtIE.Substring(5, 1)) * 7;
            total += int.Parse(fmtIE.Substring(6, 1)) * 6;
            total += int.Parse(fmtIE.Substring(7, 1)) * 5;
            total += int.Parse(fmtIE.Substring(8, 1)) * 4;
            total += int.Parse(fmtIE.Substring(9, 1)) * 3;
            total += int.Parse(fmtIE.Substring(10, 1)) * 2;
            digitoVerificador = total % 11;
            if (digitoVerificador == 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(11, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_SE(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 27123456-3
            var regEx =
                new System.Text.RegularExpressions.Regex(
                //@"^\d{1,9}|(\d{8}-\d)$",
                @"^\d{1,9}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }
            //string fmtIE = long.Parse(IE.Replace("-", "")).ToString("000000000");
            var fmtIE = long.Parse(IE).ToString("000000000");

            if (fmtIE.Equals("000000000"))
            {
                return false;
            }
            var total = 0;
            var digitoVerificador = 0;
            total += int.Parse(fmtIE.Substring(0, 1)) * 9;
            total += int.Parse(fmtIE.Substring(1, 1)) * 8;
            total += int.Parse(fmtIE.Substring(2, 1)) * 7;
            total += int.Parse(fmtIE.Substring(3, 1)) * 6;
            total += int.Parse(fmtIE.Substring(4, 1)) * 5;
            total += int.Parse(fmtIE.Substring(5, 1)) * 4;
            total += int.Parse(fmtIE.Substring(6, 1)) * 3;
            total += int.Parse(fmtIE.Substring(7, 1)) * 2;
            digitoVerificador = 11 - total % 11;
            if (digitoVerificador >= 10)
            {
                digitoVerificador = 0;
            }

            if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
            {
                return false;
            }

            return true;
        }

        internal static bool ValidarIE_TO(string IE)
        {
            if (string.IsNullOrEmpty(IE))
            {
                return false;
            }

            //Ex: 29010227836
            var regEx =
                new System.Text.RegularExpressions.Regex(
                @"^29(01|02|03|99)?\d{7}$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase |
                System.Text.RegularExpressions.RegexOptions.Singleline);

            if (!regEx.IsMatch(IE))
            {
                return false;
            }
            var fmtIE = IE;
            if (fmtIE.Length == 9)
            {
                //Valida IE nova
                if (fmtIE.Equals("000000000"))
                {
                    return false;
                }

                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 9;
                total += int.Parse(fmtIE.Substring(1, 1)) * 8;
                total += int.Parse(fmtIE.Substring(2, 1)) * 7;
                total += int.Parse(fmtIE.Substring(3, 1)) * 6;
                total += int.Parse(fmtIE.Substring(4, 1)) * 5;
                total += int.Parse(fmtIE.Substring(5, 1)) * 4;
                total += int.Parse(fmtIE.Substring(6, 1)) * 3;
                total += int.Parse(fmtIE.Substring(7, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador = 0;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(8, 1)))
                {
                    return false;
                }
                return true;
            }
            else
            {
                //Valida IE antiga
                if (fmtIE.Equals("00000000000"))
                {
                    return false;
                }

                var total = 0;
                var digitoVerificador = 0;
                total += int.Parse(fmtIE.Substring(0, 1)) * 9;
                total += int.Parse(fmtIE.Substring(1, 1)) * 8;
                total += int.Parse(fmtIE.Substring(4, 1)) * 7;
                total += int.Parse(fmtIE.Substring(5, 1)) * 6;
                total += int.Parse(fmtIE.Substring(6, 1)) * 5;
                total += int.Parse(fmtIE.Substring(7, 1)) * 4;
                total += int.Parse(fmtIE.Substring(8, 1)) * 3;
                total += int.Parse(fmtIE.Substring(9, 1)) * 2;
                digitoVerificador = 11 - total % 11;
                if (digitoVerificador >= 10)
                {
                    digitoVerificador = 0;
                }

                if (digitoVerificador != int.Parse(fmtIE.Substring(10, 1)))
                {
                    return false;
                }
                return true;
            }
        }

        public static bool VerificarUnidadeGerencial(long unidade, string unidades_gerenciais)
        {
            var unidades = unidades_gerenciais.Split(';');

            for (var j = 0; j < unidades.Length; j++)
            {
                if (Convert.ToInt64(unidades[j]) == unidade)
                    return true;
            }
            return false;
        }

        #endregion

        /// <summary>
        /// Remove mascaras que contem caracteres “.”, “-“ , “/”,"(" e ")"
        /// </summary>
        /// <returns>string com o o cnpj, cpf e cep sem a mascara.</returns>
        public static string RemoveMascara(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;
            return str = str.Replace(".", string.Empty).Replace("-", string.Empty).Replace("/", string.Empty).Replace("(", string.Empty).Replace(")", string.Empty).Trim();
        }

        /// <summary>
        /// Remove HTML tags in string
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string RemoveTagHtml(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            //var result = Regex.Replace(input, "<.*?>|&.*?;", string.Empty);

            var result = Regex.Replace(input, "<.*?>", string.Empty);// < (.|\n)*?>

            result = result.Replace("\r", string.Empty).Replace("\n", string.Empty);
            return result;
        }

        public static string RemoveStyleHtml(this string input)
        {
            StringBuilder sb = new StringBuilder();
            bool inside = false;
            bool delete = false;
            // analyze string
            for (int i = 0; i < input.Length; i++)
            {
                // Special case, start bracket
                if (input[i].Equals('<'))
                {
                    inside = true;
                    delete = false;
                }
                // special case, close bracket
                else if (input[i].Equals('>'))
                {
                    inside = false;
                    delete = false;
                }
                // other letters
                else if (inside)
                {
                    // Once you have a space, ignore the rest until closing bracket
                    if (input[i].Equals(' '))
                        delete = true;
                }

                // add if needed
                if (!delete)
                    sb.Append(input[i]);
            }

            return sb.ToString();
        }


        public static string RecortarTextoParaHtml(this string str, int limiteCorte)
        {
            var CaracteresIgnorados = new[] { "", " ", ",", "." };

            var aux = str;

            if (aux.Length <= limiteCorte) return str;

            if (!CaracteresIgnorados.Contains(aux.Substring(limiteCorte, 1)))
            {
                var aux2 = aux.Substring(0, limiteCorte);
                aux = aux2.Substring(0, aux2.LastIndexOf(" ", StringComparison.Ordinal));
            }
            else
                aux = aux.Substring(0, limiteCorte);

            return aux;
        }

        /// <summary>
        /// formato "dd.mm.aaaaa"
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>dd.MM.yyyy</returns>
        public static string ConverterDataFormatoDiaMesAnoSeparadoPorPonto(this DateTime valor)
        {
            return $"{Convert.ToDateTime(valor):dd.MM.yyyy}";
        }

        public static DateTime? ConverterDataFormatoDiaMesAnoSeparadoPorPonto(this string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Replace(".", "/").StrToDateTimeNull();
        }

        public static string ConverterDataFormatoDDMMYYY(this DateTime data)
        {
            return data.ToString("dd-MM-yyyy");
        }

        public static string ConverterDataFormatoDDMMYYY(this DateTime? data)
        {
            return data?.ToString("dd-MM-yyyy");
        }

        public static string RecortarTexto(this string texto, int limiteCorte)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Length <= limiteCorte) return texto;

            return texto.Substring(0, limiteCorte);
        }

        public static DateTime ConverterData(string data)
        {
            try
            {
                return Convert.ToDateTime(data);
            }
            catch (Exception)
            {
                return new DateTime();
            }
        }

        public static string SomenteNumero(string str)
        {
            try
            {
                var re = new Regex("[0-9]");
                var sb = new StringBuilder();

                foreach (Match m in re.Matches(str))
                {
                    sb.Append(m.Value);
                }

                return sb.ToString().Trim();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string RetornaData(string orientacao)
        {
            if (string.IsNullOrEmpty(orientacao)) return orientacao;

            if (orientacao.Equals("H") || orientacao.Equals("h")) orientacao = string.Empty;

            return ObterData(orientacao).DateToStr();
        }

        public static DateTime ObterData(string orientacao)
        {
            var dataRetorno = DateTime.Now;

            if (string.IsNullOrEmpty(orientacao)) return dataRetorno;

            if (string.IsNullOrEmpty(orientacao)) return new DateTime(dataRetorno.Year, dataRetorno.Month, dataRetorno.Day);

            var orientacoes = orientacao.Split(' ').Where(x => !string.IsNullOrEmpty(x));

            return orientacoes.Where(item => !string.IsNullOrEmpty(item)).Aggregate(dataRetorno, GetDiaMesAno);
        }

        private static DateTime GetDiaMesAno(DateTime data, string orientacao)
        {
            var tam = orientacao.Length;
            var rfrc = orientacao.Substring(tam - 1);
            var qtde = Convert.ToInt32(orientacao.Substring(0, tam - 1));
            var hoje = DateTime.Now;
            var sinal = orientacao.Substring(0, 1);

            switch (rfrc)
            {
                case "D":
                case "d":
                    if (sinal.Equals("+") || sinal.Equals("-"))
                        data = data.AddDays(qtde);
                    else
                    {
                        var ultimoDia = DateTime.DaysInMonth(data.Year, data.Month);
                        data = qtde > ultimoDia ? new DateTime(hoje.Year, hoje.Month, DateTime.DaysInMonth(hoje.Year, hoje.Month)) : new DateTime(hoje.Year, hoje.Month, qtde);
                    }
                    break;
                case "M":
                case "m":
                    if (sinal.Equals("+") || sinal.Equals("-"))
                        data = data.AddMonths(qtde);
                    else
                    {
                        qtde = qtde > 12 ? 12 : qtde;
                        data = new DateTime(hoje.Year, qtde, hoje.Day);
                    }
                    break;
                case "A":
                case "a":
                    if (sinal.Equals("+") || sinal.Equals("-"))
                        data = data.AddYears(qtde);
                    else
                        data = new DateTime(qtde, hoje.Month, hoje.Day);
                    break;
            }

            return data;
        }

        public static string ToMaxLength(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return text.Length <= maxLength ? text : text.Substring(0, maxLength - 1);
        }

        public static string SimNao(this bool? campo)
        {
            if (!campo.HasValue)
                return string.Empty;

            return SimNao(campo.Value);
        }

        public static string SimNao(this bool campo)
        {
            return campo ? "Sim" : "Não";
        }

        public static bool ArquivoEstaLocado(this string arquivo)
        {
            FileStream stream = null;

            try
            {
                stream = File.Open(arquivo, FileMode.Open, FileAccess.Read, FileShare.None);
            }
            catch (IOException)
            {
                //o arquivo não está disponível porque esta sendo escrito, processado por outro processo ou não existe.
                return true;
            }
            finally
            {
                stream?.Flush();
                stream?.Close();
            }

            return false;
        }
    }

    public class KeyValueHelper
    {
        public int? id { get; set; }
        public string text { get; set; }

        public KeyValueHelper(int? id, string text)
        {
            this.id = id;
            this.text = text;
        }
    }
}