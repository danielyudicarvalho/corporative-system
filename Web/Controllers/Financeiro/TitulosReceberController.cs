namespace MVC.Controllers.Financeiro
{
    using Application.ViewModel.Financeiro.TitulosReceber.Visualizar;
    using Application.Interfaces.Modules.Financeiro.TituloFinanceiro;
    using Application.ViewModel.Financeiro.TitulosReceber;
    using Architecture;
    using AutoMapper;
    using BoletoNet;
    using Business.Logic.Financeiro;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Poco;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.Cadastro.Pessoa.Simplificada;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Feriado;

    public partial class TitulosReceberController : BaseController
    {
        private const string controller = "TitulosReceber";
        private readonly IConsultaTituloFinanceiroApplication _consultaTituloFinanceiroApp;
        private readonly ITituloFinanceiroApplication _tituloFinanceiroApp;
        private readonly ITipoCriterioCobrancaApplication tipoCriterioCobrancaApp;
        private readonly IPessoaSimplificadaApplication pessoaSimplificadaApp;
        private readonly ICriterioCobrancaApplication criterioCobrancaApp;
        private readonly IPessoaApplication pessoaApplication;
        private readonly IFeriadoApplication feriadoApplication;

        private TituloBusiness _business;
        private TituloBusiness business => _business ?? (_business = new TituloBusiness());

        private TituloMovimentoBusiness _tituloMovimentoBusiness;
        private TituloMovimentoBusiness tituloMovimentoBusiness => _tituloMovimentoBusiness ?? (_tituloMovimentoBusiness = new TituloMovimentoBusiness());       

        private NaturezaFinanceiraBusiness _naturezaFinanceiraBusiness;
        private NaturezaFinanceiraBusiness naturezaFinanceiraBusiness => _naturezaFinanceiraBusiness ?? (_naturezaFinanceiraBusiness = new NaturezaFinanceiraBusiness());

        private TipoCriterioCobrancaBusiness _tipoCriterioCobrancaBusiness;
        private TipoCriterioCobrancaBusiness tipoCriterioCobrancaBusiness => _tipoCriterioCobrancaBusiness ?? (_tipoCriterioCobrancaBusiness = new TipoCriterioCobrancaBusiness());

        public TitulosReceberController(IConsultaTituloFinanceiroApplication consultaTituloFinanceiroApp, ITituloFinanceiroApplication tituloFinanceiroApp, ITipoCriterioCobrancaApplication tipoCriterioCobrancaApp, IPessoaSimplificadaApplication pessoaSimplificadaApp, ICriterioCobrancaApplication criterioCobrancaApp, IPessoaApplication pessoaApplication, IFeriadoApplication feriadoApplication)
        {
            _consultaTituloFinanceiroApp = consultaTituloFinanceiroApp;
            _tituloFinanceiroApp = tituloFinanceiroApp;
            this.tipoCriterioCobrancaApp = tipoCriterioCobrancaApp;
            this.pessoaSimplificadaApp = pessoaSimplificadaApp;
            this.criterioCobrancaApp = criterioCobrancaApp;
            this.pessoaApplication = pessoaApplication;
            this.feriadoApplication = feriadoApplication;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Financeiro/TitulosReceber/Manutencao/Index.cshtml", new ConsultaTituloAReceberViewModel { PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(ConsultaTituloAReceberViewModel viewModel)
        {
            return View("~/Views/Financeiro/TitulosReceber/Manutencao/_Filtrar.cshtml", Consulta(viewModel));
        }        

        [PermissaoAcesso("BaixaManual", controller)]
        public ActionResult BaixaManual(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Obter(id);
            business.ValidarBaixaManualTitulo();
            EmiteMensagem(business.ObterMensagens());
            if (!business.EhValido)
                return RedirectToAction("Index");

            var vm = Mapper.Map<BaixaManualViewModel>(business.Entidade);
            naturezaFinanceiraBusiness.Obter(vm.NaturezaFinanceiraID);
            vm.NaturezasFinanceiras = new List<NaturezaFinanceira> { naturezaFinanceiraBusiness.Entidade };

            return View("~/Views/Financeiro/TitulosReceber/BaixaManual.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("BaixaManual", controller)]
        public ActionResult BaixaManual(BaixaManualViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.BaixaManual = Mapper.Map<BaixaManualPoco>(vm);
            business.SalvarBaixaManual();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Index");

            var dataCredito = vm.DataCredito;
            var tipoBaixaValorID = vm.TipoBaixaValorID;
            var Justificativa = vm.Justificativa;
            var naturezaFinanceiraID = vm.NaturezaFinanceiraID;
            vm = Mapper.Map<BaixaManualViewModel>(business.Entidade);
            vm.DataCredito = dataCredito;
            vm.TipoBaixaValorID = tipoBaixaValorID;
            vm.Justificativa = Justificativa;
            vm.NaturezaFinanceiraID = naturezaFinanceiraID;
            naturezaFinanceiraBusiness.Obter(vm.NaturezaFinanceiraID);
            vm.NaturezasFinanceiras = new List<NaturezaFinanceira> { naturezaFinanceiraBusiness.Entidade };
            return View("~/Views/Financeiro/TitulosReceber/BaixaManual.cshtml", vm);
        }

        [PermissaoAcesso("BaixaComAqruivoRetorno", controller)]
        public ActionResult BaixaComAqruivoRetorno()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Financeiro/TitulosReceber/BaixaComArquivoRetorno.cshtml");
        }

        [HttpPost, PermissaoAcesso("BaixaComAqruivoRetorno", controller)]
        public ViewResult ResumoArquivoRetorno()
        {
            var resumo = new ResumoArquivoRetornoViewModel { Arquivos = ProcessarArquivoRetorno() };
            if (!resumo.Arquivos.Any()) resumo = null;

            return View("~/Views/Financeiro/TitulosReceber/_ResumoArquivoRetorno.cshtml", resumo);
        }

        [HttpPost, PermissaoAcesso("BaixaComAqruivoRetorno", controller)]
        public ActionResult BaixaComAqruivoRetorno(FormCollection form)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            //var usuario = UsuarioLogado;
            var resumo = new ResumoArquivoRetornoViewModel { Arquivos = ProcessarArquivoRetorno() };
            //if (!resumo.Arquivos.Any()) resumo = null;

            //var hub = new BaixaAutomaticaHub();

            //var task = Task.Factory.StartNew(() =>
            //{
            //    if (resumo != null)
            //    {
            //        var total = resumo.TotalDeTitulos;
            //        var qtdBaixada = 0;
            //        var qtdJaBaixada = 0;
            //        var qtdProcessados = 0;
            //        Thread.Sleep(5000);

            //        foreach (var arquivo in resumo.Arquivos)
            //        {
            //            foreach (var segmento in arquivo.Value.ListaDetalhes)
            //            {
            //                var arquivoRetorno = Mapper.Map<ArquivoRetornoCaixa>(segmento);
            //                arquivoRetorno.NomeArquivo = arquivo.Key;
            //                var tituloBusiness = new TituloBusiness { UsuarioLogado = usuario };
            //                var deveInserirArquivoDeRetorno = false;
            //                var considerarNaPorcentagem = segmento.SegmentoT != null;
            //                var erros = string.Empty;
            //                var baixou = false;

            //                if (arquivoRetorno.PodeSerBaixadao)
            //                {
            //                    tituloBusiness.BaixaComArquivoRetorno(arquivoRetorno, ref baixou);

            //                    if (tituloBusiness.EhValido && baixou) qtdBaixada++;
            //                    else
            //                    {
            //                        deveInserirArquivoDeRetorno = true;
            //                        var viewModel = new BaixaAutomaticaViewModel
            //                        {
            //                            NossoNumero = arquivoRetorno.SegmentoTNossoNumeroDigitoModulo11,
            //                            ValorPagoPeloSacado = arquivoRetorno.SegmentoUValorPagoPeloSacado,
            //                            Mensagem = tituloBusiness.ObterMensagens().Select(m => m.Texto).FirstOrDefault(),
            //                        };
            //                        viewModel.JaBaixado = !string.IsNullOrWhiteSpace(viewModel.Mensagem) && viewModel.Mensagem.Contains("Título já foi baixado");
            //                        erros = MontaMensagemErro(viewModel);
            //                        tituloBusiness.ObterMensagens().ForEach(m => arquivoRetorno.Mensagens.Add(new ArquivoRetornoCaixaMensagem(m.Texto, usuario.UsuarioID)));

            //                        if (viewModel.JaBaixado) qtdJaBaixada++;
            //                    }
            //                }
            //                else
            //                {
            //                    deveInserirArquivoDeRetorno = true;
            //                    arquivoRetorno.Mensagens.Add(new ArquivoRetornoCaixaMensagem("Nosso número está vazio", usuario.UsuarioID));
            //                    erros = MontaMensagemErro(new BaixaAutomaticaViewModel
            //                    {
            //                        NossoNumero = arquivoRetorno.SegmentoTNossoNumeroDigitoModulo11,
            //                        ValorPagoPeloSacado = arquivoRetorno.SegmentoUValorPagoPeloSacado,
            //                        Mensagem = "Não possui Nosso Número, Data de Pagamento ou Valor Pago!"
            //                    });
            //                }

            //                if (deveInserirArquivoDeRetorno)
            //                {
            //                    var arquivoRetornoBusiness = new ArquivoRetornoBusiness
            //                    {
            //                        UsuarioLogado = usuario,
            //                        Entidade = arquivoRetorno
            //                    };
            //                    arquivoRetornoBusiness.Inserir();

            //                    if (!arquivoRetornoBusiness.EhValido)
            //                        erros += MontaMensagemErro(new BaixaAutomaticaViewModel { Mensagem = "Erro ao inserir o arquivo de retorno!" });
            //                }

            //                if (considerarNaPorcentagem) qtdProcessados++;

            //                hub.SendTituloProcessado(total, qtdProcessados, qtdBaixada, qtdJaBaixada, erros);
            //            }
            //        }
            //    }
            //});

            return View("~/Views/Financeiro/TitulosReceber/BaixaComArquivoRetorno.cshtml", resumo);
        }

        [HttpPost, PermissaoAcesso("CancelarBaixaTitulo", controller)]
        public ActionResult CancelarBaixaTitulo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            tituloMovimentoBusiness.UsuarioLogado = UsuarioLogado;
            tituloMovimentoBusiness.Cancelar(id);
            EmiteMensagem(tituloMovimentoBusiness.ObterMensagens());

            var viewModel = _tituloFinanceiroApp.ObterParaVisualizar(tituloMovimentoBusiness?.Entidade?.TituloID ?? 0);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return View("~/Views/Financeiro/TitulosReceber/_Movimentos.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaTituloAReceberViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens());

            return View("~/Views/Financeiro/TitulosReceber/Manutencao/_Filtrar.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Ativar", controller)]
        public ActionResult Ativar(int id, ConsultaTituloAReceberViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Ativar(id);
            EmiteMensagem(business.ObterMensagens());

            return View("~/Views/Financeiro/TitulosReceber/Manutencao/_Filtrar.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryTaxas(Select2Query query)
        {
            return Json(tipoCriterioCobrancaBusiness.Select2QueryTaxas(query), JsonRequestBehavior.AllowGet);
        }
        

        [AllowAnonymous]
        public JsonResult Select2QueryNaturezaFinanceira(Select2Query query)
        {
            return Json(naturezaFinanceiraBusiness.Select2QueryNaturezaFinanceira(query), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _tituloFinanceiroApp.ObterParaVisualizar(id);
            if (viewModel.EhValido) return View("~/Views/Financeiro/TitulosReceber/Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Index");
        }

        private ConsultaTituloAReceberViewModel Consulta(ConsultaTituloAReceberViewModel viewModel)
        {
            viewModel = _consultaTituloFinanceiroApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
        private VisualizarTituloFinanceiroViewModel ConfigurarViewModelVisualizar(VisualizarTituloFinanceiroViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
        private Dictionary<string, ArquivoRetornoCNAB240> ProcessarArquivoRetorno()
        {
            var arquivos = new Dictionary<string, ArquivoRetornoCNAB240>();

            if (Request.Files.Count > 0)
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];

                    if (file != null && file.ContentLength > 0)
                    {
                        try
                        {
                            var arquivoRetorno = new ArquivoRetornoCNAB240(file.InputStream);
                            arquivoRetorno.LerArquivoRetorno(new BoletoNet.Banco(104));
                            arquivos.Add(file.FileName, arquivoRetorno);
                        }
                        catch (Exception ex)
                        {
                            AdicionarMensagem(ex.InnerException?.Message ?? ex.Message, ETipoMensagem.ERRO);
                        }
                    }
                    else
                        AdicionarMensagem("Informe o Arquivo de Retorno!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
            }
            else
                AdicionarMensagem("Informe o Arquivo de Retorno!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

            return arquivos;
        }
    }
}