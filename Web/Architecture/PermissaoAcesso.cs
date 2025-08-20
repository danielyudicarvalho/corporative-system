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
using System.Web.Mvc;

namespace MVC.Architecture
{
    public sealed class PermissaoAcesso : AuthorizeAttribute, IActionFilter
    {
        private readonly string _metodo;

        public PermissaoAcesso(string metodo)
        {
            this._metodo = metodo;
        }

        public PermissaoAcesso(string acao, string controle)
        {
            acao = acao.Replace("/", "");
            controle = controle.Replace("/", "");

            this._metodo = "/" + controle + "/" + acao;
        }

        /// <summary>
        ///   Método chamado antes da Action Result do controller.
        /// </summary>
        /// <param name = "filterContext">The filter context.</param>
        public void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (filterContext.HttpContext.TemPermissao(_metodo)) return;

            string url = WebConfig.Instancia.EnderecoDaAplicacao + "/Autenticacao/AcessoNegado";


            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                filterContext.Result = new JsonResult
                {
                    Data = new { status = "401" },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };

                //xhr status code 401 to redirect
                //filterContext.HttpContext.Response.StatusCode = 401;
                return;
            }

            if (!filterContext.HttpContext.Response.IsRequestBeingRedirected)
            {
                filterContext.Result = new RedirectResult(url);
            }
        }

        /// <summary>
        ///   Método chamado após da Action Result do controller.
        /// </summary>
        /// <param name = "filterContext">The filter context.</param>
        public void OnActionExecuted(ActionExecutedContext filterContext)
        {
            if (!filterContext.HttpContext.Request.IsAjaxRequest()) return;

            filterContext.HttpContext.Response.CacheControl = "no-cache";            
            filterContext.HttpContext.Response.Cache.SetETag(Guid.NewGuid().ToString());            
        }
    }
}