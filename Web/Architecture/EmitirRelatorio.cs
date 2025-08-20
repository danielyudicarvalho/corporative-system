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
namespace MVC.Architecture
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Microsoft.Reporting.WebForms.Internal.Soap.ReportingServices2005.Execution;
    using Domain.Architecture;
    using Commons.Log;
    using Domain.Logic.ConstantTypes;
    using System.Net;
    using System.Linq;
    using Commons.Util.PDF;

    public class EmitirRelatorio : ActionResult
    {
        private readonly EmissorDeRelatorio _relatorio;

        public EmitirRelatorio(EmissorDeRelatorio relatorio)
        {
            _relatorio = relatorio;
        }

        public byte[] ObtemRelatorioBinario()
        {
            var rs = new ReportExecutionService
            {
                Credentials = new NetworkCredential(Configuracao.UsuarioReportService, Configuracao.SenhaReportService),
                Url = Configuracao.EnderecoReportService,
                Timeout = 3600000
            };

            // Render arguments
            var reportPath = WebConfig.Instancia.VersaoRelatorio + _relatorio.Arquivo;

            //Recebe string do format (Nome do formato)
            var format = _relatorio.Formato.ToString();

            string encoding;
            string mimeType;
            string extension;
            Warning[] warnings;
            string[] streamIDs;

            var execHeader = new ExecutionHeader();

            rs.ExecutionHeaderValue = execHeader;
            rs.LoadReport(reportPath, null);
            rs.SetExecutionParameters(_relatorio.FormatarParametros(), "pt-BR");
            var result = rs.Render(format, null, out extension, out encoding, out mimeType, out warnings, out streamIDs);

            if (!string.IsNullOrWhiteSpace(_relatorio.CodigoQrCode) && _relatorio.Formato == EFormatoImpressao.PDF)
                result = result.AdicionarQrCode(_relatorio.CodigoQrCode);

            return result;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            byte[] result;

            try
            {
                if (_relatorio == null) return;

                var rs = new ReportExecutionService
                {
                    Credentials = new NetworkCredential(Configuracao.UsuarioReportService, Configuracao.SenhaReportService),
                    Url = Configuracao.EnderecoReportService,
                    Timeout = 3600000
                };

                // Render arguments
                var reportPath = WebConfig.Instancia.VersaoRelatorio + _relatorio.Arquivo;

                //Recebe string do format (Nome do formato)
                var format = _relatorio.Formato.ToString();

                string encoding;
                string mimeType;
                string extension;
                Warning[] warnings;
                string[] streamIDs;

                var execHeader = new ExecutionHeader();

                rs.ExecutionHeaderValue = execHeader;
                rs.LoadReport(reportPath, null);
                rs.SetExecutionParameters(_relatorio.FormatarParametros(), "pt-BR");
                result = rs.Render(format, null, out extension, out encoding, out mimeType, out warnings, out streamIDs);

                if (!string.IsNullOrWhiteSpace(_relatorio.CodigoQrCode) && _relatorio.Formato == EFormatoImpressao.PDF)
                    result = result.AdicionarQrCode(_relatorio.CodigoQrCode);

                // Escreve no bufer
                HttpContext.Current.Response.ClearContent();
                HttpContext.Current.Response.BufferOutput = true;

                var nomeArquivo = _relatorio.Arquivo.Split('/').Last();
                switch (_relatorio.Formato)
                {
                    case EFormatoImpressao.PDF:
                        HttpContext.Current.Response.ContentType = "application/pdf";
                        nomeArquivo += ".pdf";
                        break;
                    case EFormatoImpressao.EXCEL:
                        HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                        nomeArquivo += ".xls";
                        break;
                    case EFormatoImpressao.WORD:
                        HttpContext.Current.Response.ContentType = "application/msword";
                        nomeArquivo += ".doc";
                        break;
                }

                if (_relatorio.Formato != EFormatoImpressao.PDF) HttpContext.Current.Response.AppendHeader("content-disposition", "attachment; filename= " + nomeArquivo);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                var pdfPath = HttpContext.Current.Server.MapPath("~/Content/RelatorioComErro.pdf");
                result = new WebClient().DownloadData(pdfPath);
                HttpContext.Current.Response.ContentType = "application/pdf";
            }

            HttpContext.Current.Response.AppendHeader("content-length", result.Length.ToString());
            HttpContext.Current.Response.BinaryWrite(result);
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.Close();
        }
    }
}