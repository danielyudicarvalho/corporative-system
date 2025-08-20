namespace Application.ViewModel.Administracao.Notificacao
{
    using System.Collections.Generic;
    using System;
    using Autenticacao.Perfil;
    using Autenticacao.Usuario;
    public class VisualizarNotificacaoDetalhadaViewModel
    {
        public int NotificacaoID { get; set; }
        public string Titulo { get; set; }
        public string Mensagem { get; set; }
        public string Resumo { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public string Usuario { get; set; }
        public IEnumerable<NotificacaoLidaViewModel> NotificacoesLidas { get; set; }
        public IEnumerable<PerfilViewModel> Perfis { get; set; }
        public IEnumerable<VisualizarUsuarioViewModel> Usuarios { get; set; }
    }
}
