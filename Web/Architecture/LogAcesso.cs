namespace MVC.Architecture
{
    using System;
    using System.Web.Mvc;
    using Business.Logic.Autenticacao;
    public sealed class LogAcesso : ActionFilterAttribute
    {
      
        private DateTime dataAcesso;
        private UsuarioLogAcessoBusiness business;
        private string parametro;

        public LogAcesso()
        {
            business = new UsuarioLogAcessoBusiness();
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            dataAcesso = DateTime.Now;
            parametro = null;

            foreach (var parameter in filterContext.ActionParameters)
            {
                var complementeo = parametro != null ? "|" : null;

                if(parameter.Value == null || !parameter.Value.GetType().IsClass)
                    parametro += $"{complementeo}{parameter.Key}: {parameter.Value}";
                else
                {
                    foreach (var tipo in parameter.Value.GetType().GetProperties())
                    {
                        var valor = tipo.GetValue(parameter.Value);
                        if(valor == null) continue;
                        complementeo = parametro != null ? "|" : null;
                        parametro += $"{complementeo}{tipo.Name}: {valor}";
                    }
                }
            }

        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            var usuariologado = filterContext.HttpContext.ObterUsuarioLogado();

            if(usuariologado == null) return;

            string action = filterContext.ActionDescriptor.ActionName;
            string controller = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            business.GravarLogAcesso(action,controller,parametro, filterContext.HttpContext.Request.FilePath, dataAcesso,usuariologado);

        }


    }
}