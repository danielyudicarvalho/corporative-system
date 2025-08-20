namespace Application.Logic.DividaAtiva.Executiva
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Executiva;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.Executiva;
    using ViewModel.DividaAtiva.Executiva.Acompanhamento;
    using ViewModel.DividaAtiva.Executiva.Envio;
    using ViewModel.DividaAtiva.Executiva.Visualizar;
    public partial class DividaAtivaCobrancaExecucaoFiscalApplication : BaseApplication<DividaAtivaCobrancaExecucaoFiscal>, IDividaAtivaCobrancaExecucaoFiscalApplication
    {
        private readonly IDividaAtivaCobrancaExecucaoFiscalService _service;
        private readonly IDividaAtivaRepository _dividaAtivaRepository;
        private readonly IGerarBoletoDividaAtivaCobrancaExecucaoFiscalService _gerarBoletoService;
        private readonly IGerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService _gerar2ViaBoletoService;

        public DividaAtivaCobrancaExecucaoFiscalApplication(IDividaAtivaCobrancaExecucaoFiscalService service, IDividaAtivaRepository dividaAtivaRepository,
            IGerarBoletoDividaAtivaCobrancaExecucaoFiscalService gerarBoletoService, IGerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService gerar2ViaBoletoService)
        {
            _service = service;
            _dividaAtivaRepository = dividaAtivaRepository;
            _gerarBoletoService = gerarBoletoService;
            _gerar2ViaBoletoService = gerar2ViaBoletoService;
        }

        public CadastrarProcessosFisicosCobrancaExecutivaViewModel CadastrarProcessoJudicial(CadastrarProcessosFisicosCobrancaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CadastrarProcessoJudicial(Mapper.Map<DividaAtivaCobrancaExecucaoFiscal>(viewModel), viewModel.Valor ?? 0, viewModel.ObterIDsCDAsSelecionas(), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<ResultadoConsultaDividaAtivaCDAGeradaViewModel> ObterDividasComCDAGerada(string cpfCnpj)
        {
            return Mapper.Map<List<ResultadoConsultaDividaAtivaCDAGeradaViewModel>>(_dividaAtivaRepository.ObterComSituacaoCDAGeradaPorCpfCnpj(cpfCnpj));
        }

        public VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel ObterParaVisualizar(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            Entidade = _service.ObterPorID(dividaAtivaCobrancaExecucaoFiscalID);

            var viewModel = Mapper.Map<VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EnviarProcessoExecucaoFiscalViewModel EnviarProcessoParaExecucaoFiscal(EnviarProcessoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EnviarProcessoParaExecucaoFiscal(viewModel.Processos.Where(t => t.Selecionado).Select(x => x.DividaAtivaID).ToList(), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InformarDadosExecucaoFiscalViewModel ObterParaInformarDadosExecucaoFiscal(int id)
        {
            Entidade = _service.ObterPorID(id);

            return Mapper.Map<InformarDadosExecucaoFiscalViewModel>(Entidade);
        }

        public InformarDadosExecucaoFiscalViewModel InformarDadosExecucaoFiscal(InformarDadosExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDadosExecucaoFiscal(Mapper.Map<DividaAtivaCobrancaExecucaoFiscal>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public AcompanhamentoExecucaoFiscalViewModel NovoAcompanhamento(AcompanhamentoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.NovoAcompanhamento(Mapper.Map<DividaAtivaExecucaoFiscalAcompanhamento>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public CancelarAcompanhamentoExecucaoFiscalViewModel CancelarAcompanhamento(CancelarAcompanhamentoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarAcompanhamento(Mapper.Map<DividaAtivaExecucaoFiscalAcompanhamento>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public InformarQuitacaoExecucaoFiscalViewModel InformarQuitacaAcao(InformarQuitacaoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarQuitacaoAcao(Mapper.Map<DividaAtivaCobrancaExecucaoFiscal>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public AlterarSituacaoCobrancaExecutivaViewModel AlterarSituacao(AlterarSituacaoCobrancaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarSituacao(viewModel.DividaAtivaCobrancaExecucaoFiscalID, viewModel.Justificativa, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }
    }
}