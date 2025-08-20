namespace Commons.Util
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Web.Mvc;
    using System.Xml;
    using System.Xml.Linq;
    using static NLog.LayoutRenderers.Wrappers.ReplaceLayoutRendererWrapper;

    public static class Extensao
    {
        /// <summary>
        /// Retorna o total de meses
        /// </summary>
        /// <param name="data"></param>
        /// <param name="dataFinal"></param>
        /// <returns></returns>

        public static int DiferencaDeMeses(this DateTime data, DateTime dataFinal)
        {
            return Math.Abs(data.Month - dataFinal.Month + 12 * (data.Year - dataFinal.Year));
        }

        /// <summary>
        /// Retorna a data acrescida de 5 anos
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static DateTime CalcularPrazoPrescricional(this DateTime data)
        {
            return data.AddYears(5);
        }

        public static DateTime? CalcularPrazoPrescricional(this DateTime? data)
        {
            if (!data.HasValue) return null;

            return CalcularPrazoPrescricional(data.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public static bool IsBetween(this DateTime dt, DateTime start, DateTime end)
        {
            return dt >= start && dt <= end;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formato"></param>
        /// <param name="argumentos"></param>
        /// <returns></returns>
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
        /// 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns></returns>
        public static string RemoveAcentos(this string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return texto;

            texto = texto.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in texto.ToCharArray())
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toNormalize"></param>
        /// <returns></returns>
        public static string SoNumeros(this string toNormalize)
        {
            if (string.IsNullOrWhiteSpace(toNormalize)) return toNormalize;

            var numbers = new List<char>("0123456789");
            var toReturn = new StringBuilder(toNormalize.Length);
            var enumerator = toNormalize.GetEnumerator();

            while (enumerator.MoveNext())
            {
                if (numbers.Contains(enumerator.Current))
                    toReturn.Append(enumerator.Current);
            }

            return toReturn.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string IsNull(this decimal? valor)
        {
            return valor == null ? string.Empty : valor.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string IsNull(this int? valor)
        {
            return valor == null ? string.Empty : valor.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string IsNull(this DateTime? valor)
        {
            return valor == null ? string.Empty : valor.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string IsNull(this string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string IsNullN2(this decimal valor)
        {
            return valor.ToString("N2");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string DateToStr(this DateTime valor)
        {
            return $"{Convert.ToDateTime(valor):dd/MM/yyyy}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string DateToStr(this DateTime? valor)
        {
            return valor == null ? string.Empty : $"{Convert.ToDateTime(valor):dd/MM/yyyy}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string DateTimeToStr(this DateTime? valor)
        {
            return valor == null ? string.Empty : Convert.ToDateTime(valor).ToString("dd/MM/yyyy HH:mm");
        }

        public static string DateTimeToStr(this DateTime valor)
        {
            return Convert.ToDateTime(valor).ToString("dd/MM/yyyy HH:mm");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static DateTime? StrToDateTimeNull(this string valor)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(valor))
                {
                    return null;
                }

                return valor.IndexOf("/") == -1 ? Convert.ToDateTime(valor.Substring(0, 2) + "/" + valor.Substring(2, 2) + "/" + valor.Substring(4)) : Convert.ToDateTime(valor);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static bool IsDateTime(this string value)
        {
            return DateTime.TryParse(value, out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static int StrToInt32(this string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return 0;

            return !int.TryParse(valor, out var valorInteiro) ? 0 : valorInteiro;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static int? StrToInt32Null(this string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return null;

            if (!int.TryParse(valor, out var valorInteiro)) return null;

            return valorInteiro;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static decimal? StrToDecimalNull(this string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return null;

            if (!decimal.TryParse(valor, out var valorDecimal)) return null;

            return valorDecimal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DateTime? IntToDateTimeNull(this string value)
        {
            try
            {
                var sData = Convert.ToInt32(value).ToString();
                sData = sData.Substring(6, 2) + "/" + sData.Substring(4, 2) + "/" + sData.Substring(0, 4);
                return Convert.ToDateTime(sData);
            }
            catch
            {
                return null;
            }
        }

        public static string RemoveEspacoVazio(this string str)
        {
            return str?.Replace(" ", string.Empty);
        }

        /// <summary>
        /// Remove as máscaras aplicadas pela vierw.
        /// Preparada para remover os caracteres "()_./-", atendendo assim a remoção
        /// de máscara de CNPJ, CPF, Telefone e possíveis campos vazios na máscara,
        /// que irão gerar "_".
        /// </summary>
        /// <param name="texto">Valor string com a máscara ou nulo</param>
        /// <returns>String sem máscara ou null caso a string seja null</returns>
        public static string RemoveMascara(this string texto)
        {
            //return texto == null ? null : Regex.Replace(texto, "[_./-]", "");
            return string.IsNullOrEmpty(texto) ? null : Regex.Replace(texto, "[?\\)?\\(_./-]", "").Trim();
        }

        public static string RemoveCaracteresEspeciais(this string texto)
        {
            return string.IsNullOrEmpty(texto) ? null : Regex.Replace(texto, @"(?i)[^0-9a-záéíóúàèìòùâêîôûãõç\s]", string.Empty).Trim();
        }

        public static string FormataNomePrimeirasLetrasUpperCase(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;

            var strArray = str.Trim().Split(' ').Where(x => x.Length > 0);
            var nomeFormatado = string.Empty;

            foreach (var item in strArray)
            {
                if (item.Length == 1)
                    nomeFormatado += item.ToUpper() + " ";
                else
                {
                    var n = item[0].ToString().ToUpper() + item.Substring(1).ToLower() + " ";
                    nomeFormatado += n;
                }
            }

            return nomeFormatado.Trim();
        }

        public static string QuantidadeDeLinhas(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;

            var a = str.Split('\n');
            return a.Length.ToString();

        }

        public static IEnumerable<SelectListItem> EnumToSelectListItem(this Type enumerador)
        {
            var lista = new List<SelectListItem>();
            if (enumerador == null) return lista;

            var enumValores = Enum.GetValues(enumerador);
            foreach (Enum valor in enumValores) lista.Add(new SelectListItem { Value = Convert.ToInt32(valor).ToString(), Text = valor.Descricao() });

            return lista.OrderBy(x => x.Text);
        }

        /// <summary>
        /// Metodo para formatar o texto de um enum
        /// </summary>
        /// <param name="texto"> String do enum </param>
        /// <returns></returns>
        public static string FormatarNomeEnum(this string texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;

            var str = new StringBuilder(texto);

            // Não mudar a ordem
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
        /// O substring padrão retorna "" e lança exception para valores nulos.
        /// Reescrevi um proprio para que ele retorne null quando o valor for null, para não ficar
        /// fazendo ifs desnecessários no código e tambem porque se tratar o valor com "??" no banco
        /// deixa de ser nulo e é gravado um valor de string vazia
        /// </summary>
        /// <param name="texto">Texto pego pela extensão</param>
        /// <param name="startIndex">Inicio do trecho a ser considerada</param>
        /// <param name="length">Tamanho do trecho a ser considerada</param>
        /// <returns>Trecho da string solicitado pelos parâmetros INT ou null caso a string seja nula</returns>
        public static string CustomSubstring(this string texto, int startIndex)
        {
            return texto?.Substring(startIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="texto"></param>
        /// <param name="startIndex"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string CustomSubstring(this string texto, int startIndex, int length)
        {
            return texto?.Substring(startIndex, length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static string IntNullToStr(this int? valor)
        {
            return valor == null ? string.Empty : valor.ToString();
        }

        public static string GetMimeTypeExtension(this string sExtension)
        {
            var sMime = "application/octet-stream";

            if (!string.IsNullOrEmpty(sExtension))
            {
                sExtension = sExtension.Replace(".", "");
                sExtension = sExtension.ToLower();

                if (sExtension == "pdf" || sExtension == "p7s")
                {
                    sMime = "application/pdf";
                }
                else if (sExtension == "xls" || sExtension == "xlsx")
                {
                    sMime = "application/ms-excel";
                }
                else if (sExtension == "doc" || sExtension == "docx")
                {
                    sMime = "application/msword";
                }
                else if (sExtension == "ppt" || sExtension == "pptx")
                {
                    sMime = "application/ms-powerpoint";
                }
                else if (sExtension == "rtf")
                {
                    sMime = "application/rtf";
                }
                else if (sExtension == "zip")
                {
                    sMime = "application/zip";
                }
                else if (sExtension == "mp3")
                {
                    sMime = "audio/mpeg";
                }
                else if (sExtension == "mp4" || sExtension == "mov")
                {
                    sMime = "video/mp4";
                }
                else if (sExtension == "bmp")
                {
                    sMime = "image/bmp";
                }
                else if (sExtension == "gif")
                {
                    sMime = "image/gif";
                }
                else if (sExtension == "jpg" || sExtension == "jpeg")
                {
                    sMime = "image/jpeg";
                }
                else if (sExtension == "png")
                {
                    sMime = "image/png";
                }
                else if (sExtension == "tiff" || sExtension == "tif")
                {
                    sMime = "image/tiff";
                }
                else if (sExtension == "txt")
                {
                    sMime = "text/plain";
                }
            }

            return sMime;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static bool ValidaCpfCnpj(this string valor)
        {
            try
            {
                return valor.ValidarCpfCnpj();
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static bool ValidarCnpj(this string valor)
        {
            try
            {
                return Funcoes.ValidarCNPJ(valor);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rows"></param>
        /// <returns></returns>
        public static XDocument ToExcelXml(this IEnumerable<object> rows)
        {
            return rows.ToExcelXml("Sheet1");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rows"></param>
        /// <param name="sheetName"></param>
        /// <returns></returns>
        public static XDocument ToExcelXml(this IEnumerable<object> rows, string sheetName)
        {
            sheetName = sheetName.Replace("/", "-");
            sheetName = sheetName.Replace("\\", "-");

            XNamespace mainNamespace = "urn:schemas-microsoft-com:office:spreadsheet";
            XNamespace o = "urn:schemas-microsoft-com:office:office";
            XNamespace x = "urn:schemas-microsoft-com:office:excel";
            XNamespace ss = "urn:schemas-microsoft-com:office:spreadsheet";
            XNamespace html = "http://www.w3.org/TR/REC-html40";

            var xdoc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"));

            var headerRow = from p in rows.First().GetType().GetProperties()
                            select new XElement(mainNamespace + "Cell",
                                new XElement(mainNamespace + "Data",
                                    new XAttribute(ss + "Type", "String"), p.Name)); //Generate header using reflection

            var workbook = new XElement(mainNamespace + "Workbook",
                new XAttribute(XNamespace.Xmlns + "html", html),
                new XAttribute(XName.Get("ss", "http://www.w3.org/2000/xmlns/"), ss),
                new XAttribute(XName.Get("o", "http://www.w3.org/2000/xmlns/"), o),
                new XAttribute(XName.Get("x", "http://www.w3.org/2000/xmlns/"), x),
                new XAttribute(XName.Get("xmlns", ""), mainNamespace),
                new XElement(o + "DocumentProperties",
                        new XAttribute(XName.Get("xmlns", ""), o),
                        new XElement(o + "Author", "Smartdesk Systems Ltd"),
                        new XElement(o + "LastAuthor", "Smartdesk Systems Ltd"),
                        new XElement(o + "Created", DateTime.Now.ToString())
                    ), //end document properties
                new XElement(x + "ExcelWorkbook",
                        new XAttribute(XName.Get("xmlns", ""), x),
                        new XElement(x + "WindowHeight", 12750),
                        new XElement(x + "WindowWidth", 24855),
                        new XElement(x + "WindowTopX", 240),
                        new XElement(x + "WindowTopY", 75),
                        new XElement(x + "ProtectStructure", "False"),
                        new XElement(x + "ProtectWindows", "False")
                    ), //end ExcelWorkbook
                new XElement(mainNamespace + "Styles",
                        new XElement(mainNamespace + "Style",
                            new XAttribute(ss + "ID", "Default"),
                            new XAttribute(ss + "Name", "Normal"),
                            new XElement(mainNamespace + "Alignment",
                                new XAttribute(ss + "Vertical", "Bottom")
                            ),
                            new XElement(mainNamespace + "Borders"),
                            new XElement(mainNamespace + "Font",
                                new XAttribute(ss + "FontName", "Calibri"),
                                new XAttribute(x + "Family", "Swiss"),
                                new XAttribute(ss + "Size", "11"),
                                new XAttribute(ss + "Color", "#000000")
                            ),
                            new XElement(mainNamespace + "Interior"),
                            new XElement(mainNamespace + "NumberFormat"),
                            new XElement(mainNamespace + "Protection")
                        ),
                        new XElement(mainNamespace + "Style",
                            new XAttribute(ss + "ID", "Header"),
                            new XElement(mainNamespace + "Font",
                                new XAttribute(ss + "FontName", "Calibri"),
                                new XAttribute(x + "Family", "Swiss"),
                                new XAttribute(ss + "Size", "11"),
                                new XAttribute(ss + "Color", "#000000"),
                                new XAttribute(ss + "Bold", "1")
                            )
                        )
                    ), // close styles
                    new XElement(mainNamespace + "Worksheet",
                        new XAttribute(ss + "Name", sheetName /* Sheet name */),
                        new XElement(mainNamespace + "Table",
                            new XAttribute(ss + "ExpandedColumnCount", headerRow.Count()),
                            new XAttribute(ss + "ExpandedRowCount", rows.Count() + 1),
                            new XAttribute(x + "FullColumns", 1),
                            new XAttribute(x + "FullRows", 1),
                            new XAttribute(ss + "DefaultRowHeight", 15),
                            new XElement(mainNamespace + "Column",
                                new XAttribute(ss + "Width", 81)
                            ),
                            new XElement(mainNamespace + "Row", new XAttribute(ss + "StyleID", "Header"), headerRow),
                            from contentRow in rows
                            select new XElement(mainNamespace + "Row",
                                new XAttribute(ss + "StyleID", "Default"),
                                    from p in contentRow.GetType().GetProperties()
                                    select new XElement(mainNamespace + "Cell",
                                         new XElement(mainNamespace + "Data", new XAttribute(ss + "Type", "String"), p.GetValue(contentRow, null))) /* Build cells using reflection */ )
                        ), //close table
                        new XElement(x + "WorksheetOptions",
                            new XAttribute(XName.Get("xmlns", ""), x),
                            new XElement(x + "PageSetup",
                                new XElement(x + "Header",
                                    new XAttribute(x + "Margin", "0.3")
                                ),
                                new XElement(x + "Footer",
                                    new XAttribute(x + "Margin", "0.3")
                                ),
                                new XElement(x + "PageMargins",
                                    new XAttribute(x + "Bottom", "0.75"),
                                    new XAttribute(x + "Left", "0.7"),
                                    new XAttribute(x + "Right", "0.7"),
                                    new XAttribute(x + "Top", "0.75")
                                )
                            ),
                            new XElement(x + "Print",
                                new XElement(x + "ValidPrinterInfo"),
                                new XElement(x + "HorizontalResolution", 600),
                                new XElement(x + "VerticalResolution", 600)
                            ),
                            new XElement(x + "Selected"),
                            new XElement(x + "Panes",
                                new XElement(x + "Pane",
                                    new XElement(x + "Number", 3),
                                    new XElement(x + "ActiveRow", 1),
                                    new XElement(x + "ActiveCol", 0)
                                )
                            ),
                            new XElement(x + "ProtectObjects", "False"),
                            new XElement(x + "ProtectScenarios", "False")
                        ) // close worksheet options
                    ) // close Worksheet
                );

            xdoc.Add(workbook);

            return xdoc;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="file"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static DownloadableFile ToDownloadableXmlFileForExcel2003(this XDocument file, string fileName)
        {
            var ms = new MemoryStream();

            var xmlWriterSettings = new XmlWriterSettings() { Encoding = Encoding.UTF8 };
            var xmlWriter = XmlWriter.Create(ms, xmlWriterSettings);

            file.Save(xmlWriter);   //.Save() adds the <xml /> header tag!
            xmlWriter.Close();      //Must close the writer to dump it's content its output (the memory stream)

            var dbf =
                    new DownloadableFile
                    {
                        FileName = $"{fileName.Replace(" ", "")}.xls",
                        Content = ms.ToArray(),
                        MimeType = "application/vnd.ms-excel"
                    };

            ms.Close();
            ms.Dispose();

            return dbf;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dia"></param>
        /// <returns></returns>
        public static DateTime ValidarDiaUtil(this DateTime dia)
        {
            var culture = new CultureInfo("pt-BR");
            var dtfi = culture.DateTimeFormat;
            var diaSemana = dtfi.GetDayName(dia.DayOfWeek);

            switch (diaSemana.ToUpper())
            {
                case "SÁBADO":
                    dia = dia.AddDays(2);
                    break;
                case "DOMINGO":
                    dia = dia.AddDays(1);
                    break;
            }

            return dia;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="texto"></param>
        /// <returns></returns>
        public static string ToFirstUpCase(this string texto)
        {
            var t = new CultureInfo("pt-BR", false).TextInfo;

            return string.IsNullOrEmpty(texto) ? "" : t.ToTitleCase(texto.ToLower());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="numero"></param>
        /// <param name="cifrao"></param>
        /// <returns></returns>
        public static string DecimalToStringIgnoreRounding(this decimal numero, bool cifrao = true)
        {
            if (numero == 0) return "";

            var texto = cifrao ? "R$ " : "";
            var aTexto = numero.ToString().Split(',');

            if (aTexto.Length > 1)
                texto += Convert.ToInt32(aTexto[0]).ToString("N0") + "," + aTexto[1].Substring(0, 2);
            else
                texto += Convert.ToInt32(aTexto[0]).ToString("C");

            return texto;
        }

        /// <summary>
        /// Traz a descricao do enum, primeiramente pelo atributo Description, depois pelo ToString
        /// </summary>
        /// <param name="el"></param>
        /// <returns></returns>
        public static string Descricao(this Enum el)
        {
            if (el == null) return string.Empty;

            var infoElemento = el.GetType().GetField(el.ToString());
            if (infoElemento == null) return string.Empty;

            var atributos = (DescriptionAttribute[])infoElemento.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (atributos.Length > 0 && atributos[0].Description != null) return Funcoes.FormatarNomeEnum(atributos[0].Description);

            return Funcoes.FormatarNomeEnum(el.ToString());
        }

        /// <summary>
        /// Traz a descricao do enum, primeiramente pelo atributo Description, depois pelo ToString
        /// </summary>
        /// <param name="el"></param>
        /// <returns></returns>
        public static string MontarIcone(this Enum el)
        {
            return MontarIcone(string.Empty, el);
        }

        public static string MontarIcone(this Enum el, string classAdicional)
        {
            return MontarIcone(classAdicional, el);
        }

        private static string MontarIcone(string classAdicional, Enum el)
        {
            if (el == null) return string.Empty;

            var infoElemento = el.GetType().GetField(el.ToString());
            if (infoElemento == null) return string.Empty;

            var icone = $"<i class=\"{el.ToString().ToLower().Replace("__", " ").Replace("_", "-")} {classAdicional}\"></i>";
            return icone;
        }

        /// <summary>
        /// Traz o valor do enum convertido em short
        /// </summary>
        /// <param name="el"></param>
        /// <returns></returns>
        public static short ToInt16(this Enum el)
        {
            return Convert.ToInt16(el);
        }

        /// <summary>
        /// Traz o valor do enum convertido em int
        /// </summary>
        /// <param name="el"></param>
        /// <returns></returns>
        public static int ToInt32(this Enum el)
        {
            return Convert.ToInt32(el);
        }

        /// <summary>
        /// Traz o valor do enum convertido em long
        /// </summary>
        /// <param name="el"></param>
        /// <returns></returns>
        public static long ToInt64(this Enum el)
        {
            return Convert.ToInt64(el);
        }

        /// <summary>
        /// Traz o valor das propriedades de uma classe
        /// </summary>
        /// <param name="nomeCampo"></param>
        /// <returns></returns>
        public static void Set<T>(this T tipo, string nomeCampo, string valor) where T : class
        {
            var _valor = (object)valor;
            object retorno = tipo;
            var last = nomeCampo.Split('.').Last();
            foreach (var nome in nomeCampo.Split('.'))
            {
                if (nome != last)
                {
                    var metodo = nome.Substring(0, nome.IndexOf("("));
                    var method = retorno.GetType().GetMethod(metodo, BindingFlags.Public | BindingFlags.Instance);
                    retorno = method.Invoke(retorno, nome.GetParams());
                    continue;
                }
                if (!nome.ContainsCaracterSpecial() && retorno != null && retorno.GetType().GetProperty(nome) != null)
                {
                    var variavel = retorno.GetType().GetProperty(nome);
                    if (variavel.PropertyType == typeof(int))
                        variavel.SetValue(retorno, Convert.ToInt32(_valor), null);
                    else if (variavel.PropertyType == typeof(decimal))
                        variavel.SetValue(retorno, Convert.ToDecimal(_valor), null);
                    else if (variavel.PropertyType == typeof(float) || variavel.PropertyType == typeof(double))
                        variavel.SetValue(retorno, Convert.ToDouble(_valor), null);
                    else if (variavel.PropertyType == typeof(DateTime))
                        variavel.SetValue(retorno, Convert.ToDateTime(_valor), null);
                    else if (variavel.PropertyType == typeof(bool))
                        variavel.SetValue(retorno, Convert.ToBoolean(_valor), null);
                    else
                        variavel.SetValue(retorno, _valor, null);
                }
            }
        }

        /// <summary>
        /// Traz o valor das propriedades de uma classe
        /// </summary>
        /// <param name="nomeCampo"></param>
        /// <returns></returns>
        public static object Get<T>(this T tipo, string nomeCampo) where T : class
        {
            object retorno = tipo;
            foreach (var nome in nomeCampo.Split('.'))
            {
                if (nome.IsMethod())
                {
                    var metodo = nome.Substring(0, nome.IndexOf("("));
                    var method = retorno.GetType().GetMethod(metodo, BindingFlags.Public | BindingFlags.Instance);
                    retorno = method.Invoke(retorno, nome.GetParams());
                }
                else if (!nome.ContainsCaracterSpecial())
                    retorno = retorno != null && retorno.GetType().GetProperty(nome) != null ? retorno.GetType().GetProperty(nome).GetValue(retorno, null) : null;
                else
                    retorno = null;
            }
            return retorno;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static object[] GetParams(this string text)
        {
            var objs = new List<object>();
            text = text.Substring(text.IndexOf("("));
            text = text.Substring(1, text.Length - 2);
            foreach (var p in text.Split(','))
            {
                if (p.IsNumeric())
                    if (p.Is<decimal>())
                        objs.Add(Convert.ToDecimal(p));
                    else
                        objs.Add(Convert.ToInt32(p));
                else if (p.Is<bool>())
                    objs.Add(Convert.ToBoolean(p));
                else if (p.Is<char>())
                    objs.Add(Convert.ToChar(p));
                else if (!string.IsNullOrEmpty(p))
                    objs.Add(p);
            }
            return objs.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static bool ContainsCaracterSpecial(this string text)
        {
            var specialChars = new[] { '\\', '/', ':', '*', '<', '>', '|', '#', '{', '}', '%', '~', '&', '(', ')', '-', '=', '[', ']', '.', ',', '?', '!' };
            return text.IndexOfAny(specialChars) >= 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static bool IsMethod(this string text)
        {
            const StringComparison culture = StringComparison.Ordinal;
            return text.Contains("(") && text.Contains(")") && text.IndexOf("(", culture) < text.IndexOf(")", culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool IsNumeric(this string s)
        {
            return s.Is<decimal>() || s.Is<int>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="s"></param>
        /// <returns></returns>
        public static bool Is<T>(this object s) where T : new()
        {
            if (!(s is string)) return s is T;

            T output;
            return new T().TryParseCustom(s.ToString(), out output);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public delegate bool TryParser<T>(string input, out T result);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <param name="toConvert"></param>
        /// <param name="result"></param>
        /// <param name="tryParser"></param>
        /// <returns></returns>
        public static bool TryParseCustom<T>(this T type, string toConvert, out T result, TryParser<T> tryParser = null)
        {
            if (toConvert == null)
                throw new ArgumentNullException("toConvert");

            if (tryParser == null)
            {
                var method = typeof(T).GetMethod("TryParse", new[] { typeof(string), typeof(T).MakeByRefType() });

                if (method == null)
                    throw new InvalidOperationException("Tipo não tem construído em um try-parser.");

                tryParser = (TryParser<T>)Delegate.CreateDelegate(typeof(TryParser<T>), method);
            }
            var parseResult = tryParser(toConvert, out result);
            if (parseResult && result is decimal && (Convert.ToDecimal(result) % 1) == 0)
                return false;

            return parseResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="valor"></param>
        /// <param name="valores"></param>
        /// <returns></returns>
        public static bool In<T>(this T valor, params T[] valores)
        {
            return valores.Any(item => valor.Equals(item));
        }

        //Classe Auxiliar para baixar fileInput do excel.
        public class DownloadableFile
        {
            public string FileName { get; set; }
            public byte[] Content { get; set; }
            public string MimeType { get; set; }

            public DownloadableFile()
            {
            }
        }
    }

    public static class EnumerableExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source)
        {
            return source.Shuffle(new Random());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="rng"></param>
        /// <returns></returns>
        public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source, Random rng)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (rng == null) throw new ArgumentNullException("rng");

            return source.ShuffleIterator(rng);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="rng"></param>
        /// <returns></returns>
        private static IEnumerable<T> ShuffleIterator<T>(this IEnumerable<T> source, Random rng)
        {
            var buffer = source.ToList();
            for (var i = 0; i < buffer.Count; i++)
            {
                var j = rng.Next(i, buffer.Count);
                yield return buffer[j];

                buffer[j] = buffer[i];
            }
        }

        public static string EmailAcobertar(this string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email))
                    return null;

                if (!email.Contains("@"))
                    return email;

                var e = email.Split('@');
                var antesArroba = e[0];
                var aposArroba = e[1];

                // não mostrar email inteiro para segurança de informação
                var emailAlterado = antesArroba.Substring(0, antesArroba.Length / 2) + "... ..." + "@" + aposArroba;
                return emailAlterado;
            }
            catch (Exception)
            {
                return email ?? string.Empty;
            }
        }

        public static string SubstituirUltimaOcorrencia(this string texto, string ocorrencia, string substituicao) 
        {
            int place = texto.LastIndexOf(ocorrencia);
            if (place == -1)
                return texto;

           return  texto.Remove(place, ocorrencia.Length).Insert(place, substituicao);
        }

        public static string ConverterTextoEmHtml(this string texto) 
        { 
            if(string.IsNullOrWhiteSpace(texto)) return string.Empty;

            texto = texto.Replace("&", "&amp;");
            texto = texto.Replace(">", "&gt");
            texto = texto.Replace("<", "&lt");
            texto = texto.Replace("©", "&copy;");
            texto = texto.Replace("®", "&reg;");
            texto = texto.Replace("€", "&euro;");
            texto = texto.Replace("™", "&trade;");
            texto = texto.Replace("\"", "&quot;");

            return TextoParaHTML(texto, "<br/>"); //TextoParaHTML(texto); 

        }


        private static string TextoParaHTML(string textoOrigem, string tipoQuebraLinha)
        {
            StringBuilder sbSaida = new StringBuilder();

            string textoFonte = textoOrigem;
            string[] linhas;
            string Linha = "";
            int x = 0;

            //Pega as linhas do texto origem
            linhas = textoFonte.Split('\n');
            while (x < linhas.Length)
            {
                //Pega uma linha
                Linha = linhas[x].Trim();
                sbSaida.AppendLine(Linha + tipoQuebraLinha);
                x++;
            }

            //Limpa
            Array.Clear(linhas, 0, linhas.Length);
            //Retorna string.
            return sbSaida.ToString().Trim();
        }

        private static string TextoParaHTML(string textoOrigem)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder sbSaida = new StringBuilder();

            string textoFonte = textoOrigem;
            string[] linhas;
            string Linha = "";
            int x = 0;

            //verifica se a fonte termina com \n
            if (textoOrigem[textoOrigem.Length - 1] != '\n')
            {
                textoFonte = textoOrigem + '\n';
            }

            //pega as linha do texto origem
            linhas = textoFonte.Split('\n');
            while (x < linhas.Length)
            {
                //Pega uma linha
                Linha = linhas[x].Trim();

                if (Linha.Length == 0)
                {
                    if (sb.ToString().Trim().Length > 0)
                    {
                        //Apenda uma linha na saida
                        sbSaida.Append("<p>" + sb.ToString().Trim() + "</p>");
                        //Apenda uma linha em branco
                        sbSaida.AppendLine().AppendLine();
                    }

                    //limpa o buffer
                    sb.Clear();
                }
                //Mantem a anexação de linha para o string buffer.
                sb.Append(linhas[x]);

                //incrementa contador
                x++;
            }

            //Limpa
            sb.Clear();
            Array.Clear(linhas, 0, linhas.Length);
            //Retorna a string.
            return sbSaida.ToString().Trim();
        }



    }
}