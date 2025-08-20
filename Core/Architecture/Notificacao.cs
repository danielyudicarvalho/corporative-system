using System.Linq;

namespace Core.Architecture
{
    public class Notificacao
    {
        public int QtdNotificacoesMensagemNovas { get; set; }
        public IQueryable<Logic.Administracao.Notificacao.Notificacao> Notificacoes { get; set; }

        public int QuantidadeUsuario { get; set; }
        public int QuantidadeArea { get; set; }
        public int QuantidadeSolicitacaoConcluidaUsuario { get; set; }

        public int Total()
        {
            int total = QuantidadeArea;
            total += QuantidadeUsuario == 0 ? QuantidadeSolicitacaoConcluidaUsuario : QuantidadeUsuario;
            return total;
        }
    }
}
