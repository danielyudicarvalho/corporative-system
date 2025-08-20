using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    public interface ISolicitacaoBaixaAnuidadeServiceTest : IBaseService<SolicitacaoBaixaAnuidade>
    {
        SolicitacaoBaixaAnuidade PodeRealizarSolicitacao(ProfissionalSistema profissionalSistema);
        SolicitacaoBaixaAnuidade Inserir(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, string nomeDoBancoArquivoAtivo);
        SolicitacaoBaixaAnuidade PodeDeferirOuIndeferirParcelasDaSolicitacao(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade);
        SolicitacaoBaixaAnuidade PodeInformarPagamentoParcela(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade);
        SolicitacaoBaixaAnuidade InformarPagamentoParcela(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, string nomeDoBancoArquivoAtivo);
        void EstadoValidoAvaliarParcelasDaSolicitacaoTeste(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade);
    }
}