namespace Domain.Logic.Entities.Autenticacao
{
    using System;
    using Architecture;
    using static System.DateTime;
    public class WbsLogAcesso : BaseEntity
    {
        public WbsLogAcesso()
        {
            DataAcesso = Now;
        }

        public WbsLogAcesso(string chaveAcesso, string url, string ip)
        {
            ChaveAcesso = chaveAcesso;
            Url = url;
            Ip = ip;
            DataAcesso = Now;
        }

        public int WbsLogAcessoID { get; set; }
        public string ChaveAcesso { get; set; }
        public string Url { get; set; }
        public string Ip { get; set; }
        public string Parametro { get; set; }
        public DateTime DataAcesso { get; set; }
        public int? UsuarioWbsID { get; set; }

        public virtual UsuarioWbs UsuarioWbs { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(ChaveAcesso))
                AdicionarQuebraDeRegra("Informe a chave de acesso!");

            if (string.IsNullOrEmpty(Url))
                AdicionarQuebraDeRegra("Informe a url!");

            if (string.IsNullOrEmpty(Ip))
                AdicionarQuebraDeRegra("Informe o IP!");

            if (DataAcesso == MinValue)
                AdicionarQuebraDeRegra("Informe a data do acesso!");

            return EhValido;
        }
    }
}
