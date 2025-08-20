namespace Application.Logic.Anuidade
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Anuidade;
    using ViewModel.Anuidade.Empresa;
    using ViewModel.Anuidade.Empresa.Visualizar;
    using ViewModel.Anuidade.Imprimir;
    using ViewModel.Anuidade.Profissional;
    using ViewModel.Anuidade.Profissional.Visualizar;
    using ViewModel.SistemaLegado.Anuidade.Visualizar;
    using static System.DateTime;

    public class AnuidadeApplication : BaseApplication<Titulo>, IAnuidadeApplication
    {
        private readonly ITituloFinanceiroRepository _repository;
        private readonly IAnuidadeProfissionalRepository _anuidadeProfissionalRepository;
        private readonly IAnuidadeEmpresaRepository _anuidadeEmpresaRepository;
        private readonly IGerarBoletoAnuidadeService _gerarBoletoAnuidadeService;
        private readonly IAnuidadeProfissionalParcelaRepository _anuidadeProfissionalParcelaRepository;
        private readonly IAnuidadeEmpresaParcelaRepository _anuidadeEmpresaParcelaRepository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IEmpresaSistemaRepository _empresaSistemaRepository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IAnuidadeEmpresaSistemaLegadoRepository _anuidadeEmpresaSistemaLegadoRepository;
        private readonly IAnuidadeProfissionalSistemaLegadoRepository _anuidadeProfissionalSistemaLegadoRepository;
        private readonly IGeraAnuidadeProfissionalService _geraAnuidadeProfissionalService;
        private readonly IGeraAnuidadeEmpresaService _geraAnuidadeEmpresaService;

        public AnuidadeApplication(ITituloFinanceiroRepository repository, IAnuidadeProfissionalRepository anuidadeProfissionalRepository, IAnuidadeEmpresaRepository anuidadeEmpresaRepository,
            IGerarBoletoAnuidadeService gerarBoletoAnuidadeService, IAnuidadeProfissionalParcelaRepository anuidadeProfissionalParcelaRepository,
            IAnuidadeEmpresaParcelaRepository anuidadeEmpresaParcelaRepository, IProfissionalSistemaRepository profissionalSistemaRepository, IEmpresaSistemaRepository empresaSistemaRepository,
            ICriterioCobrancaRepository criterioCobrancaRepository, IAnuidadeEmpresaSistemaLegadoRepository anuidadeEmpresaSistemaLegadoRepository,
            IAnuidadeProfissionalSistemaLegadoRepository anuidadeProfissionalSistemaLegadoRepository, IGeraAnuidadeProfissionalService geraAnuidadeProfissionalService,
            IGeraAnuidadeEmpresaService geraAnuidadeEmpresaService)
        {
            _repository = repository;
            _anuidadeProfissionalRepository = anuidadeProfissionalRepository;
            _anuidadeEmpresaRepository = anuidadeEmpresaRepository;
            _gerarBoletoAnuidadeService = gerarBoletoAnuidadeService;
            _anuidadeProfissionalParcelaRepository = anuidadeProfissionalParcelaRepository;
            _anuidadeEmpresaParcelaRepository = anuidadeEmpresaParcelaRepository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _empresaSistemaRepository = empresaSistemaRepository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _anuidadeEmpresaSistemaLegadoRepository = anuidadeEmpresaSistemaLegadoRepository;
            _anuidadeProfissionalSistemaLegadoRepository = anuidadeProfissionalSistemaLegadoRepository;
            _geraAnuidadeProfissionalService = geraAnuidadeProfissionalService;
            _geraAnuidadeEmpresaService = geraAnuidadeEmpresaService;
        }

        public ImpressaoAnuidadeViewModel ObterAnuidadeParaImpressao(int tituloID)
        {
            Entidade = _repository.ObterPorID(tituloID);

            var viewModel = new ImpressaoAnuidadeViewModel();
            if (Entidade == null)
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível obter a anuidade!");
                return viewModel;
            }

            viewModel = Mapper.Map<ImpressaoAnuidadeViewModel>(Entidade);
            if (!viewModel.EhValido)
            {
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
                return viewModel;
            }

            Entidade.VerificaSeEhDeAnuidadeProporcionalDeReabilitacaoComAnuidadeAnteriorEmAberto();
            if (!Entidade.EhValido)
            {
                viewModel.EhValido = false;
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
                return viewModel;
            }

            if (Entidade.EhParcelamento || Entidade.TituloEhDeAnuidadeDiferenteDeIntegral() && Entidade.PossuiPagamentoComBaixaAutomatica()) return viewModel;

            Entidade.ValidarAtualizacaoDeTituloDeAnuidade();
            viewModel.PermiteAtualizarAnuidade = Entidade.EhValido;
            return viewModel;
        }

        public ImpressaoAnuidadeViewModel GerarBoletoPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarBoletoAnuidadeService.GerarBoletoPorParcela(tituloID, numeroParcela, usuarioLogado);

            var viewModel = Mapper.Map<ImpressaoAnuidadeViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;

        }

        public List<int> ObterExerciciosEmAbertoParaGerarCobrancaAnuidade(ETipoPessoa tipoPessoa)
        {
            switch (tipoPessoa)
            {
                case ETipoPessoa.FÍSICA:
                    return _anuidadeProfissionalRepository.ObterExerciciosEmAbertoParaGerarCobrancaAnuidade().Distinct().ToList();
                case ETipoPessoa.JURÍDICA:
                    return _anuidadeEmpresaRepository.ObterExerciciosEmAbertoParaGerarCobrancaAnuidade();
                default:
                    return new List<int>();
            }
        }

        public AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancarioViewModel ConfigurarViewModelAtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario()
        {
            return new AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancarioViewModel
            {
                AnuidadeProfissionalParcelas = _anuidadeProfissionalParcelaRepository.ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas().Select(Mapper.Map<AnuidadeProfissionalParcelaViewModel>).AsQueryable(),
                AnuidadeEmpresaParcelas = _anuidadeEmpresaParcelaRepository.ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas().Select(Mapper.Map<AnuidadeEmpresaParcelaViewModel>).AsQueryable()
            };
        }

        public VisualizarAnuidadeViewModel ConfigurarViewModelVisualizar(VisualizarAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.PessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : viewModel.PessoaID;
            viewModel.UsuarioLogado = usuarioLogado;

            var profisisonalSistema = _profissionalSistemaRepository.ObterPorID(viewModel.PessoaID);
            if (profisisonalSistema != null)
            {
                viewModel.CpfCnpj = profisisonalSistema.CpfCnpj;
                viewModel.NomeOuRazaoSocial = profisisonalSistema.Nome;
                viewModel.SituacaoProfissionalValorID = profisisonalSistema.SituacaoProfissionalValorID;
                viewModel.DataInicioMultaAnuidade = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)profisisonalSistema.TipoCriterioCobrancaAnuidade, Today.Year)?.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)?.DataInicio;
                viewModel.AnuidadesProfissional = Mapper.Map<List<VisualizarAnuidadeProfissionalViewModel>>(profisisonalSistema.AnuidadesProfissionalValidas);
               // viewModel.AnuidadesProfissionalGalera = Mapper.Map<List<VisualizarAnuidadeProfissionalSistemaLegadoViewModel>>(_anuidadeProfissionalSistemaLegadoRepository.ObterAnuidadesPorCpf(profisisonalSistema.CpfCnpj));
                viewModel.PossuiRenegociacaoEmAberto = profisisonalSistema.PossuiRenegociacaoEmAberto();
                viewModel.QuantidadeExerciciosEmAberto = profisisonalSistema.QuantidadeDeExerciciosEmAberto();
                return viewModel;
            }

            var empresaSistema = _empresaSistemaRepository.ObterPorID(viewModel.PessoaID);

            if (empresaSistema == null)
            {                
                viewModel.AdicionarQuebraDeRegra("A visualização de anuidades só está disponível para profissional ou empresa com registro!");
                return viewModel;
            }

            viewModel.CpfCnpj = empresaSistema.CpfCnpj;
            viewModel.NomeOuRazaoSocial = empresaSistema.RazaoSocial ?? empresaSistema.Nome;
            viewModel.SituacaoEmpresaSistemaValorID = empresaSistema.SituacaoEmpresaSistemaValorID;
            viewModel.DataInicioMultaAnuidade = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ, Today.Year)?.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)?.DataInicio;
            viewModel.AnuidadesEmpresa = Mapper.Map<List<VisualizarAnuidadeEmpresaViewModel>>(empresaSistema.AnuidadesEmpresaValidas);
            //viewModel.AnuidadesEmpresaGalera = Mapper.Map<List<VisualizarAnuidadeEmpresaSistemaLegadoViewModel>>(_anuidadeEmpresaSistemaLegadoRepository.ObterAnuidadesPorCnpj(empresaSistema.CpfCnpj));
            viewModel.PossuiRenegociacaoEmAberto = empresaSistema.PossuiRenegociacaoEmAberto();
            viewModel.QuantidadeExerciciosEmAberto = empresaSistema.QuantidadeDeExerciciosEmAberto();
            return viewModel;
        }

        public void AtualizarDividaExercicio(int pessoaID, int ano, UsuarioLogado usuarioLogado)
        {
            if (_profissionalSistemaRepository.ExistePorProfissionalSistemaID(pessoaID))
            {
                Entidade = _geraAnuidadeProfissionalService.AtualizarDividaExercicio(pessoaID, ano, usuarioLogado);
                return;
            }

            Entidade = _geraAnuidadeEmpresaService.AtualizarDividaExercicio(pessoaID, ano, usuarioLogado);
        }
    }
}