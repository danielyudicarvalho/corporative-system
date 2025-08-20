using Application.Interfaces.Architecture;
using Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea;
using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Application.Interfaces.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    public interface IAprovarSolicitacaoBaixaAnuidadeApplication : IBaseApplication<SolicitacaoBaixaAnuidade>
    {
        void PodeDeferirOuIndeferirParcelasDaSolicitacao();
        void DeferirOuIndeferirParcelasDaSolicitacao(AprovarSolicitacaoBaixaAnuidadeViewModel vm);
    }
}