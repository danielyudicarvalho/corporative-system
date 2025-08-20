namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Entities.Autenticacao;

    public interface IAprovarSolicitacaoBaixaAnuidadeService : IBaseService<SolicitacaoBaixaAnuidade>
    {
        SolicitacaoBaixaAnuidade PodeDeferirOuIndeferirParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado);
        SolicitacaoBaixaAnuidade DeferirOuIndeferirParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado);
    }
}