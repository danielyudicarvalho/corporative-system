// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©.	
//  * 
//  * Criado por: 
// *  Data da criação: 10/09/2015
//  * Modificado por: João
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */
using System;
using NLog;
namespace Commons.Log
{
    public class LogUtility
    {
        //Tratará o LogEventInfo, adicionando informações básicas e informações da Exception, caso exista
        public static void TratarLEI(ref LogEventInfo lei, Exception x = null)
        {

            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null)
            {


                // Obtém o Logger
                lei.Properties["log_logger"] = lei.LoggerName.Trim();

                // Obtém o IP
                lei.Properties["log_ip"] = System.Web.HttpContext.Current.Request.UserHostAddress.Equals("::1") ?
                    "127.0.0.1" : System.Web.HttpContext.Current.Request.UserHostAddress;

                // Obtém o Navegador
                lei.Properties["log_browser"] = System.Web.HttpContext.Current.Request.Browser.Browser + " - " +
                System.Web.HttpContext.Current.Request.Browser.Type + ", versão " +
                System.Web.HttpContext.Current.Request.Browser.Version;

                // Obtém a URL do erro
                lei.Properties["log_url"] = System.Web.HttpContext.Current.Request.Path;

                // Obtém a URL completa do erro
                lei.Properties["log_url_completa"] = System.Web.HttpContext.Current.Request.Url.OriginalString;

                //Como não uso o parâmetro default "message", devo setar na mão a mensagem caso não haja Exception
                if (x == null)
                {
                    lei.Properties["log_mensagem"] = lei.Message;
                }

                //Adicionando as informações da Exception, caso exista.
                if (x != null)
                {
                    Exception logException = x;
                    //if (x.InnerException != null) logException = x.InnerException;

                    // Obtém a mensagem do erro
                    lei.Properties["log_url_destino"] = logException.TargetSite;

                    // Obtém a origem do erro
                    lei.Properties["log_origem"] = logException.Source;

                    // Obtém a Mensagem do erro
                    lei.Properties["log_mensagem"] = logException.Message;

                    // Obtém a StackTrace do erro
                    lei.Properties["log_stacktrace"] = logException.StackTrace;

                    /*
                     * Pegando InnerException caso haja
                     * 
                     * Atenção: um catch que possui um throw sem a Exception NÃO LANÇA INNER. Exemplo:
                     * try { }
                     * catch (Exception ex) {
                     *  throw new DivideByZeroException("Invalid operands were given.");
                     * }
                     * 
                     * Para lançar com inner deve-se usar:
                     * try { }
                     * catch (Exception ex) {
                     *  //Notem que eu passo novamente o Exception origem no throw
                     *  throw new DivideByZeroException("Invalid operands were given.", ex);
                     * }
                     ***/
                    if (logException.InnerException != null)
                    {
                        // Obtém a origem da InnerException do erro
                        lei.Properties["log_innerexception_origem"] = logException.InnerException.Source;

                        // Obtém a Mensagem da InnerException do erro
                        lei.Properties["log_innerexception_mensagem"] = logException.InnerException.Message;

                        // Obtém a StackTrace da InnerException do erro
                        lei.Properties["log_innerexception_stacktrace"] = logException.InnerException.StackTrace;
                    }
                }
            }
        } 
    }
}
