namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Art.Tos.DePara;
    using Application.Interfaces.Modules.Atendimento.Certidao.PF;
    using Application.Interfaces.Modules.Atendimento.Certidao.PJ;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.DividaAtiva.ConsultaPublica;
    using Application.Interfaces.Modules.Eleicao;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.Interfaces.Modules.Fiscalizacao.Comunicado;
    using Application.Interfaces.Modules.GestaoDocumento;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.Interfaces.Modules.Processo.Administrativo.ConsultaPublica;
    using Application.Interfaces.Modules.Processo.Administrativo.ConsultaPublica.Documento;
    using Application.Interfaces.Modules.Processo.AutoInfracao;
    using Application.Interfaces.Modules.Processo.AutoInfracao.ConsultaPublica;
    using Application.Interfaces.Modules.Receiturario;
    using Application.Interfaces.Modules.Receiturario.Bloco;
    using Application.Interfaces.Modules.SistemaLegado.Art;
    using Application.ViewModel.Atendimento.Certidao;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Cadastro.EmpresaSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema;
    using Application.ViewModel.Financeiro.Boleto.ConsultaPublica;
    using Application.ViewModel.Ouvidoria.Manifesto;
    using Application.ViewModel.Receituario.ConsultaPublica;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro.EmpresaSistema;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using Business.Logic.Ouvidoria;
    using Commons.Util;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Ouvidoria;
    using MVC.Controllers.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;

    [AllowAnonymous]
    public partial class ConsultaPublicaController : BaseController
    {
        private readonly IConsultaPublicaComunicadoFiscalizacaoApplication _consultaPublicaComunicadoFiscalizacaoApp;
        private readonly IConsultaLocalVotacaoApplication _consultaLocalVotacaoApp;
        private readonly IConsultaPublicaReceitaAgronomicaApplication _consultaPublicaReceitaAgronomicaApp;
        private readonly IVersaoApplication _versaoApplication;
        private readonly IConsultaPublicaCertidaoPessoaJuridicaApplication _consultaPublicaCertidaoPjApp;
        private readonly IAnexoApplication _anexoApp;
        private readonly IConsultaPublicaProcessoAIApplication _consultaPublicaProcessoAIApp;
        private readonly IProcessoAutoInfracaoApplication _processoAutoInfracaoApp;
        private readonly IConsultaPublicaDocumentoProcessoAdministrativoApplication _consultaPublicaDocumentoProcessoAdministrativoApp;
        private readonly IConsultaPublicaProcessoAdministrativoApplication _consultaPublicaProcessoAdministrativoApp;
        private readonly IProcessoAdmLogGeracaoPdfApplication _processoAdmLogGeracaoPdfApp;
        private readonly IConsultaPublicaTipoPublicacaoProcessoAdministrativoApplication _consultaPublicaTipoPublicacaoProcessoAdministrativoApp;
        private readonly ITipoPublicacaoProcessoAdmApplication _tipoPublicacaoProcessoAdmApp;
        private readonly IConsultaPublicaDividaAtivaAdmApplication _consultaPublicaDividaAtivaAdmApp;
        private readonly IConsultaPublicaCertidaoPessoaFisicaApplication _consultaPublicaCertidaoPessoaFisicaApp;
        private readonly IConsultaPublicaBoletoApplication _consultaPublicaBoletoFisicaApp;
        private readonly IConsultaPublicaProcedimentoOuManualApplication _consultaPublicaProcedimentoOuManualApp;
        private readonly IAreaApplication _areaApp;
        private readonly IServicoApplication _servicoApp;
        private readonly IConsultaPublicaArtApplication _consultaPublicaArtApp;
        private readonly IBoletoApplication _boletoApp;
        private readonly IBoletoNetApplication _boletoNetApp;
        private readonly IConsultaDeParaTOSProfissionalApplication _consultaDeParaTosApp;
        private readonly IConsultaPublicaNumeroBlocoReceitaAgronomicaApplication _consultaPublicaNumeroBlocoReceitaAgronomicaApp;
        private readonly IConsultaArtSistemaLegadoApplication _consultaArtSistemaLegadoApp;
        private readonly ICertidaoPessoaFisicaApplication _certidaoPessoaFisicaApp;
        private readonly ICertidaoPessoaJuridicaApplication _certidaoPessoaJuridicaApp;


        public ConsultaPublicaController(IConsultaPublicaComunicadoFiscalizacaoApplication consultaPublicaComunicadoFiscalizacaoApp, IConsultaLocalVotacaoApplication consultaLocalVotacaoApp,
            IConsultaPublicaReceitaAgronomicaApplication consultaPublicaReceitaAgronomicaApp, IVersaoApplication versaoApplication, IConsultaPublicaCertidaoPessoaJuridicaApplication consultaPublicaCertidaoPjApp,
            IAnexoApplication anexoApp, IConsultaPublicaProcessoAIApplication consultaPublicaProcessoAiApp, IProcessoAutoInfracaoApplication processoAutoInfracaoApp,
            IConsultaPublicaDocumentoProcessoAdministrativoApplication consultaPublicaDocumentoProcessoAdministrativoApp, IConsultaPublicaProcessoAdministrativoApplication consultaPublicaProcessoAdministrativoApp,
            IProcessoAdmLogGeracaoPdfApplication processoAdmLogGeracaoPdfApp, IConsultaPublicaTipoPublicacaoProcessoAdministrativoApplication consultaPublicaTipoPublicacaoProcessoAdministrativoApp,
            ITipoPublicacaoProcessoAdmApplication tipoPublicacaoProcessoAdmApp, IConsultaPublicaDividaAtivaAdmApplication consultaPublicaDividaAtivaAdmApp,
            IConsultaPublicaCertidaoPessoaFisicaApplication consultaPublicaCertidaoPessoaFisicaApp, IConsultaPublicaBoletoApplication consultaPublicaBoletoFisicaApp, IAreaApplication areaApp,
            IServicoApplication servicoApp, IConsultaPublicaArtApplication consultaPublicaArtApp, IBoletoApplication boletoApp, IConsultaPublicaProcedimentoOuManualApplication consultaPublicaProcedimentoOuManualApp,
            IBoletoNetApplication boletoNetApp, IConsultaDeParaTOSProfissionalApplication consultaDeParaTosApp, IConsultaPublicaNumeroBlocoReceitaAgronomicaApplication consultaPublicaNumeroBlocoReceitaAgronomicaApp,
            IConsultaArtSistemaLegadoApplication consultaArtSistemaLegadoApp,
            ICertidaoPessoaFisicaApplication certidaoPessoaFisicaApp,
            ICertidaoPessoaJuridicaApplication certidaoPessoaJuridicaApp
            )
        {
            _consultaPublicaComunicadoFiscalizacaoApp = consultaPublicaComunicadoFiscalizacaoApp;
            _consultaLocalVotacaoApp = consultaLocalVotacaoApp;
            _consultaPublicaReceitaAgronomicaApp = consultaPublicaReceitaAgronomicaApp;
            _versaoApplication = versaoApplication;
            _consultaPublicaCertidaoPjApp = consultaPublicaCertidaoPjApp;
            _anexoApp = anexoApp;
            _consultaPublicaProcessoAIApp = consultaPublicaProcessoAiApp;
            _processoAutoInfracaoApp = processoAutoInfracaoApp;
            _consultaPublicaDocumentoProcessoAdministrativoApp = consultaPublicaDocumentoProcessoAdministrativoApp;
            _consultaPublicaProcessoAdministrativoApp = consultaPublicaProcessoAdministrativoApp;
            _processoAdmLogGeracaoPdfApp = processoAdmLogGeracaoPdfApp;
            _consultaPublicaTipoPublicacaoProcessoAdministrativoApp = consultaPublicaTipoPublicacaoProcessoAdministrativoApp;
            _tipoPublicacaoProcessoAdmApp = tipoPublicacaoProcessoAdmApp;
            _consultaPublicaDividaAtivaAdmApp = consultaPublicaDividaAtivaAdmApp;
            _consultaPublicaCertidaoPessoaFisicaApp = consultaPublicaCertidaoPessoaFisicaApp;
            _consultaPublicaBoletoFisicaApp = consultaPublicaBoletoFisicaApp;
            _areaApp = areaApp;
            _servicoApp = servicoApp;
            _consultaPublicaArtApp = consultaPublicaArtApp;
            _boletoApp = boletoApp;
            _consultaPublicaProcedimentoOuManualApp = consultaPublicaProcedimentoOuManualApp;
            _boletoNetApp = boletoNetApp;
            _consultaDeParaTosApp = consultaDeParaTosApp;
            _consultaPublicaNumeroBlocoReceitaAgronomicaApp = consultaPublicaNumeroBlocoReceitaAgronomicaApp;
            _consultaArtSistemaLegadoApp = consultaArtSistemaLegadoApp;
            _certidaoPessoaFisicaApp = certidaoPessoaFisicaApp;
            _certidaoPessoaJuridicaApp = certidaoPessoaJuridicaApp;
        }

        public ActionResult Index()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Index.cshtml");
        }

        public ActionResult Certidao(ConsultaPublicaCertidaoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Certidao/ConsultaCertidao.cshtml", viewModel ?? new ConsultaPublicaCertidaoViewModel());
        }

        public ActionResult ProfissionalSistema()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Profissional/ConsultaProfissional.cshtml", new ConsultaPublicaProfissionalSistemaViewModel());
        }

        public ActionResult EmpresaSistema()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Empresa/ConsultaEmpresa.cshtml", new ConsultaPublicaEmpresaSistemaViewModel());
        }

        public ActionResult Boleto()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Boleto/ConsultaBoleto.cshtml");
        }

        public ActionResult Manifesto()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Manifesto/ConsultaManifesto.cshtml");
        }

        public ActionResult NumeroBlocoReceitaAgronomica()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Receituario/Bloco/ConsultaNumeroBlocoReceitaAgronomica.cshtml");
        }

        [HttpPost]
        public ActionResult PesquisarBoletos(ConsultaPublicaBoletoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel = _consultaPublicaBoletoFisicaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Atendimento/ConsultaPublica/Boleto/_ResultadoConsulta.cshtml", viewModel);
        }

        public ActionResult ImprimirBoletoModal(int id, string nossoNumero)
        {
            var boletoViewModel = _boletoApp.ObterPorID(id);
            ViewBag.LinkID = id;
            ViewBag.BoletoFoiTransmitido = boletoViewModel?.DataTransmissaoCaixa.HasValue;
            ViewBag.NossoNumero = nossoNumero;
            ViewBag.LinhaDigitavel = _boletoNetApp.GerarBoletoBancarioConsultaPublica(id, nossoNumero)?.Boleto?.CodigoBarra?.LinhaDigitavel;

            return PartialView("~/Views/Atendimento/ConsultaPublica/Boleto/_Imprimir.cshtml");
        }

        public ActionResult ImprimirBoleto(int id, string nossoNumero)
        {
            var output = new MemoryStream();
            var bb = _boletoNetApp.GerarBoletoBancarioConsultaPublica(id, nossoNumero);
            if (bb == null) return RedirectToAction("Index");

            var file = bb.MontaBytesPDF();
            if (file != null)
            {
                output.Write(file, 0, file.Length);
                output.Position = 0;
            }

            HttpContext.Response.AddHeader("content-disposition", "inline; filename=Boleto" + bb.Boleto.NossoNumero + ".pdf");
            return new FileStreamResult(output, "application/pdf");
        }

        [HttpPost]
        public ActionResult PesquisarCertidao(ConsultaPublicaCertidaoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel.ValidarCaptcha(viewModel.ValorCaptcha);
            LimparRelatorioDaSessao();

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return viewModel.TipoCertidao == ETipoCertidao.FÍSICA ? PesquisarCertidaoPF(viewModel) : PesquisarCertidaoPJ(viewModel);
        }

        //[HttpPost]
        //public ActionResult PesquisarCertidao(ConsultaPublicaCertidaoViewModel viewModel)
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    viewModel.ValorCaptchaSessao = ValorCaptcha;
        //    viewModel.ValidarCaptcha(viewModel.ValorCaptcha);

        //    if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

        //    viewModel = viewModel.TipoCertidao == ETipoCertidao.FÍSICA ? _consultaPublicaCertidaoPessoaFisicaApp.ConsultarCertidao(viewModel) : _consultaPublicaCertidaoPjApp.ConsultarCertidao(viewModel);
        //    return PartialView("~/Views/Atendimento/ConsultaPublica/Certidao/_ResultadoConsulta.cshtml", viewModel);
        //}

        private ActionResult PesquisarCertidaoPF(ConsultaPublicaCertidaoViewModel viewModel)
        {
            _consultaPublicaCertidaoPessoaFisicaApp.ConsultarCertidao(viewModel);

            if (!viewModel.PodeImprimirPdfPF())
            {
                EmiteMensagem(viewModel.ObterMensagens(), true);
                return PartialView("~/Views/Atendimento/ConsultaPublica/Certidao/_ResultadoConsulta.cshtml", viewModel);
            }

            if(viewModel.CertidaoPessoaFisica.TipoCertidaoPFValorID == ETipoCertidaoPF.Acervo_Técnico_com_registro && viewModel.CertidaoPessoaFisica.ArquivoID.HasValue)
                return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImpressaoImagemOuPdfPorArquivoID", "Anexo", new { arquivoID = viewModel.CertidaoPessoaFisica.ArquivoID })));

            AdicionarPDFNaSessao(File(new EmitirRelatorio(_certidaoPessoaFisicaApp.EmitirRelatorioPorNumeroETipo(viewModel.CertidaoPessoaFisica.Numero.ToString(), viewModel.CertidaoPessoaFisica.TipoCertidaoPFValorID, WebConfig.EnderecoDaAplicacao)).ObtemRelatorioBinario(), "application/pdf"));

            return PartialView("_ImprimirRelatorio");
        }
        private ActionResult PesquisarCertidaoPJ(ConsultaPublicaCertidaoViewModel viewModel)
        {
            _consultaPublicaCertidaoPjApp.ConsultarCertidao(viewModel);

            if (!viewModel.PodeImprimirPdfPJ())
            {
                EmiteMensagem(viewModel.ObterMensagens(), true);
                return PartialView("~/Views/Atendimento/ConsultaPublica/Certidao/_ResultadoConsulta.cshtml", viewModel);
            }

            AdicionarPDFNaSessao(File(new EmitirRelatorio(_certidaoPessoaJuridicaApp.EmitirRelatorioPorNumeroETipo(viewModel.CertidaoPessoaJuridica.Numero.ToString(), viewModel.CertidaoPessoaJuridica.TipoCertidaoPJValorID, WebConfig.EnderecoDaAplicacao)).ObtemRelatorioBinario(), "application/pdf"));

            return PartialView("_ImprimirRelatorio");
        }

        [HttpPost]
        public ActionResult PesquisarProfissionalSistema(ConsultaPublicaProfissionalSistemaViewModel vm)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var business = new ConsultaPublicaProfissionalSistemaBusiness
            {
                Entidade = Mapper.Map<ProfissionalSistema>(vm),
                PaginaAtual = vm.PaginaAtual
            };

            business.ValidaConsultaPublica(ValorCaptcha, vm.ValorCaptcha);
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            vm.Profissionais = business.Profissionais;
            vm.QtdItens = business.QtdtItens;
            vm.QtdPaginas = business.QtdPaginas;
            AdicionarMensagens(business.ObterMensagens());
            return View("~/Views/Atendimento/ConsultaPublica/Profissional/_ResultadoConsulta.cshtml", vm);
        }

        [HttpPost]
        public ActionResult PesquisarEmpresaSistema(ConsultaPublicaEmpresaSistemaViewModel vm)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var business = new ConsultaPublicaEmpresaSistemaBusiness
            {
                Entidade = Mapper.Map<EmpresaSistema>(vm),
                PaginaAtual = vm.PaginaAtual
            };
            business.ValidaConsultaPublica(ValorCaptcha, vm.ValorCaptcha);
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            vm.Empresas = business.Empresas;
            vm.QtdItens = business.QtdtItens;
            vm.QtdPaginas = business.QtdPaginas;
            AdicionarMensagens(business.ObterMensagens());
            return View("~/Views/Atendimento/ConsultaPublica/Empresa/_ResultadoConsulta.cshtml", vm);
        }

        [HttpPost]
        public ActionResult PesquisarManifesto(ConsultaPublicaManifestoViewModel vm)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var business = new ManifestoBusiness { Entidade = new Manifesto { ProtocoloManifesto = new Protocolo { NumeroProtocolo = vm.NumeroProtocolo } } };
            business.ValidaConsultaPublica(ValorCaptcha, vm.ValorCaptcha);
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            var manifesto = business.Obter(vm.NumeroProtocolo);
            if (manifesto == null) return AlertErro(business.ObterMensagens());

            if (manifesto.Anonimo) return AlertErro(new List<Mensagem> { new Mensagem($"Manifesto Anônimo não pode ser visualizado! Protocolo: {manifesto.ProtocoloManifesto.ProtocoloFormatado}", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

            business.CarregarAnexos(manifesto);
            if (manifesto.Anexos != null && manifesto.Anexos.Any()) vm.AnexoViewModel = new AnexoViewModel { Anexos = manifesto.Anexos };

            vm.Manifesto = manifesto;
            EmiteMensagem(true);
            return PartialView("~/Views/Atendimento/ConsultaPublica/Manifesto/_ResultadoConsulta.cshtml", vm);
        }

        [HttpPost]
        public ActionResult PesquisarNumeroBlocoReceitaAgronomica(ConsultaPublicaNumeroBlocoReceitaAgronomicaViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            viewModel.ValorCaptchaSessao = ValorCaptcha;
            viewModel = _consultaPublicaNumeroBlocoReceitaAgronomicaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            return PartialView("~/Views/Atendimento/ConsultaPublica/Receituario/Bloco/_ResultadoConsulta.cshtml", viewModel);
        }
    }
}