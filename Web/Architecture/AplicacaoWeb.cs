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

using Commons.Log;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web;
using System.Web.Security;
using Domain.Logic.Entities.Autenticacao;


namespace MVC.Architecture
{

    /// <summary>
    /// Esta classe estática representa apenas um contexto da aplicação Web no
    /// que se refere ao processo de gerência de sessão pela própria aplicação.    
    /// </summary>
    public static partial class AplicacaoWeb
    {

        /// <summary>
        /// Uma instância dessa classe é capaz de autenticar uma SessaoWeb na aplicação.
        /// </summary>
        private class AutenticadorDeSessao : Autenticador<SessaoWeb>
        {
            /// <summary>
            /// Desautentica uma SessaoWeb da aplicação.
            /// </summary>
            /// <param name="sessaoWeb">A instância da sessão que será desautenticada.</param>
            public override void Desautenticar(SessaoWeb sessaoWeb)
            {
                sessaoWeb.Sessao.RemoveAll();
                sessaoWeb.Sessao.Clear();
                sessaoWeb.Sessao.Abandon();
            }
        }

        private static GerenteDeSessao GERENTE = null;

        /// <summary>
        /// Inicializa o gerente de sessão com a instância .NET de HttpAplicationState, objeto
        /// que mantém as instancias de SessaoWeb correntemente 'logadas' no sistema.
        /// </summary>
        /// <param name="estadoAplicacao"></param>
        public static void Inicializar(HttpApplicationState estadoAplicacao)
        {
            GERENTE = GERENTE ?? new GerenteDeSessao(estadoAplicacao, new AutenticadorDeSessao());
        }

        /// <summary>
        /// Finaliza a gerência de sessão da aplicação. Este método repassa a mensagem de finalização
        /// para a instância de GerenteDeSessao.
        /// </summary>
        public static void Finalizar()
        {
            if (GERENTE == null) return;

            GERENTE.Finalizar();
            GERENTE = null;
        }

        /// <summary>
        /// Autentica uma SessaoWeb na aplicação. Este métod repassa a mensagem
        /// de autenticação para o gerente de autenticação da aplicação.
        /// </summary>
        /// <param name="sessaoWeb"></param>
        public static void Autenticar(SessaoWeb sessaoWeb)
        {
            GERENTE?.Autenticar(sessaoWeb);
        }

        /// <summary>
        /// Desautentica uma SessaoWeb da aplicação. Este método repassa a mensagem
        /// de Desautenticação para o gerente de sessão definido pela aplicação.
        /// </summary>
        /// <param name="sessaoWeb"></param>
        public static void Desautenticar(SessaoWeb sessaoWeb)
        {
            GERENTE?.Desautenticar(sessaoWeb);
        }

        /// <summary>
        /// Desautentica um usuário da aplicação. Este método repassa a mensagem
        /// de Desautenticação para o gerente de sessão definido pela aplicação.
        /// </summary>
        /// <param name="usuario"></param>
        public static void Desautenticar(UsuarioLogado usuario)
        {
            GERENTE?.Desautenticar(usuario);
        }

        /// <summary>
        /// Desloga todos os usuários 'pendurados' na aplicação. Este método repassa
        /// a mensagem de DeslogarTodos para o gerente de sessão definido pela aplicação.
        /// </summary>
        public static void DeslogarTodos()
        {
            GERENTE?.DeslogarTodos();
        }

        /// <summary>
        /// Recupera uma coleção, somente leitura, dos usuários correntemente autenticados
        /// no sistema. Esta propriedade acessa a respectiva propriedade do gerente de sessão
        /// definido na aplicação.
        /// </summary>
        public static ReadOnlyCollection<UsuarioLogado> UsuariosLogados => GERENTE?.UsuariosLogados;

        //public static bool TemSessao(this HttpContextBase context)
        //{
        //    var sessaoWeb = context.Session[context.Session.SessionID] as SessaoWeb;

        //    if (sessaoWeb == null)
        //    {
        //        var mQueryStringCriptografadaCook = context.Request.Cookies["SISDAV"];
        //        if (mQueryStringCriptografadaCook != null)
        //        {
        //            string queryStringCook = mQueryStringCriptografadaCook.Value;
        //            var usuario =  new Autenticacao().AutenticaoUsuarioAtravesICMSTransparente(ref queryStringCook, 0, "", true);

        //            if(usuario != null)
        //            {
        //                Autenticar(new SessaoWeb(context.Session, usuario));
        //                FormsAuthentication.SetAuthCookie(queryStringCook, false);
        //                return true;
        //            }
        //        }
        //        context.Response.Redirect("/Autenticacao/RecebeAcesso");
        //        return false;

        //    }
        //    return true;
        //}

        /// <summary>
        /// Verifica a permissão do usuário autenticado.
        /// </summary>
        /// <param name="context">HttpContextBase</param>
        /// <param name="metodo">Nome do método (Url de acesso) ao qual se deseja verificar a permissão de acesso do usuário</param>
        /// <returns></returns>
        public static bool TemPermissao(this HttpContextBase context, string metodo)
        {
            try
            {
                if (context.Session[context.Session.SessionID] != null)// || context.TemSessao())
                {
                    var sessaoWeb = context.Session[context.Session.SessionID] as SessaoWeb;

                    if (sessaoWeb?.Usuario.Menu != null && sessaoWeb.Usuario.Menu.Any())
                        return sessaoWeb.Usuario.Menu.Any(x => x.UrlAcesso == metodo);

                    return false;
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            FormsAuthentication.SignOut();
            if (context.Response.IsRequestBeingRedirected) return false;

            var url = WebConfig.Instancia.EnderecoDaAplicacao + "/Autenticacao/SessaoExpirada";
            context.Response.Redirect(url); //"/Autenticacao/SessaoExpirada"
            return false;
        }

        public static UsuarioLogado ObterUsuarioLogado(this HttpContextBase context)
        {
            if (context.Session[context.Session.SessionID] == null) return null;

            var sessaoWeb = context.Session[context.Session.SessionID] as SessaoWeb;

            return sessaoWeb.Usuario;
        }
    }
}