using System.Linq;

namespace Application.ViewModel.Atendimento.Solicitacao
{
    public class PesquisaSolicitacaoesExcepcionalidadeViewModel
    {
        public int? ExcepcionalidadeSelecionadaID { get; set; }
        public IQueryable<Domain.Logic.Entities.Atendimento.Solicitacao> Excepcionalidades { get; set; }
    }
}