namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.ProfissionalSistema;
    using ViewModel.Cadastro.ProfissionalSistema.Confea;
    using ViewModel.Cadastro.ProfissionalSistema.Visualizar;
    using ViewModel.Cadastro.ProfissionalSistema.Visualizar.Home;
    using ViewModel.Receituario;

    public class ProfissionalSistemaApplication : BaseApplication<ProfissionalSistema>, IProfissionalSistemaApplication
    {
        private readonly IProfissionalSistemaService _service;
        private readonly IProfissionalSistemaRepository _repository;

        public ProfissionalSistemaApplication(IProfissionalSistemaService service, IProfissionalSistemaRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public VisualizarProfissionalSistemaHomeViewModel ObterParaVisualizarNaHome(int id)
        {
            return Mapper.Map<VisualizarProfissionalSistemaHomeViewModel>(_service.ObterPorID(id));
        }

        public VisualizarProfissionalSistemaViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarProfissionalSistemaViewModel>(_service.ObterPorID(id));
        }

        public string ObterCpf(int profissionalSistemaID)
        {
            return _service.ObterCpf(profissionalSistemaID);
        }

        public ProfissionalSistemaViewModel ObterConvertendoEmViewModel(int profissionalSistemaID)
        {
            return Mapper.Map<ProfissionalSistemaViewModel>(_service.ObterPorID(profissionalSistemaID));
        }

        public void Obter(int profissionalSistemaID)
        {
            Entidade = _service.ObterPorID(profissionalSistemaID);
        }

        public bool ExistePorProfissionalSistemaID(int profissionalSistemaID)
        {
            return _repository.ExistePorProfissionalSistemaID(profissionalSistemaID);
        }

        public IQueryable<ProfissionalSistema> ObterTodosNivelSuperiorGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros)
        {
            return _repository.ObterTodosNivelSuperiorGeracaoAnuidadeAutomatica(exercicio, profissionalSistemaID, quantidadeMaximaRegistros);
        }

        public IQueryable<ProfissionalSistema> ObterTodosNivelMedioGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros)
        {
            return _repository.ObterTodosNivelMedioGeracaoAnuidadeAutomatica(exercicio, profissionalSistemaID, quantidadeMaximaRegistros);
        }

        public List<int> ObterProfissionaisParaGerarDividaAutomatica(int exercicio)
        {
            return _repository.ObterProfissionaisParaGerarDividaAutomatica(exercicio).ToList().Select(x => x.PessoaID).ToList();
        }

        public IEnumerable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int[] exercicios)
        {
            return _repository.ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(exercicios);
        }

        public IEnumerable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int ultimoProfissionalID, int quantidadeMaximaRegistros)
        {
            return _repository.ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(ultimoProfissionalID,quantidadeMaximaRegistros);
        }

        public IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(int ultimoProfissionalID, int quantidadeMaximaRegistros, int ufRegistroID)
        {
            return _repository.ObterRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(ultimoProfissionalID, quantidadeMaximaRegistros, ufRegistroID);
        }

        public IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosComExercicioNaoQuite(int ultimoProfissionalID, int quantidadeMaximaRegistros)
        {
            return _repository.ObterRegistrosOuVistosComExercicioAtualNaoQuite(ultimoProfissionalID, quantidadeMaximaRegistros);
        }

        public void InativarProfissionalPelaManutencao(int profissionalSistemaID, EMotivoSituacaoProfissionalSistema motivoSituacao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InativarProfissionalPelaManutencao(profissionalSistemaID, motivoSituacao, usuarioLogado);
        }

        public void InformarRNP(int profissionalSistemaID, string rnp, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarRNP(profissionalSistemaID, rnp, usuarioLogado);
        }

        public IEnumerable<ProfissionalSimplificadoViewModel> ObterProfissionaisComIdMaiorQue(int profissionalID, int quantidadeMaximaRegistros)
        {
            return Mapper.Map<IEnumerable<ProfissionalSimplificadoViewModel>>(_repository.ObterProfissionaisComIdMaiorQue(profissionalID, quantidadeMaximaRegistros));
        }

        public int ObterTotalDeProfissionaisComIdMaiorQue(int profissionalID)
        {
            return _repository.ObterTotalDeProfissionaisComIdMaiorQue(profissionalID);
        }

        public ProfissionalParaEmissaoDeReceitaViewModel ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(EUF ufRegistro, string numeroRegistro)
        {
            var profissionalSistema = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);

            var viewModel = Mapper.Map<ProfissionalParaEmissaoDeReceitaViewModel>(profissionalSistema);
            viewModel.AdicionarMensagens(profissionalSistema.ObterMensagens());
            return viewModel;
        }

        public ProfissionalParaEmissaoDeReceitaViewModel ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(string cpf)
        {
            var profissionalSistema = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(cpf);

            var viewModel = Mapper.Map<ProfissionalParaEmissaoDeReceitaViewModel>(profissionalSistema);
            viewModel.AdicionarMensagens(profissionalSistema.ObterMensagens());
            return viewModel;
        }

        public ProfissionalParaEmissaoDeReceitaViewModel ObterProfissionalValidoParaEmissaoDeReceitaPorID(int profissionalID)
        {
            Entidade = _service.ObterProfissionalValidoParaEmissaoDeReceitaPorID(profissionalID);

            var viewModel = Mapper.Map<ProfissionalParaEmissaoDeReceitaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ProfissionalSimplificadoViewModel ObterProfissionalValidoParaCadastroConselheiro(string cpf)
        {
            Entidade = _service.ObterProfissionalValidoParaCadastroConselheiro(cpf);

            var viewModel = Mapper.Map<ProfissionalSimplificadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public IEnumerable<Select2> Select2QueryProfissionaisSistema(Select2Query param)
        {
            if (string.IsNullOrWhiteSpace(param?.q)) return Enumerable.Empty<Select2>();

            return _repository.ObterTodosPorNomeOuCpfOuNumeroRegistroOuNumeroVisto(param.q).ToList().Select(x => new Select2
            {
                id = x.PessoaID,
                text = $"{x.CpfCnpj.FormatarCPF()} - {x.Nome}"
            });
        }

        public IEnumerable<Select2> ObterProfissionaisLotadosNaAreaSelectList(int areaID)
        {
            return _repository.ObterProfissionaisLotadosNaArea(areaID).Select(x => new Select2 { text = x.Nome.ToUpper(), id = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public IEnumerable<Select2> ObterProfissionaisParaDistribuiProcessoAutoInfracaoPorAreaSelect2(int areaID)
        {
            return _repository.ObterProfissionaisParaDistribuiProcessoAutoInfracaoPorArea(areaID).AsEnumerable().Select(x => new Select2 { text = $"{x.PessoasAreasValidas.First(pa => pa.Area.InstanciasJulgadoras.Any(i => i.AreaID == areaID && i.Cargos.Any(c => c.CargoID == pa.CargoID))).Cargo.Nome} - {x.Nome.ToUpper()}", id = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public ProfissionalSistemaViewModel ObterProfissionalValidoPorCpfParaEmissaoDeCertidao(string cpf)
        {
            var profissionalSistema = _service.ObterProfissionalValidoParaEmissaoDeCertidao(cpf);

            var viewModel = Mapper.Map<ProfissionalSistemaViewModel>(profissionalSistema);
            viewModel.AdicionarMensagens(profissionalSistema.ObterMensagens());
            return viewModel;
        }

        public List<Select2> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoSelect2()
        {
            return _repository.ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelato().Select(x => new Select2 { text = x.Nome.ToUpper(), id = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public List<Select2> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadoraSelect2(int instanciaJulgadoraID)
        {
            return _repository.ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadora(instanciaJulgadoraID).ToList().Select(x => new Select2(x.PessoaID.ToString(), x.Nome.ToUpper())).Distinct().ToList();
        }

        public List<Select2> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaSelect2()
        {
            return _repository.ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnica().Select(x => new Select2 { text = x.Nome.ToUpper(), id = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public List<Select2> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadoraSelect2(int instanciaJulgadoraID)
        {
            return _repository.ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadora(instanciaJulgadoraID).ToList().Select(x => new Select2(x.PessoaID.ToString(), x.Nome.ToUpper())).Distinct().ToList();
        }

        public List<SelectListItem> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatados()
        {
            return _repository.ObterProfissionaisRelatoresQuePossuamProcessosAiRelatados().Select(x => new SelectListItem { Text = x.Nome.ToUpper(), Value = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public List<SelectListItem> ObterAtivosPorAutorizacaoAnalistaTecnico(ETipoAutorizacaoAnalistaTecnico autorizacao)
        {
            return _repository.ObterAtivosPorAutorizacaoAnalistaTecnico(autorizacao).Select(x => new SelectListItem { Text = x.Nome.ToUpper(), Value = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public List<Select2> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatadosNoPeriodo(DateTime dataInicio, DateTime dataFinal)
        {
            return _repository.ObterProfissionaisRelatoresQuePossuamProcessosAiRelatadosNoPeriodo(dataInicio, dataFinal).ToList().Select(x => new Select2(x.PessoaID, x.Nome.ToUpper())).Distinct().OrderBy(x => x.text).ToList();
        }

        public List<Select2> ObterProfissionaisRelatoresDeInstrucaoTecnicaNoPeriodo(DateTime dataInicio, DateTime dataFinal)
        {
            return _repository.ObterProfissionaisRelatoresDeInstrucaoTecnicaNoPeriodo(dataInicio, dataFinal).ToList().Select(x => new Select2(x.PessoaID, x.Nome.ToUpper())).Distinct().OrderBy(x => x.text).ToList();
        }

        public IQueryable<ProfissionalSistema> ObterPorIds(List<int> ids)
        {
            return _repository.ObterPorIds(ids);
        }

        public NovaAnotacaoCursoProfissionalSistemaViewModel ObterParaInserirAnotacaoCurso(int profissionalSistemaID)
        {
            Entidade = _service.ObterPorID(profissionalSistemaID);

            var viewModel = Mapper.Map<NovaAnotacaoCursoProfissionalSistemaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaAnotacaoCursoProfissionalSistemaViewModel InserirAnotacaoCurso(NovaAnotacaoCursoProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarAnotacaoCurso(Mapper.Map<ProfissionalSistemaAnotacaoCurso>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaAnotacaoCursoProfissionalSistemaViewModel CancelarAnotacaoCurso(int profissionalSistemaID, int profissionalSistemaAnotacaoCursoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarAnotacaoCurso(profissionalSistemaID, profissionalSistemaAnotacaoCursoID, usuarioLogado);

            var viewModel = Mapper.Map<NovaAnotacaoCursoProfissionalSistemaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<ProfissionalSistemaVistoTransmissaoConfeaViewModel> ObterVistosParaTransmitirParaAoConfea()
        {
            var profissionais = _repository.ObterVistosParaTransmitirParaAoConfea();
                               profissionais.ForEach(p => p.VerificaSePodeTransmitirVistoAoConfea());
            return Mapper.Map<List<ProfissionalSistemaVistoTransmissaoConfeaViewModel>>(profissionais.Where(p => p.EhValido));
        }

        public void AtualizarVistoTransmitidoAoConfea(int profissionalSistemaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarVistoTransmitidoAoConfea(profissionalSistemaID, usuarioLogado);
        }

        public void AdicionarLogTransmissaoVistoAoConfea(int profissionalSistemaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarLogTransmissaoVistoAoConfea(profissionalSistemaID, mensagem, usuarioLogado);
        }

        public IList<ProfissionalSimplificadoViewModel> ObterProfissionaisAtivosSemRNP()
        {
            return Mapper.Map<List<ProfissionalSimplificadoViewModel>>(_repository.ObterProfissionaisAtivosSemRNP());
        }

        public GerarExtratoEmissaoReceituarioBlocoViewModel GerarRelatorioExtratoEmissaoReceituarioBloco(GerarExtratoEmissaoReceituarioBlocoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.EstadoValido();
            if (!viewModel.EhValido) return viewModel;

            viewModel.EmissorDeRelatorio = new EmissorDeRelatorio
            {
                Formato = (EFormatoImpressao?)viewModel.FormatoImpressao ?? EFormatoImpressao.PDF,
                Arquivo = "Receituario/ExtratoEmissaoReceituarioBloco"
            };

            viewModel.EmissorDeRelatorio.AdicionarParametro("ProfissionalSistemaID", (usuarioLogado.EhProfissionalSistema ? usuarioLogado.PessoaID : viewModel.ProfissionalSistemaID).ToString());
            viewModel.EmissorDeRelatorio.AdicionarParametro("PeriodoInicial", viewModel.PeriodoInicial.DateToStr());
            viewModel.EmissorDeRelatorio.AdicionarParametro("PeriodoFinal", viewModel.PeriodoFinal.DateToStr());
            return viewModel;
        }

        public IList<ProfissionalSimplificadoViewModel> ObterProfissionaisAtivosComRNPPorUfDeRegistro(EUF uf)
        {
            return Mapper.Map<List<ProfissionalSimplificadoViewModel>>(_repository.ObterProfissionaisAtivosComRNPPorUfDeRegistro(uf));
        }

        public List<ProfissionalSistemaJsonSincronizacaoMobile> ObterProfissionaisParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros)
        {
            var profissionais = _repository.ObterProfissionaisParaGerarJsonSincronizaoMobile(quantidadeDeRegistros);
            if (!profissionais.Any()) return new List<ProfissionalSistemaJsonSincronizacaoMobile>();

            return profissionais.Select(p => new ProfissionalSistemaJsonSincronizacaoMobile(p)).ToList();
        }

        public List<int> ObterIdDosProfissionaisQueDevemTerSuasAnuidadeEnviadasAoConfea(int totalRegistros)
        {
            return _repository.ObterIdDosProfissionaisQueDevemTerSuasAnuidadeEnviadasAoConfea(totalRegistros);
        }

        public List<VisualizarProfissionalTituloRenovacaoTercoViewModel> ObterTitulosRenovacaoTercoPorProfissionalID(int profissionalSistemaID)
        {
            Entidade = _repository.ObterPorID(profissionalSistemaID);

            return Entidade != null ? Mapper.Map<List<VisualizarProfissionalTituloRenovacaoTercoViewModel>>(Entidade.Renovacoes) : new List<VisualizarProfissionalTituloRenovacaoTercoViewModel>();
        }
    }
}