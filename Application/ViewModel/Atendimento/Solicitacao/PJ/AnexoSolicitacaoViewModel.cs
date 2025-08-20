using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Atendimento;

namespace Application.ViewModel.Atendimento.Solicitacao.PJ
{
    public class AnexoSolicitacaoViewModel
    {
        public Servico Servico { get; set; }
        public int SolicitacaoID { get; set; }
        public int SolicitacaoPessoaJuridicaItemID { get; set; }
        public Domain.Logic.Entities.Atendimento.Solicitacao Solicitacao { get; set; }
        public SolicitantePJViewModel Solicitante { get; set; }
        public string ActionRetorno { get; set; }
        public SolicitacaoPessoaJuridicaItem SolicitacaoPessoaJuridicaItem { get; set; }
    }
}