using System;
using System.Globalization;
using System.Linq;
using System.Web;
using Commons.Log;
using Commons.Util;
using Domain.Logic.Entities.Autenticacao;

namespace MVC.Architecture
{
    public static class AutenticacaoCookie
    {
        public static bool AutenticarUsuarioCookie(UsuarioLogado usuario)
        {
            try
            {
                if (usuario == null)
                    return false;

                //Criando um objeto cookie
                var userCookie = new HttpCookie("creams")
                {
                    Value = Cryptography.Criptografar(usuario.UsuarioID.ToString(CultureInfo.InvariantCulture)),
                    Expires = DateTime.Now.AddHours(8)
                };

                //Setando o ID do usuário no cookie

                //Definindo o prazo de vida do cookie

                //Adicionando o cookie no contexto da aplicação
                HttpContext.Current.Response.Cookies.Add(userCookie);

                return true;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }


        public static void DesautenticarCookie()
        {
            if (!HttpContext.Current.Request.Cookies.AllKeys.Contains("creams")) return;

            var cookie = HttpContext.Current.Request.Cookies["creams"];

            if (cookie == null) return;

            cookie.Expires = DateTime.Now.AddDays(-1);
            HttpContext.Current.Response.Cookies.Add(cookie);
        }
    }
}