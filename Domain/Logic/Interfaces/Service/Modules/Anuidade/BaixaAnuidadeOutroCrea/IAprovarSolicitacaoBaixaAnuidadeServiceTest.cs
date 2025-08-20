namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Entities.Autenticacao;

    public interface IAprovarSolicitacaoBaixaAnuidadeServiceTest : IBaseService<SolicitacaoBaixaAnuidade>
    {
        SolicitacaoBaixaAnuidade DeferirOuIndeferirParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado);
        SolicitacaoBaixaAnuidade PodeDeferirParcelasDaSolicitacaoTeste(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade);
    }
}