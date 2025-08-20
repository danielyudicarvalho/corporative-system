namespace Application.ViewModel.Administracao.Notificacao
{
    using System.Collections.Generic;
    using System;
    public class VisualizarNotificacaoViewModel
    {
        public int NotificacaoID { get; set; }
        public string Titulo { get; set; }
        public string Mensagem { get; set; }
        public string Resumo { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public string Usuario { get; set; }
        public IEnumerable<NotificacaoLidaViewModel> NotificacoesLidas { get; set; } = new List<NotificacaoLidaViewModel>();
    }
}
