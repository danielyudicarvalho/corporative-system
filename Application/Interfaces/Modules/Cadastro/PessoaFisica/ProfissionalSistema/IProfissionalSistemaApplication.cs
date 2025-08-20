namespace Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.ProfissionalSistema;
    using ViewModel.Cadastro.ProfissionalSistema.Confea;
    using ViewModel.Cadastro.ProfissionalSistema.Visualizar;
    using ViewModel.Cadastro.ProfissionalSistema.Visualizar.Home;
    using ViewModel.Receituario;
    public interface IProfissionalSistemaApplication : IBaseApplication<ProfissionalSistema>
    {
        VisualizarProfissionalSistemaHomeViewModel ObterParaVisualizarNaHome(int id);
        VisualizarProfissionalSistemaViewModel ObterParaVisualizar(int id);
        List<VisualizarProfissionalTituloRenovacaoTercoViewModel> ObterTitulosRenovacaoTercoPorProfissionalID(int profissionalSistemaID);
        string ObterCpf(int profissionalSistemaID);
        ProfissionalSistemaViewModel ObterConvertendoEmViewModel(int profissionalSistemaID);
        void Obter(int profissionalSistemaID);
        bool ExistePorProfissionalSistemaID(int value);
        IQueryable<ProfissionalSistema> ObterTodosNivelSuperiorGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros);
        IQueryable<ProfissionalSistema> ObterTodosNivelMedioGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros);
        List<int> ObterProfissionaisParaGerarDividaAutomatica(int exercicio);
        IEnumerable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int[] exercicios);
        IEnumerable<ProfissionalSimplificadoViewModel> ObterProfissionaisComIdMaiorQue(int profissionalID, int quantidadeMaximaRegistros);
        int ObterTotalDeProfissionaisComIdMaiorQue(int profissionalID);
        IEnumerable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int ultimoProfissionalID, int quantidadeMaximaRegistros);

        IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(int ultimoProfissionalID, int quantidadeMaximaRegistros, int ufRegistroID);

        IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosComExercicioNaoQuite(int ultimoProfissionalID, int quantidadeMaximaRegistros);


        List<int> ObterIdDosProfissionaisQueDevemTerSuasAnuidadeEnviadasAoConfea(int totalRegistros);
        void InativarProfissionalPelaManutencao(int profissionalSistemaID, EMotivoSituacaoProfissionalSistema motivoSituacao, UsuarioLogado usuarioLogado);
        void InformarRNP(int profissionalSistemaID, string rnp, UsuarioLogado usuarioLogado);
        ProfissionalParaEmissaoDeReceitaViewModel ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(EUF ufRegistro, string numeroRegistro);
        ProfissionalParaEmissaoDeReceitaViewModel ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(string cpf);
        ProfissionalParaEmissaoDeReceitaViewModel ObterProfissionalValidoParaEmissaoDeReceitaPorID(int profissionalID);
        ProfissionalSimplificadoViewModel ObterProfissionalValidoParaCadastroConselheiro(string cpf);
        IEnumerable<Select2> Select2QueryProfissionaisSistema(Select2Query param);
        IEnumerable<Select2> ObterProfissionaisLotadosNaAreaSelectList(int areaID);
        ProfissionalSistemaViewModel ObterProfissionalValidoPorCpfParaEmissaoDeCertidao(string cpf);
        List<Select2> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoSelect2();
        List<Select2> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaSelect2();
        List<Select2> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadoraSelect2(int instanciaJulgadoraID);
        List<Select2> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadoraSelect2(int instanciaJulgadoraID);
        List<SelectListItem> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatados();
        List<SelectListItem> ObterAtivosPorAutorizacaoAnalistaTecnico(ETipoAutorizacaoAnalistaTecnico autorizacao);
        List<Select2> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatadosNoPeriodo(DateTime dataInicio, DateTime dataFinal);
        List<Select2> ObterProfissionaisRelatoresDeInstrucaoTecnicaNoPeriodo(DateTime dataInicio, DateTime dataFinal);
        IQueryable<ProfissionalSistema> ObterPorIds(List<int> ids);
        NovaAnotacaoCursoProfissionalSistemaViewModel ObterParaInserirAnotacaoCurso(int profissionalSistemaID);
        NovaAnotacaoCursoProfissionalSistemaViewModel InserirAnotacaoCurso(NovaAnotacaoCursoProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado);
        NovaAnotacaoCursoProfissionalSistemaViewModel CancelarAnotacaoCurso(int profissionalSistemaID, int profissionalSistemaAnotacaoCursoID, UsuarioLogado usuarioLogado);
        List<ProfissionalSistemaVistoTransmissaoConfeaViewModel> ObterVistosParaTransmitirParaAoConfea();
        void AtualizarVistoTransmitidoAoConfea(int profissionalSistemaID, UsuarioLogado usuarioLogado);
        void AdicionarLogTransmissaoVistoAoConfea(int profissionalSistemaID, string mensagem, UsuarioLogado usuarioLogado);
        IList<ProfissionalSimplificadoViewModel> ObterProfissionaisAtivosSemRNP();
        GerarExtratoEmissaoReceituarioBlocoViewModel GerarRelatorioExtratoEmissaoReceituarioBloco(GerarExtratoEmissaoReceituarioBlocoViewModel viewModel, UsuarioLogado usuarioLogado);
        IList<ProfissionalSimplificadoViewModel> ObterProfissionaisAtivosComRNPPorUfDeRegistro(EUF uf);
        IEnumerable<Select2> ObterProfissionaisParaDistribuiProcessoAutoInfracaoPorAreaSelect2(int areaID);
        List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros);
    }
}