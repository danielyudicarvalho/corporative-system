namespace MVC
{
    using Application.AutoMapper;
    using Architecture;
    using Commons.Log;
    using System;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Optimization;
    using System.Web.Routing;
    public class MvcApplication : HttpApplication
    {
        private WebConfig WebConfig => WebConfig.Instancia;
        private bool emManipulacao = false;

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AutomapperConfiguracao.CriaMapeamentos();
            SimpleInjectorInitializer.Initialize();
            InicializarConfiguracoes();
            InicializarGerenciaDeSessao();
            BundleTable.EnableOptimizations = true;
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            lock (this)
            {
                if (emManipulacao) return;

                var ultimoErro = Server.GetLastError();
                if (ultimoErro == null) return;

                if (string.Compare(ultimoErro.Message, "Arquivo inexistente", StringComparison.Ordinal) == 0)
                    throw new Exception($"{ultimoErro.Message} {HttpContext.Current.Request.Url}", ultimoErro);

                GetLog().Fatal(ultimoErro);
                ManipuleExcecao(ultimoErro);
            }
        }

        public void ManipuleExcecao(Exception excecao)
        {
            try
            {
                emManipulacao = true;
                if (excecao is HttpParseException)
                {
                    ManipuleExcecao(excecao as HttpParseException);
                    return;
                }
                excecao = excecao.InnerException ?? excecao;
                if(excecao is HttpUnhandledException)
                    ManipuleExcecao(excecao as HttpUnhandledException);
                else if (excecao is HttpCompileException)
                    ManipuleExcecao(excecao as HttpCompileException);
                else if (excecao is HttpRequestValidationException)
                    ManipuleExcecao(excecao as HttpRequestValidationException);
                else if (excecao is HttpException)
                    ManipuleExcecao(excecao as HttpException);
                else if (excecao is NullReferenceException)
                    ManipuleExcecao(excecao as NullReferenceException);
                else if (excecao != null)
                {
                    GetLog().Error(excecao);
                    if (!Response.IsRequestBeingRedirected)
                        Response.Redirect(WebConfig.PaginaDeErroFatal, false);
                }
            }
            catch (Exception e)
            {
                GetLog().Error(e);
                // Response.Redirect(WebConfig.PaginaDeErroFatal, false);

            }
            finally
            {
                emManipulacao = false;
                Server.ClearError();
            }
        }

        private void InicializarConfiguracoes()
        {
            Configuracao.Instancia = WebConfig;
        }
        private void InicializarGerenciaDeSessao()
        {
            AplicacaoWeb.Inicializar(Application);
        }
        private void ManipuleExcecao(NullReferenceException excecao)
        {
            GetLog().Error(excecao);
            if (!Response.IsRequestBeingRedirected)
                Response.Redirect(WebConfig.PaginaDeErroFatal, false);
        }
        private void ManipuleExcecao(HttpCompileException excecao)
        {
            GetLog().Error(excecao);
            if (!Response.IsRequestBeingRedirected)
                Response.Redirect(WebConfig.PaginaDeErroFatal, false);
        }
        private void ManipuleExcecao(HttpUnhandledException excecao)
        {
            GetLog().Error(excecao);
            if (!Response.IsRequestBeingRedirected)
                Response.Redirect(WebConfig.PaginaDeErroFatal, false);
        }
        private void ManipuleExcecao(HttpParseException excecao)
        {
            GetLog().Error(excecao);
            if (!Response.IsRequestBeingRedirected)
                Response.Redirect(WebConfig.PaginaDeErroFatal, false);
        }
        private void ManipuleExcecao(HttpException excecao)
        {
            switch (excecao.GetHttpCode())
            {
                case 404:
                    {
                        var msg = "Tentativa de acessar um recurso desconhecido.";
                        GetLog().Warn(msg);
                        GetLog().Error(excecao);
                        var url = WebConfig.Instancia.EnderecoDaAplicacao + "/Erro/RecursoDesconhecido";
                        if (!Response.IsRequestBeingRedirected)
                            Response.Redirect(url);
                        break;
                    }
                case 500:
                    {
                        GetLog().Error(excecao);
                        if (!Response.IsRequestBeingRedirected)
                            Response.Redirect(WebConfig.PaginaDeErroFatal, false);
                        break;
                    }
                default:
                    {
                        GetLog().Error(excecao);
                        if (!Response.IsRequestBeingRedirected)
                            Response.Redirect(WebConfig.PaginaDeErroFatal, false);
                        break;
                    }
            }
        }
        private NLogLogger GetLog() { return new NLogLogger(); }
    }
}
