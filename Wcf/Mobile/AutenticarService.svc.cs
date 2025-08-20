namespace Wcf.Mobile
{
    using System;
    using Architecture;
    using DataContract.Mobile;
    using System.Configuration;

    public class AutenticarService : ServicoBase, IAutenticarService
    {
        public AutenticarService()
        {
        }

        public Login Autenticar(Login login)
        {
            try
            {
                if (login == null)
                    login = new Login();

                if (!string.IsNullOrWhiteSpace(login.Usuario) && !string.IsNullOrWhiteSpace(login.Senha))
                    login = new Login { Nome = "Willyan dos Santos de Oliveira", PessoaID = 16, ChaveAcesso = ConfigurationManager.AppSettings["ChaveDeAcesso"] };
                else
                {
                    login.EhValido = false;
                    login.Mensagem = "Obrigatório informar usuario e senha para login";
                }
            }
            catch (Exception ex)
            {
                login.EhValido = false;
                login.Mensagem = ex.Message;
            }
            return login;
        }
    }
}
