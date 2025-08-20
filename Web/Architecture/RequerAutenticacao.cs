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
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Commons.Log;

namespace MVC.Architecture
{
    public class RequerAutenticacao : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            try
            {
                if (httpContext.Session != null && (httpContext.Request.IsAuthenticated && httpContext.Session[httpContext.Session.SessionID] != null))
                    return true;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            FormsAuthentication.SignOut();
            string autenticacao = WebConfig.Instancia.PaginaAutenticacao;
            if (!httpContext.Response.IsRequestBeingRedirected)
                httpContext.Response.Redirect(autenticacao); //"/Autenticacao/RecebeAcesso"
            return false;
        }
    }
}