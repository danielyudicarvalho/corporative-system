namespace Test.Logic.Builders.Autenticacao.Wbs
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    public class WbsLogAcessoBuilder
    {
        private int wbsLogAcessoID ;
        private string chaveAcesso ;
        private string url ;
        private string ip ;
        private string parametro ;
        private DateTime dataAcesso ;
        private int? usuarioWbsID ;
        private UsuarioWbs usuarioWbs ;

        public static WbsLogAcessoBuilder criarUmNovoWbsLogAcesso()
        {
            return new WbsLogAcessoBuilder();
        }

        public WbsLogAcessoBuilder ComWbsLogAcessoID(int wbsLogAcessoID)
        {
            this.wbsLogAcessoID = wbsLogAcessoID;
            return this;
        }

        public WbsLogAcessoBuilder ComWbsChaveAcesso(string chaveAcesso)
        {
            this.chaveAcesso = chaveAcesso;
            return this;
        }

        public WbsLogAcessoBuilder ComUrl(string url)
        {
            this.url = url;
            return this;
        }

        public WbsLogAcessoBuilder ComIp(string ip)
        {
            this.ip = ip;
            return this;
        }

        public WbsLogAcessoBuilder ComParametro(string parametro)
        {
            this.parametro = parametro;
            return this;
        }

        public WbsLogAcessoBuilder ComDataAcesso(DateTime dataAcesso)
        {
            this.dataAcesso = dataAcesso;
            return this;
        }

        public WbsLogAcessoBuilder ComUsuarioWbsID(int usuarioWbsID)
        {
            this.usuarioWbsID = usuarioWbsID;
            return this;
        }

        public WbsLogAcessoBuilder ComUsuarioWbs(UsuarioWbs usuarioWbs)
        {
            this.usuarioWbs = usuarioWbs;
            return this;
        }

        public WbsLogAcesso Criar()
        {
            return new WbsLogAcesso
            {
                WbsLogAcessoID = wbsLogAcessoID,
                ChaveAcesso = chaveAcesso,
                Url = url,
                Ip = ip,
                Parametro = parametro,
                DataAcesso = dataAcesso,
                UsuarioWbsID = usuarioWbsID,
                UsuarioWbs = usuarioWbs
            };
        }
    }
}
