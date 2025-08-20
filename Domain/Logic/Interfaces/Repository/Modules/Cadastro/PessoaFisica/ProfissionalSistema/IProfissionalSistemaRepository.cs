namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Entities.Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IProfissionalSistemaRepository : IBaseRepositorio<ProfissionalSistema>
    {
        ProfissionalSistema ObterPorCpf(string cpf);
        ProfissionalSistema ObterPorID(int profissionalSistemaID);
        string ObterCpfPorID(int profissionalSistemaID);
        IQueryable<ProfissionalSistema> ObterTodosNivelSuperiorGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros);
        IQueryable<ProfissionalSistema> ObterTodosNivelMedioGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros);
        IQueryable<ProfissionalSistema> ObterProfissionaisParaGerarDividaAutomatica(int exercicio);
        bool ExistePorProfissionalSistemaID(int profissionalSistemaID);
        bool ExistePorCpf(string cpf);
        IQueryable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int[] exercicios);
        IEnumerable<ProfissionalSistema> ObterProfissionaisComIdMaiorQue(int profissionalID, int quantidadeMaximaRegistros);
        int ObterTotalDeProfissionaisComIdMaiorQue(int profissionalID);
        ProfissionalSistema ObterPorNumeroRegistroUFRegistro(string numeroRegistro, EUF ufRegistro);
        IEnumerable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int ultimoProfissionalID, int quantidadeMaximaRegistros);
        IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(int ultimoProfissionalID, int quantidadeMaximaRegistros, int ufRegistroID);

        IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosComExercicioAtualNaoQuite(int ultimoProfissionalID, int quantidadeMaximaRegistros);

        IEnumerable<ProfissionalSistema> ObterProfissionaisParaRenovacaoDoTerco(int exercicio, DateTime dataLimitePagamento);
        IQueryable<ProfissionalSistema> ObterTodosPorNomeOuCpfOuNumeroRegistroOuNumeroVisto(string parametro);
        IQueryable<ProfissionalSistema> ObterProfissionaisLotadosNaArea(int areaID);
        IQueryable<ProfissionalSistema> ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(int instanciaJulgadoraID, int profissionalPessoaID);
        IQueryable<ProfissionalSistema> ObterAnalistasTecnicosQuePodemRelatarInstrucaoTecnicaPelaInstanciaJulgadoraExcetoProfissionalPessoaID(int instanciaJulgadoraID, int profissionalPessoaID);
        IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelato();
        IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadora(int instanciaJulgadoraID);
        IQueryable<ProfissionalSistema> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnica();
        IQueryable<ProfissionalSistema> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadora(int instanciaJulgadoraID);
        IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatados();
        IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatadosNoPeriodo(DateTime dataInicio, DateTime dataFinal);
        IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresDeInstrucaoTecnicaNoPeriodo(DateTime dataInicio, DateTime dataFinal);
        IQueryable<ProfissionalSistema> ObterPorIds(List<int> ids);
        IQueryable<ProfissionalSistema> ObterParaTransmissaoConfeaPorSituacaoEMotivo(ESituacaoProfissionalSistema situacao, EMotivoSituacaoProfissionalSistema? motivoSituacaoProfissional);
        List<ProfissionalSistema> ObterVistosParaTransmitirParaAoConfea();
        IQueryable<ProfissionalSistema> ObterProfissionaisAtivosSemRNP();
        IQueryable<ProfissionalSistema> ObterProfissionaisAtivosComRNPPorUfDeRegistro(EUF uf);
        ProfissionalSistema ObterPresidenteOuVicePresidenteEmExercicio();
        ProfissionalSistema ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(int areaID);
        IQueryable<ProfissionalSistema> ObterAtivosPorAutorizacaoAnalistaTecnico(ETipoAutorizacaoAnalistaTecnico autorizacao);
        IQueryable<ProfissionalSistema> ObterProfissionaisParaDistribuiProcessoAutoInfracaoPorArea(int areaID);
        List<ProfissionalSistema> ObterProfissionaisParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros);
        List<int> ObterIdDosProfissionaisQueDevemTerSuasAnuidadeEnviadasAoConfea(int totalRegistros);
        List<ProfissionalSistema> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
    }
}