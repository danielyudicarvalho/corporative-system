namespace Wcf.Architecture
{
    using Application.Interfaces.Modules.Autenticacao;
    using DataContract.Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using System.Configuration;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    public abstract class ServicoBase
    {
        private string tagServico { get; set; } // cada serviço terá sua chave. cada serviço terá sua chave com a identificação após a palavra "ChaveDeAcesso" 
        private string tag => "ChaveDeAcesso" + tagServico;
        protected string SysKey => ConfigurationManager.AppSettings[tag];
        protected int QuantidadeRegistrosConsultaMobile => int.Parse(ConfigurationManager.AppSettings["QuantidadeRegistrosConsultaMobile"]);
        protected readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = BaseEntity.UsuarioSistemaID, Nome = "SISTEMA" };
        protected string NomeDoBancoArquivoAtivo => ConfigurationManager.AppSettings["NomeDoBancoArquivoAtivo"];

        protected string Mensagem { get; set; }
        protected bool EhValido { get; set; }

        protected ServicoBase()
        {
            EhValido = true;
        }

        protected bool ValidarSysKey(string tagServico, string sysKey)
        {
            if (string.IsNullOrEmpty(tagServico))
            {
                Mensagem += "Informe o serviço!";
                return EhValido = false;
            }

            this.tagServico = tagServico;

            if (string.IsNullOrEmpty(sysKey))
            {
                Mensagem += "Parâmetro chave não informado!";
                return EhValido = false;
            }

            if (!sysKey.Equals(SysKey))
            {
                Mensagem += "Chave de acesso inválida!";
                return EhValido = false;
            }

            return EhValido = true;
        }

        protected RetornoBase ValidarChaveAcessoEUrl(string chaveAcesso, string url, IUsuarioWbsApplication usuarioWbsApp)
        {
            var retorno = new RetornoBase();

            var usuarioWbs = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);

            if (usuarioWbs.EhValido) return retorno;

            retorno.AdicionarQuebraDeRegra(usuarioWbs.ObterMensagensPorExtenso());
            return retorno;
        }

        public string ObterUrl()
        {
            return System.Web.HttpContext.Current.Request.Url.AbsoluteUri;
        }

        protected string ObterIP()
        {
            var context = OperationContext.Current;
            var prop = context.IncomingMessageProperties;
            var endpoint = prop[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
            var ip = endpoint.Address;

            return ip;
        }
    }
}