namespace Application.ViewModel.Administracao.Notificacao
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class NotificacaoLidaViewModel
    {
        public int UsuarioID { get; set; }
        public int NotificacaoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Usuario { get; set; }
    }
}
