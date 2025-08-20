namespace Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Cadastro;
    using Entities.Processo;
    using Entities.Processo.AutoInfracao;
    using System.Collections.Generic;
    using System.Linq;

    public interface IProcessoAutoInfracaoRepository : IBaseRepositorio<ProcessoAutoInfracao>
    {
        bool ExisteProcessoAdministrativoVinculado(int processoAdministrativoID);
        ProcessoAutoInfracao ObterPorNumeroProtocolo(string numeroProtocolo);
        ProcessoAutoInfracao ObterPorNumeroProtocoloCpfCnpjAutuado(string numeroProtocolo, string cpfCnpj);
        IQueryable<ProcessoAutoInfracao> ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados();
        IQueryable<ProcessoAutoInfracao> ObterProcessosComParcelasEmAbertoQueForamPagas();
        IQueryable<ProcessoAutoInfracao> ObterProcessosComConfissaoDividaQueForamAssinadas();
        IQueryable<ProcessoAutoInfracao> ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados();
        IQueryable<ProcessoAutoInfracao> ObterProcessosComSituacaoEmPagamentoQueForamQuitados();
        IQueryable<ProcessoAutoInfracao> ObterProcessosQueForamQuitadosSemConfissaoDeDividaENaoEstejamComSituacaoMultaQuitada();
        IQueryable<ProcessoAutoInfracao> ObterProcessosCujaAsParcelasDaConfissaoEstaoComBoletosSubstituidos();
        IQueryable<ProcessoAutoInfracao> ObterProcessosCujaAsParcelasDaConfissaoNaoEstaoComBoletoPreenchidosMasJaForamGerados();
        IQueryable<ProcessoAutoInfracao> ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(string cpfCnpj);
        IQueryable<ProcessoAutoInfracao> ObterProcessosCujoOficioDoJulgamentoFoiAssinadoENaoPossuiVinculoDePostagem();
        IQueryable<ProcessoAutoInfracao> ObterProcessosAguardandoDecisaoPorAreaID(int areaID);
        IQueryable<ProcessoAutoInfracao> ObterProcessosParaDistribuicaoEmLote(int instanciaJulgadoraID, ENivelInstanciaProcesso nivelInstancia, ESituacaoProcessoAutoInfracao situacaoProcessoAI, EBoleano processosComInstrucao, ETipoProcessoAutoInfracao? tipoProcessoProcessoAIValorID = null, int? conselheiroPessoaID = null);
        IQueryable<ProcessoAutoInfracao> ObterProcessosParaInstrucaoTecnicaEmLote(int instanciaJulgadoraID, ENivelInstanciaProcesso nivelInstancia, ESituacaoProcessoAutoInfracao situacaoProcessoAI, ETipoProcessoAutoInfracao? tipoProcessoProcessoAIValorID = null, int? analistaTecnicoPessoaID = null);
        List<ProcessoAutoInfracao> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
        List<ProcessoMotivo> ObterTodosOsMotivosPorSituacaoNulidade(int? processoInstanciaID);
        List<Pessoa> ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracao(ESituacaoProcessoAutoInfracao situacao);
        IQueryable<ProcessoAutoInfracao> ObterProcessosParaAtualizarDataPrevisaoTermoInicial();
    }
}