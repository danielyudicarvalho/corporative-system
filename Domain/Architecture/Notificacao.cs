namespace Domain.Architecture
{
    using System.Linq;

    public class Notificacao
    {
        public int QtdNotificacoesMensagemNovas { get; set; }
        public IQueryable<Logic.Entities.Administracao.Notificacao.Notificacao> Notificacoes { get; set; }
        public IQueryable<Logic.Entities.Administracao.Notificacao.Notificacao> NotificacoesNaoLidas { get; set; }

        public int QuantidadeUsuario { get; set; }
        public int QuantidadeArea { get; set; }
        public int QuantidadeSolicitacaoConcluidaUsuario { get; set; }

        public int Total()
        {
            var total = QuantidadeArea;
            total += QuantidadeUsuario == 0 ? QuantidadeSolicitacaoConcluidaUsuario : QuantidadeUsuario;
            return total;
        }
    }
}