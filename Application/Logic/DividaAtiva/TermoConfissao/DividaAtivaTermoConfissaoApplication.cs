namespace Application.Logic.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.TermoConfissao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.TermoConfissao;
    using ViewModel.DividaAtiva.TermoConfissao.Novo;
    using ViewModel.DividaAtiva.Visualizar;

    public partial class DividaAtivaTermoConfissaoApplication : BaseApplication<DividaAtivaTermoConfissao>, IDividaAtivaTermoConfissaoApplication
    {
        private readonly IDividaAtivaRepository dividaAtivaRepository;
        private readonly IDividaAtivaTermoConfissaoRepository dividaAtivaTermoConfissaoRepository;
        private readonly IDividaAtivaTermoConfissaoService service;
        private readonly ISolicitarAssinaturaDividaAtivaTermoConfissaoService solicitarAssinaturaTermoConfissaoService;
        private readonly ICancelarDividaAtivaTermoConfissaoService cancelarTermoConfissaoService;
        private readonly IAtualizarSituacaoTermoConfissaoDividaAtivaService atualizarSituacaoTermoConfissaoDividaAtivaService;
        private readonly IRescindirDividaAtivaTermoConfissaoService rescindirDividaAtivaTermoConfissaoService;
        private readonly IGerar2ViaBoletoDividaAtivaTermoConfissaoService gerar2ViaBoletoDividaAtivoTermoService;
        private readonly IGerarBoletoDividaAtivaTermoConfissaoService gerarBoletoService;
        private readonly IDividaAtivaTermoConfissaoRepository repository;
        private string UrlRelatorio => "DividaAtiva/TermoConfissao/TermoConfissao";
        private string UrlRelatorioRecuperacaoCredito => "DividaAtiva/TermoConfissao/TermoConfissaoRC";

        public DividaAtivaTermoConfissaoApplication(IDividaAtivaRepository dividaAtivaRepository, IDividaAtivaTermoConfissaoService service,
            ISolicitarAssinaturaDividaAtivaTermoConfissaoService solicitarAssinaturaTermoConfissaoService, ICancelarDividaAtivaTermoConfissaoService cancelarTermoConfissaoService,
            IAtualizarSituacaoTermoConfissaoDividaAtivaService atualizarSituacaoTermoConfissaoDividaAtivaService, IRescindirDividaAtivaTermoConfissaoService rescindirDividaAtivaTermoConfissaoService,
            IGerar2ViaBoletoDividaAtivaTermoConfissaoService gerar2ViaBoletoDividaAtivoTermoService, IDividaAtivaTermoConfissaoRepository dividaAtivaTermoConfissaoRepository, IGerarBoletoDividaAtivaTermoConfissaoService gerarBoletoService, IDividaAtivaTermoConfissaoRepository repository)
        {
            this.dividaAtivaRepository = dividaAtivaRepository;
            this.service = service;
            this.solicitarAssinaturaTermoConfissaoService = solicitarAssinaturaTermoConfissaoService;
            this.cancelarTermoConfissaoService = cancelarTermoConfissaoService;
            this.atualizarSituacaoTermoConfissaoDividaAtivaService = atualizarSituacaoTermoConfissaoDividaAtivaService;
            this.rescindirDividaAtivaTermoConfissaoService = rescindirDividaAtivaTermoConfissaoService;
            this.gerar2ViaBoletoDividaAtivoTermoService = gerar2ViaBoletoDividaAtivoTermoService;
            this.dividaAtivaTermoConfissaoRepository = dividaAtivaTermoConfissaoRepository;
            this.gerarBoletoService = gerarBoletoService;
            this.repository = repository;
        }

        public VisualizarDividaAtivaTermoConfissaoViewModel ObterParaVisualizar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.ObterParaVisualizar(dividaAtivaTermoConfissaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDividaAtivaTermoConfissaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaTermoConfissaoNovoViewModel CalcularParcelamentoConfissaoDivida(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado)
        {
            DividaAtivaTermoConfissaoNovoViewModel viewModel;
            Entidade = service.CalcularParcelamentoConfissaoDivida(dividasIDs, quantidadeDeParcelas, dataVencimentoPrimeiraParcela, usuarioLogado);

            if (Entidade.EhValido)
                viewModel = Mapper.Map<DividaAtivaTermoConfissaoNovoViewModel>(Entidade);
            else
            {
                viewModel = new DividaAtivaTermoConfissaoNovoViewModel();
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
                viewModel.EhValido = false;
            }

            return viewModel;
        }

        public DividaAtivaTermoConfissaoNovoViewModel CalcularParcelamentoConfissaoDividaRecuperacaoCredito(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado)
        {
            DividaAtivaTermoConfissaoNovoViewModel viewModel;
            Entidade = service.CalcularParcelamentoConfissaoDividaRecuperacaoCredito(dividasIDs, quantidadeDeParcelas,dataVencimentoPrimeiraParcela, usuarioLogado);

            if (Entidade.EhValido)
                viewModel = Mapper.Map<DividaAtivaTermoConfissaoNovoViewModel>(Entidade);
            else
            {
                viewModel = new DividaAtivaTermoConfissaoNovoViewModel();
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
                viewModel.EhValido = false;
            }

            return viewModel;
        }

        public DividaAtivaTermoConfissaoNovoViewModel ObterResumoValorRecuperacaoCredito(List<int> dividasIDs, UsuarioLogado usuarioLogado)
        {
            DividaAtivaTermoConfissaoNovoViewModel viewModel = new DividaAtivaTermoConfissaoNovoViewModel
            {
                ResumoValorresRecuperacaoDeCredito =
                    service.ObterResumoValorRecuperacaoCredito(dividasIDs, usuarioLogado)
            };
            return viewModel;
        }

        public int ObterQuantidadeMaximaDeParcelas(List<int> dividasIDs)
        {
            return service.ObterQuantidadeMaximaDeParcelas(dividasIDs);
        }

        public SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel ObterParaSolicitarAssinatura(int dividaAtivaTermoConfissaoID)
        {
            Entidade = solicitarAssinaturaTermoConfissaoService.ObterParaSolicitarAssinatura(dividaAtivaTermoConfissaoID);
            var viewModel = Mapper.Map<SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel InformarAssinadores(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = solicitarAssinaturaTermoConfissaoService.InformarAssinadores(Mapper.Map<SolicitarAssinaturaDividaAtivaTermoConfissaoPoco>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel AnexarTermo(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = solicitarAssinaturaTermoConfissaoService.AnexarTermo(Mapper.Map<SolicitarAssinaturaDividaAtivaTermoConfissaoPoco>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorio(int dividaAtivaTermoConfissaoID)
        {
            Entidade = repository.ObterPorID(dividaAtivaTermoConfissaoID);

            var relatorio = new EmissorDeRelatorio { Arquivo = Entidade?.CalendarioID == null ? UrlRelatorio : UrlRelatorioRecuperacaoCredito };
            relatorio.AdicionarParametro("DividaAtivaTermoConfissaoID", dividaAtivaTermoConfissaoID.ToString());
            return relatorio;
        }

        public void Cancelar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = cancelarTermoConfissaoService.Cancelar(dividaAtivaTermoConfissaoID, usuarioLogado);
        }

        public List<ProcessoAdmDocumento> ObterProcessoAdmDocumentoDosTermosAguardandoAssinatura()
        {
            return dividaAtivaTermoConfissaoRepository.ObterTermosAguardandoAssinatura().Select(t => t.DocumentoTermoConfissao).ToList();
        }

        public void AtualizarSituacao(Action<DividaAtivaTermoConfissao, int, int> atualizacao, Action<string> fimAtualizacao, List<KeyValuePair<int, byte[]>> relatorios, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            atualizarSituacaoTermoConfissaoDividaAtivaService.AtualizarSituacao(atualizacao, fimAtualizacao, relatorios, nomeDoBancoArquivoAtivo, usuarioLogado);
        }

        public void Rescindir(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = rescindirDividaAtivaTermoConfissaoService.Rescindir(dividaAtivaTermoConfissaoID, usuarioLogado);
        }

        public VisualizarDividaAtivaTermoConfissaoViewModel GerarBoleto(int id, int parcela, UsuarioLogado usuarioLogado)
        {
            Entidade = gerarBoletoService.Gerar(id, parcela, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDividaAtivaTermoConfissaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public VisualizarDividaAtivaTermoConfissaoViewModel GerarBoletoIndependenteDaParcelaAnterior(int id, int parcela, UsuarioLogado usuarioLogado)
        {
            Entidade = gerarBoletoService.GerarIndependenteDaParcelaAnterior(id, parcela, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDividaAtivaTermoConfissaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public Gerar2ViaBoletoTermoConfissaoViewModel Gerar2ViaBoleto(Gerar2ViaBoletoTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = gerar2ViaBoletoDividaAtivoTermoService.Gerar(viewModel.DividaAtivaTermoConfissaoID, viewModel.Numero, viewModel.DataVencimento ?? DateTime.MinValue, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public GerarBoletoUnificadoTermoConfissaoViewModel ObterParaGerarBoletoUnificado(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = service.ObterParaVisualizar(id, usuarioLogado);
            var viewModel = Mapper.Map<GerarBoletoUnificadoTermoConfissaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;            
            return viewModel;
        }

        public GerarBoletoUnificadoTermoConfissaoViewModel GerarBoletoUnificado(GerarBoletoUnificadoTermoConfissaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = gerar2ViaBoletoDividaAtivoTermoService.GerarUnificado(viewModel.DividaAtivaTermoConfissaoID, viewModel.Parcela, viewModel.DataVencimento ?? DateTime.MinValue, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }
    }
}