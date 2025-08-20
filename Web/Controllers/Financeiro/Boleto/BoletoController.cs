namespace MVC.Controllers.Financeiro.Boleto
{
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.ViewModel.Financeiro.Boleto;
    using Application.ViewModel.Financeiro.BoletoManual;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Business.Logic.Financeiro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class BoletoController : BaseController
    {
        private const string controller = "Boleto";
        private readonly IBoletoApplication _boletoApp;
        private readonly ITipoCriterioCobrancaApplication _tipoCriterioCobrancaApp;
        private readonly IParcelarAnuidadeApplication _parcelarAnuidadeApp;
        private readonly IProcessamentoAposRecebimentoDeRetornoBancarioApplication _processamentoAposRecebimentoDeRetornoBancarioApp;
        private readonly IConsultaBoletoApplication _consultaBoletoApp;
        private readonly IConsultaBoletoInteressadoApplication _consultaBoletoInteressadoApp;
        private readonly IServicoApplication _servicoApp;
        private readonly ITituloFinanceiroArtApplication _tituloFinanceiroArtApp;
        private readonly IBoletoNetApplication _boletoNetApp;

        public BoletoController(IBoletoApplication boletoApp, ITipoCriterioCobrancaApplication tipoCriterioCobrancaApp, ITransmitirBoletoApplication transmitirBoletoApp,
            IParcelarAnuidadeApplication parcelarAnuidadeApp, IProcessamentoAposRecebimentoDeRetornoBancarioApplication processamentoAposRecebimentoDeRetornoBancarioApp, IConsultaBoletoApplication consultaBoletoApp,
            IConsultaBoletoInteressadoApplication consultaBoletoInteressadoApp, IServicoApplication servicoApp, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IBoletoNetApplication boletoNetApp)
        {
            _boletoApp = boletoApp;
            _tipoCriterioCobrancaApp = tipoCriterioCobrancaApp;
            _parcelarAnuidadeApp = parcelarAnuidadeApp;
            _processamentoAposRecebimentoDeRetornoBancarioApp = processamentoAposRecebimentoDeRetornoBancarioApp;
            _transmitirBoletoApp = transmitirBoletoApp;
            _consultaBoletoApp = consultaBoletoApp;
            _consultaBoletoInteressadoApp = consultaBoletoInteressadoApp;
            _servicoApp = servicoApp;
            _tituloFinanceiroArtApp = tituloFinanceiroArtApp;
            _boletoNetApp = boletoNetApp;
        }

        private BoletoBusiness _business;
        protected BoletoBusiness business => _business ?? (_business = new BoletoBusiness());

        private BoletoManualBusiness _boletoManualBusiness;
        protected BoletoManualBusiness boletoManualBusiness => _boletoManualBusiness ?? (_boletoManualBusiness = new BoletoManualBusiness());

        private PessoaBusiness _pessoaBusiness;
        protected PessoaBusiness pessoaBusiness => _pessoaBusiness ?? (_pessoaBusiness = new PessoaBusiness());

        private FeriadoBusiness _feriadoBusiness;
        protected FeriadoBusiness feriadoBusiness => _feriadoBusiness ?? (_feriadoBusiness = new FeriadoBusiness());

        private CriterioCobrancaBusiness _criterioCobrancaBusiness;
        protected CriterioCobrancaBusiness criterioCobrancaBusiness => _criterioCobrancaBusiness ?? (_criterioCobrancaBusiness = new CriterioCobrancaBusiness());

        [PermissaoAcesso("Index", controller)]
        public ActionResult ImprimirBoleto(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();
            LimparPDFDaSessao();

            var boletoViewModel = _boletoApp.ObterPorID(id);
            ViewBag.LinkID = id;

            if (boletoViewModel != null)
            {
                ViewBag.BoletoFoiTransmitido = boletoViewModel.DataTransmissaoCaixa.HasValue;
                ViewBag.LinhaDigitavel = _boletoNetApp.GerarBoletoBancario(boletoViewModel.BoletoID, UsuarioLogado)?.Boleto?.CodigoBarra?.LinhaDigitavel;
            }

            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("ImprimirBoletoPorParcela", controller)]
        public ActionResult ImprimirBoletoPorParcela(int tituloID, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();
            LimparPDFDaSessao();

            var boletoViewModel = _boletoApp.ObterOuGerarBoletoParaImpressao(tituloID, numeroParcela, UsuarioLogado);
            if (!boletoViewModel.EhValido) return AlertErro(boletoViewModel.ObterMensagens());

            ViewBag.LinkID = boletoViewModel.BoletoID;
            ViewBag.BoletoFoiTransmitido = boletoViewModel.DataTransmissaoCaixa.HasValue;
            ViewBag.LinhaDigitavel = _boletoNetApp.GerarBoletoBancario(boletoViewModel.BoletoID, UsuarioLogado)?.Boleto?.CodigoBarra?.LinhaDigitavel;
            return PartialView("_ImprimirRelatorio");
        }


        [PermissaoAcesso("ImprimirBoletoPorParcela", controller)]
        public ActionResult ImprimirBoletoPorParcelaBloqueandoSegundaViaManutencao(int tituloID, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();
            LimparPDFDaSessao();

            var boletoViewModel = _boletoApp.ObterOuGerarBoletoParaImpressaoBloqueandoSegundaViaManutencao(tituloID, numeroParcela, UsuarioLogado);
            if (!boletoViewModel.EhValido) return AlertErro(boletoViewModel.ObterMensagens());

            ViewBag.LinkID = boletoViewModel.BoletoID;
            ViewBag.BoletoFoiTransmitido = boletoViewModel.DataTransmissaoCaixa.HasValue;
            ViewBag.LinhaDigitavel = _boletoNetApp.GerarBoletoBancario(boletoViewModel.BoletoID, UsuarioLogado)?.Boleto?.CodigoBarra?.LinhaDigitavel;
            return PartialView("_ImprimirRelatorio");
        }


        [PermissaoAcesso("Index", controller)]
        public ActionResult Imprimir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var output = new MemoryStream();
            var bb = _boletoNetApp.GerarBoletoBancario(id, UsuarioLogado);

            if (bb == null) return RedirectToAction("AcessoNegado", "Autenticacao");

            var file = bb.MontaBytesPDF();
            if (file != null)
            {
                output.Write(file, 0, file.Length);
                output.Position = 0;
            }

            HttpContext.Response.AddHeader("content-disposition", "inline; filename=Boleto" + bb.Boleto.NossoNumero + ".pdf");
            return new FileStreamResult(output, "application/pdf");
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ImprimirPorRemessa(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var boletos = business.ObterBoletosPorRemessa(id);
            var bbs = _boletoNetApp.ObterBoletosImpressao(boletos.Select(boleto => boleto.BoletoID).ToList());

            if (bbs == null) return RedirectToAction("AcessoNegado", "Autenticacao");

            return View("~/Views/Financeiro/Boleto/Imprimir.cshtml", bbs.Select(x => x.MontaHtmlEmbedded()).ToList());
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult EmitirSegundaViaBoleto(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var boletoViewModel = _boletoApp.ObterPorID(id);
            if (boletoViewModel == null || boletoViewModel.BloqueiaSegundaViaManutencao)
            {
                AdicionarMensagem($"Não é permitido emitir 2ª via do boleto {boletoViewModel?.NossoNumero}!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            var tituloBusiness = new TituloBusiness { UsuarioLogado = UsuarioLogado };
            tituloBusiness.EmitirSegundaViaBoleto(id, _boletoApp, _tituloFinanceiroArtApp, _parcelarAnuidadeApp);

            var viewModel = new BoletoViewModel();
            if (tituloBusiness.EhValido) viewModel.BoletoID = tituloBusiness.BoletoSegundaVia.BoletoID;

            EmiteMensagem(tituloBusiness.ObterMensagens());
            viewModel.UsuarioLogado = UsuarioLogado;
            return View("~/Views/Financeiro/Boleto/VisualizarSegundaVia.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult EmitirSegundaViaParcelaBoletoAnuidade(int tituloID, int numeroParcela)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _parcelarAnuidadeApp.Gerar2ViaPorParcela(tituloID, numeroParcela, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            return View("~/Views/Financeiro/Boleto/VisualizarSegundaVia.cshtml", new BoletoViewModel { BoletoID = viewModel.BoletoImpressaoID, UsuarioLogado = UsuarioLogado });
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult EmitirBoletoResidual(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var tituloBusiness = new TituloBusiness { UsuarioLogado = UsuarioLogado };
            tituloBusiness.GeraBoletoResidual(id);

            var viewModel = new BoletoViewModel();
            if (tituloBusiness.EhValido) viewModel.BoletoID = tituloBusiness.BoletoSegundaVia.BoletoID;

            EmiteMensagem(tituloBusiness.ObterMensagens());
            viewModel.UsuarioLogado = UsuarioLogado;
            return View("~/Views/Financeiro/Boleto/VisualizarSegundaVia.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult EmitirSegundaViaBoletoResidual(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var tituloBusiness = new TituloBusiness { UsuarioLogado = UsuarioLogado };
            tituloBusiness.CancelaEGeraSegundaViaBoletoResidual(id);
            EmiteMensagem(tituloBusiness.ObterMensagens());

            var viewModel = new BoletoViewModel();
            if (tituloBusiness.EhValido) viewModel.BoletoID = tituloBusiness.BoletoSegundaVia.BoletoID;

            viewModel.UsuarioLogado = UsuarioLogado;
            return View("~/Views/Financeiro/Boleto/VisualizarSegundaVia.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ObterTiposCriterios(int pessoaID)
        {
            if (HttpContext.Request.IsAjaxRequest())
            {
                var p = pessoaBusiness.Obter(pessoaID);
                var tipos = criterioCobrancaBusiness.ObterTiposCriteriosQuePodemGerarBoletoManual(p is PessoaFisica ? ETipoPessoa.FÍSICA : ETipoPessoa.JURÍDICA).ToList();
                return Json(new SelectList(tipos, "TipoCriterioCobrancaID", "Descricao"), JsonRequestBehavior.AllowGet);
            }

            return Json(new SelectList(new List<TipoCriterioCobranca>(), "TipoCriterioCobrancaID", "Descricao"), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarPreVisualizacao(BoletoManualViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            boletoManualBusiness.UsuarioLogado = UsuarioLogado;
            boletoManualBusiness.Entidade = Mapper.Map<BoletoManual>(viewModel);
            boletoManualBusiness.PreVisualizarBoletoManual();
            EmiteMensagem(boletoManualBusiness.ObterMensagens());

            if (boletoManualBusiness.EhValido)
                viewModel.TituloPreVisualizacao = boletoManualBusiness.TituloGerado;

            return PartialView("~/Views/Financeiro/Boleto/Inserir/_PreVisualizacao.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarValorEInformacoes(int tipoCriterioCobrancaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new BoletoManualViewModel();
            var c = criterioCobrancaBusiness.ObterCriterioAtual((ETipoCriterioCobranca)tipoCriterioCobrancaID);
            viewModel.ValorMutavel = c.ValorMutavel;
            viewModel.Valor = c.Valor ?? 0;
            viewModel.QuantidadeMaximaParcelasDoCriterio = c.QuantidadeMaximaParcelamento;
            viewModel.DataVencimentoSugestao = feriadoBusiness.ObterDiaUtilMaisProximo(DateTime.Now.Date.AddDays(c.QuantidadeDiasAVencer));
            return PartialView("~/Views/Financeiro/Boleto/Inserir/_InserirValorEInformacoes.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult Select2QueryPagador(Select2Query query)
        {
            var pessoas = pessoaBusiness.ObterPessoasComEnderecoCorrespondencia(query.q).ToList();
            var pagadores = pessoas.Select(p => new Select2
            {
                id = p.PessoaID,
                text = $"{p.CpfCnpj.FormatarIeCpfCnpj()} - {p.Nome}"
            });

            return Json(pagadores, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            var viewModel = new BoletoManualViewModel { QuantidadeParcelas = 1 };
            return View("~/Views/Financeiro/Boleto/Inserir/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(BoletoManualViewModel viewModel)
        {
            boletoManualBusiness.UsuarioLogado = UsuarioLogado;
            boletoManualBusiness.Entidade = Mapper.Map<BoletoManual>(viewModel);
            boletoManualBusiness.Inserir();
            EmiteMensagem(boletoManualBusiness.ObterMensagens());

            if (boletoManualBusiness.EhValido) return RedirectToAction("Index");

            if (viewModel.PagadorPessoaID == 0) return View("~/Views/Financeiro/Boleto/Inserir/Inserir.cshtml", viewModel);

            var p = pessoaBusiness.Obter(viewModel.PagadorPessoaID);
            viewModel.Pagadores = new List<SelectListItem>() { new SelectListItem { Text = $"{p.CpfCnpj.FormatarIeCpfCnpj()} - {p.Nome}", Value = p.PessoaID.ToString() } };
            var tipos = criterioCobrancaBusiness.ObterTiposCriteriosQuePodemGerarBoletoManual(p is PessoaFisica ? ETipoPessoa.FÍSICA : ETipoPessoa.JURÍDICA).ToList();
            viewModel.TiposCriterioCobranca = tipos.Select(x => new SelectListItem { Text = x.Descricao, Value = x.TipoCriterioCobrancaID.ToString() }).ToList();

            if (viewModel.TipoCriterioCobrancaID == 0) return View("~/Views/Financeiro/Boleto/Inserir/Inserir.cshtml", viewModel);

            var c = criterioCobrancaBusiness.ObterCriterioAtual((ETipoCriterioCobranca)viewModel.TipoCriterioCobrancaID);
            viewModel.ValorMutavel = c.ValorMutavel;

            if (!c.ValorMutavel) viewModel.Valor = c.Valor ?? 0;

            viewModel.QuantidadeMaximaParcelasDoCriterio = c.QuantidadeMaximaParcelamento;
            viewModel.DataVencimentoSugestao = feriadoBusiness.ObterDiaUtilMaisProximo(DateTime.Now.Date.AddDays(c.QuantidadeDiasAVencer));
            return View("~/Views/Financeiro/Boleto/Inserir/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaBoletoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            boletoManualBusiness.UsuarioLogado = UsuarioLogado;
            boletoManualBusiness.CancelarBoletoManual(id);
            EmiteMensagem(boletoManualBusiness.ObterMensagens());

            return PartialView("~/Views/Financeiro/Boleto/Manutencao/_ResultadoPesquisa.cshtml", Consulta(viewModel));
        }


        [PermissaoAcesso("CancelarBaixaPorRetornoOnLine", controller)]
        public ActionResult CancelarBaixaPorRetornoOnLine(int id, ConsultaBoletoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelBaixa = _boletoApp.CancelarBaixaPorRetornoOnLine(id, UsuarioLogado);
            EmiteMensagem(viewModelBaixa.ObterMensagens(),true);

            return PartialView("~/Views/Financeiro/Boleto/Manutencao/_ResultadoPesquisa.cshtml", Consulta(viewModel));
        }


        [PermissaoAcesso("RelatorioBoletosBaixados", controller)]
        public ActionResult RelatorioBoletosBaixados()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Financeiro/Boleto/RelatorioBoletosBaixados/RelatorioBoletosBaixados.cshtml", new ConsultaBoletoBaixadoViewModel { TiposCriterioCobranca = _tipoCriterioCobrancaApp.ObterTiposCriterioCobrancaQuerPermitemGeracaoDeBoletoManual(true).ToList() });
        }

        [HttpPost, PermissaoAcesso("RelatorioBoletosBaixados", controller)]
        public ActionResult RelatorioBoletosBaixados(ConsultaBoletoBaixadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            LimparRelatorioDaSessao();

            var retorno = _boletoApp.PodeEmitirRelatorioBoletosBaixados(viewModel);
            if (!retorno.EhValido) return AlertErro(retorno.ObterMensagens());

            AdicionarRelatorioNaSessao(_boletoApp.EmitirRelatorioBoletosBaixados(viewModel));
            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("RelatorioBoletosBaixados", controller)]
        public ActionResult ObterCriteriosParaConsultaDeBoletosBaixados(bool exibirTodos)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Financeiro/Boleto/RelatorioBoletosBaixados/_Criterios.cshtml", _tipoCriterioCobrancaApp.ObterTiposCriterioCobrancaQuerPermitemGeracaoDeBoletoManual(exibirTodos ? (bool?)null : true).ToList());
        }
    }
}