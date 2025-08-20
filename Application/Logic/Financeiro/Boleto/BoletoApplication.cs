namespace Application.Logic.Financeiro.Boleto
{
    using Architecture;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Financeiro.Boleto;
    using ViewModel.Financeiro.ContaBancaria;

    public partial class BoletoApplication : BaseApplication<Boleto>, IBoletoApplication
    {
        private readonly IBoletoService _service;
        private readonly IBoletoRepository _repository;
        private readonly IBaixarBoletoPorRetornoBancarioService _baixarBoletoPorRetornoBancarioService;

        public string UrlRelatorioBoletosBaixados => "Financeiro/Boleto/BoletosQuitadosPorTipoCriterio";
        private string UrlRelatorioRetornoPorNossoNumero => "Financeiro/Boleto/BoletosComMovimentosDeArquivoRetornoPorNossoNumero";
        private string UrlRelatorioRetornoPorPeriodo => "Financeiro/Boleto/BoletosComMovimentosDeArquivoRetornoPorPeriodo";
        public string UrlRelatorioReciboBoletoQuite => "Financeiro/Boleto/ReciboBoletoQuite";

        public BoletoApplication(IBoletoService service, IBoletoRepository repository, IBaixarBoletoPorRetornoBancarioService baixarBoletoPorRetornoBancarioService)
        {
            _service = service;
            _repository = repository;
            _baixarBoletoPorRetornoBancarioService = baixarBoletoPorRetornoBancarioService;
        }

        public int? ObterBoletoIDPorNossoNumero(string nossoNumero)
        {
            return _repository.ObterPorNossoNumero(nossoNumero)?.BoletoID;
        }

        public VisualizarBoletoViewModel ObterPorNossoNumero(string nossoNumero)
        {
            return Mapper.Map<VisualizarBoletoViewModel>(_repository.ObterPorNossoNumero(nossoNumero));
        }

        public EmissorDeRelatorio EmitirRelatorioBoletosBaixados(ConsultaBoletoBaixadoViewModel consultaBoletoBaixado)
        {
            var relatorio = new EmissorDeRelatorio { Formato = consultaBoletoBaixado.FormatoImpressao ?? EFormatoImpressao.PDF, Arquivo = UrlRelatorioBoletosBaixados };

            if (consultaBoletoBaixado.TiposDeCriterioCobranca.Any()) consultaBoletoBaixado.TiposDeCriterioCobranca.ForEach(x => { relatorio.AdicionarParametro("TiposCriterios", x.ToString()); });

            if (consultaBoletoBaixado.PeriodoBaixaInicial.HasValue)
                relatorio.AdicionarParametro("DataInicio", consultaBoletoBaixado.PeriodoBaixaInicial.Value.ToString("yyyy-MM-dd"));

            if (consultaBoletoBaixado.PeriodoBaixaFinal.HasValue)
                relatorio.AdicionarParametro("DataFim", consultaBoletoBaixado.PeriodoBaixaFinal.Value.ToString("yyyy-MM-dd"));

            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioReciboBoletoQuite(string nossoNumero)
        {
            var relatorio = new EmissorDeRelatorio { Formato = EFormatoImpressao.PDF, Arquivo = UrlRelatorioReciboBoletoQuite };
            relatorio.AdicionarParametro("nossoNumero", nossoNumero);

            return relatorio;
        }

        public ConsultaBoletoBaixadoPoco PodeEmitirRelatorioBoletosBaixados(ConsultaBoletoBaixadoViewModel consultaBoletoBaixado)
        {
            return _service.PodeEmitirRelatorioBoletosBaixados(Mapper.Map<ConsultaBoletoBaixadoPoco>(consultaBoletoBaixado));
        }

        public BoletoViewModel ObterOuGerarBoletoParaImpressao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var boleto = _service.ObterOuGerarBoletoParaImpressao(tituloID, numeroParcela, usuarioLogado);

            var viewModel = Mapper.Map<BoletoViewModel>(boleto);
            viewModel.AdicionarMensagens(boleto.ObterMensagens());
            return viewModel;
        }

        public BoletoViewModel ObterOuGerarBoletoParaImpressaoBloqueandoSegundaViaManutencao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var boleto = _service.ObterOuGerarBoletoParaImpressaoBloqueandoSegundaViaManutencao(tituloID, numeroParcela, usuarioLogado);

            var viewModel = Mapper.Map<BoletoViewModel>(boleto);
            viewModel.AdicionarMensagens(boleto.ObterMensagens());
            return viewModel;
        }

        public void GerarSegundaVia(int boletoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarSegundaVia(boletoID, usuarioLogado);
        }

        public List<ResultadoConsultaBoletoViewModel> ObterParcelasPorNossoNumero(string nossoNumero)
        {
            Entidade = _repository.ObterPorNossoNumero(nossoNumero);

            return Entidade == null ? new List<ResultadoConsultaBoletoViewModel>() : Mapper.Map<List<ResultadoConsultaBoletoViewModel>>(Entidade.ObterBoletosParcela());
        }

        public GerarRelatorioRetornoBoletoViewModel GerarRelatorioRetornoPorPeriodo(GerarRelatorioRetornoBoletoViewModel viewModel)
        {
            viewModel.EstadoValido();
            if (!viewModel.EhValido) return viewModel;

            viewModel.EmissorDeRelatorio = new EmissorDeRelatorio
            {
                Formato = (EFormatoImpressao?)viewModel.FormatoImpressao ?? EFormatoImpressao.PDF,
                Arquivo = UrlRelatorioRetornoPorPeriodo
            };

            viewModel.EmissorDeRelatorio.AdicionarParametro("SituacaoValorID", viewModel.SituacaoValorID.HasValue ? ((int)viewModel.SituacaoValorID).ToString() : null);
            viewModel.EmissorDeRelatorio.AdicionarParametro("PeriodoCadastroArquivoInicial", viewModel.PeriodoCadastroArquivoInicial.HasValue ? viewModel.PeriodoCadastroArquivoInicial.DateToStr() : null);
            viewModel.EmissorDeRelatorio.AdicionarParametro("PeriodoCadastroArquivoFinal", viewModel.PeriodoCadastroArquivoFinal.HasValue ? viewModel.PeriodoCadastroArquivoFinal.DateToStr() : null);
            return viewModel;
        }

        public GerarRelatorioRetornoBoletoViewModel GerarRelatorioRetornoPorNossoNumero(GerarRelatorioRetornoBoletoViewModel viewModel)
        {
            viewModel.EstadoValido();
            if (!viewModel.EhValido) return viewModel;

            viewModel.EmissorDeRelatorio = new EmissorDeRelatorio
            {
                Formato = (EFormatoImpressao?)viewModel.FormatoImpressao ?? EFormatoImpressao.PDF,
                Arquivo = UrlRelatorioRetornoPorNossoNumero
            };

            viewModel.EmissorDeRelatorio.AdicionarParametro("SituacaoValorID", viewModel.SituacaoValorID.HasValue ? ((int)viewModel.SituacaoValorID).ToString() : null);
            viewModel.EmissorDeRelatorio.AdicionarParametro("NossoNumero", viewModel.NossoNumero);
            return viewModel;
        }

        public List<SelectListItem> ObterManuaisPorTipoCriterioPagadorPessoaID(ETipoCriterioCobranca[] tiposCriterioCobranca, int pessoaID)
        {
            return _repository.ObterManuaisPorTipoCriterioPagadorPessoaID(tiposCriterioCobranca, pessoaID).ToList().Select(b => new SelectListItem { Text = b.NossoNumero + " - " + (b.Mensagem.RemoveTagHtml() ?? b.MensagemCriteriosCobranca), Value = b.BoletoID.ToString() }).ToList();
        }

        public VisualizarBoletoViewModel ObterPorID(int boletoID)
        {
            return Mapper.Map<VisualizarBoletoViewModel>(_repository.ObterPorID(boletoID));
        }

        public List<ResultadoConsultaContaBancariaViewModel> ObterContasBancariasDeBoletosPendentesNaoVencidosDoBancoDoBrasil()
        {
            return Mapper.Map<List<ResultadoConsultaContaBancariaViewModel>>(_repository.ObterContasBancariasDeBoletosPendentesNaoVencidosDoBancoDoBrasil());
        }

        public int? ObterCodigoConvenioPorNossoNumero(string nossoNumero)
        {
            return _repository.ObterPorNossoNumero(nossoNumero)?.Convenio?.Codigo;
        }

        public BoletoViewModel CancelarBaixaPorRetornoOnLine(int boletoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarBaixaPorRetornoOnLine(boletoID, usuarioLogado);

            var viewModel = Mapper.Map<BoletoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public IList<ResultadoBoletoEmAbertoViewModel> ObterBoletosEmAberto(int? pagadorPessoaID, UsuarioLogado usuarioLogado)
        {
            var pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : pagadorPessoaID ?? usuarioLogado.PessoaID;
            return Mapper.Map<List<ResultadoBoletoEmAbertoViewModel>>(_repository.ObterBoletoEmAberto(pessoaID));
        }
    }
}