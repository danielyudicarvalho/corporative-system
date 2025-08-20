namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using System;
    using static System.DateTime;
    public class UsuarioHistoricoLogAcesso : BaseEntity
    {
        public UsuarioHistoricoLogAcesso() { }

        public UsuarioHistoricoLogAcesso(string action, string controller,string parametro, string url,DateTime dataAcesso,UsuarioLogado usuarioLogado)
        {
            Url = url;
            Action = action;
            Controller = controller;
            Parametro = parametro;
            UsuarioID = usuarioLogado.UsuarioID;
            GrupoAcessoPerfilID = usuarioLogado.GrupoAcessoPerfilID;
            DataAcesso = dataAcesso;
            Ip = usuarioLogado.Ip;
        }

        public int UsuarioHistoricoLogAcessoID { get; set; }
        public int UsuarioID { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public DateTime DataAcesso { get; set; }
        public string Ip { get; set; }
        public string Controller { get; set; }
        public string Action { get; set; }
        public string Parametro { get; set; }
        public string Url { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual GrupoAcessoPerfil GrupoAcessoPerfil { get; set; }

        public override bool EstadoValido()
        {
            if (GrupoAcessoPerfilID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o grupo de acesso!");

            if (DataAcesso == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data do acesso!");

            return EhValido;
        }
    }
}