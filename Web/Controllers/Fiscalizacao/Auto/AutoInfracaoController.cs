namespace MVC.Controllers.Fiscalizacao.Auto
{
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Fiscalizacao.Ficha;
    using Application.ViewModel.Fiscalizacao.Auto;
    using Application.ViewModel.Fiscalizacao.Auto.Visualizar;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Cadastro;
    using Business.Logic.Fiscalizacao.Auto;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;

    public partial class AutoInfracaoController : BaseController
    {
        private const string controller = "AutoInfracao";
        private readonly AutoInfracaoBusiness _business;
        private readonly AreaBusiness _areaBusiness;
        private readonly FichaVisitaBusiness _fichaVisitaBusiness;
        private readonly IrregularidadeAtividadeResponsavelFichaVisitaBusiness _irregularidadeAtividadeResponsavelFichaVisitaBusiness;
        private readonly MunicipioBusiness _municipioBusiness;
        private readonly IConfiguracaoSistemaApplication _configuracaoSistemaApp;
        private readonly IAnexoApplication _anexoApp;
        private readonly IFichaVisitaApplication _fichaVisitaApp;
        private readonly IAutoInfracaoApplication _autoInfracaoApp;
        private readonly IPessoaFisicaApplication _pessoaFisicaApp;
        private readonly IMotivoFiscalizacaoApplication _motivoFiscalizacaoApp;
        private readonly IBoletoNetApplication boletoNetApp;
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;
        private readonly IEmpresaSistemaApplication empresaSistemaApp;
        public readonly IArtApplication artApp;
        private readonly IIrregularidadeFiscalizadaApplication irregularidadeFiscalizadaApp;

        public AutoInfracaoController(IConfiguracaoSistemaApplication configuracaoSistemaApp, IAnexoApplication anexoApp, IFichaVisitaApplication fichaVisitaApp,
            IAutoInfracaoApplication autoInfracaoApp, IPessoaFisicaApplication pessoaFisicaApp, IMotivoFiscalizacaoApplication motivoFiscalizacaoApp, IBoletoNetApplication boletoNetApp, IProfissionalSistemaApplication profissionalSistemaApp, IEmpresaSistemaApplication empresaSistemaApp, IArtApplication artApp, IIrregularidadeFiscalizadaApplication irregularidadeFiscalizadaApp)
        {
            _configuracaoSistemaApp = configuracaoSistemaApp;
            _anexoApp = anexoApp;
            _fichaVisitaApp = fichaVisitaApp;
            _autoInfracaoApp = autoInfracaoApp;
            _pessoaFisicaApp = pessoaFisicaApp;
            _motivoFiscalizacaoApp = motivoFiscalizacaoApp;
            this.boletoNetApp = boletoNetApp;
            this.profissionalSistemaApp = profissionalSistemaApp;
            this.empresaSistemaApp = empresaSistemaApp;
            this.artApp = artApp;
            this.irregularidadeFiscalizadaApp = irregularidadeFiscalizadaApp;
            _business = new AutoInfracaoBusiness();
            _areaBusiness = new AreaBusiness();
            _fichaVisitaBusiness = new FichaVisitaBusiness();
            _irregularidadeAtividadeResponsavelFichaVisitaBusiness = new IrregularidadeAtividadeResponsavelFichaVisitaBusiness();
            _municipioBusiness = new MunicipioBusiness();
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(string id)
        {
            return VisualizarAuto(id);
        }

        [PermissaoAcesso("VisualizarAutuacao", controller)]
        public ActionResult VisualizarAutuacao(string id)
        {
            return VisualizarAuto(id);
        }

        [HttpPost, PermissaoAcesso("Substituir", controller)]
        public virtual JsonResult Upload(int id)
        {
            var status = "Error";
            var msg = string.Empty;

            var arquivos = Request.Files;
            if (arquivos == null || arquivos.Count <= 0) return Json(new { status, msg = "Informe o PDF assinado." }, JsonRequestBehavior.AllowGet);

            var arquivo = arquivos[0];
            if (arquivo != null)
            {
                using (var inputStream = arquivo.InputStream)
                {
                    var memoryStream = inputStream as MemoryStream;
                    if (memoryStream == null)
                    {
                        memoryStream = new MemoryStream();
                        inputStream.CopyTo(memoryStream);
                    }

                    var validaPdf = new PDFAssinadoDigitalmente();

                    if (validaPdf.ValidarDocumentoAssinadoDigitalmente(memoryStream.ToArray()))
                    {
                        var nomes = arquivo.FileName.Split('\\');
                        var anexo = new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() };
                        _business.EnviarEmailNotificador = EnviarEmailNotificador;
                        _business.UsuarioLogado = UsuarioLogado;
                        _configuracaoSistemaApp.ObterConfiguracaoAtiva();
                        _business.ConfiguracaoSistema = _configuracaoSistemaApp.Entidade;
                        _business.AnexarAutoAssinado(id, Configuracao.EnderecoDaAplicacao, WebConfig.NomeDoBancoArquivoAtivo, validaPdf.Firmas, anexo);
                        status = _business.EhValido ? "OK" : "Error";
                        msg = string.Join(", ", _business.ObterMensagens().Select(x => x.Texto));
                    }
                    else
                    {
                        status = "Error";
                        msg = "PDF não foi assinado digitalmente.";
                    }
                }
            }

            return Json(new { status, msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Substituir", controller)]
        public ActionResult Area(AreaAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.AlterarArea(viewModel.AutoInfracaoID, viewModel.AreaSelecionada);

            if (!_business.EhValido) return AlertErro(_business.ObterMensagens());

            EmiteMensagem(_business.ObterMensagens());
            return PartialView("~/Views/Fiscalizacao/Auto/Visualizar/_AbaArea.cshtml", Mapper.Map<VisualizarAutoInfracaoViewModel>(_business.Entidade));
        }

        [HttpPost, PermissaoAcesso("Substituir", controller)]
        public ActionResult Substituir(SubstituirAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.EnviarEmailNotificador = EnviarEmailNotificador;
            _business.UsuarioLogado = UsuarioLogado;
            _business.GerarAutoInfracaoApartirDeOutroAuto(viewModel.AutoInfracaoID, viewModel.GrauMulta ?? 0, viewModel.Email);
            EmiteMensagem(_business.ObterMensagens());

            if (!_business.EhValido) return RedirectToAction("Visualizar", new { id = _business.Entidade.Numero });

            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("AlterarSituacao", controller)]
        public ActionResult AlterarSituacao(AlterarSituacaoAutoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.AlterarSituacao(viewModel.AutoInfracaoID, (ESituacaoAutoInfracao?)viewModel.Situacao, viewModel.MotivoFiscalizacaoID, viewModel.JustificativaArquivamento);
            EmiteMensagem(_business.ObterMensagens());

            return RedirectToAction("Visualizar", new { id = _business.Entidade.Numero });
        }

        [HttpPost, PermissaoAcesso("GerarBoleto", controller)]
        public ActionResult GerarBoleto(GerarBoletoViewModel viewModel, bool profissional = false)
        {
            try
            {
                ImprimirBoletoAutoInfracaoID = null;

                if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

                _business.UsuarioLogado = UsuarioLogado;
                _business.GerarBoleto(viewModel.AutoInfracaoID);

                if (!_business.EhValido) return AlertErro(_business.ObterMensagens());

                ImprimirBoletoAutoInfracaoID = _business.Entidade.AutoInfracaoID;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao gerar boleto", ETipoMensagem.ERRO) });
            }

            EmiteMensagem(true);

            var consultaViewModel = Mapper.Map<ConsultaAutoInfracaoViewModel>(viewModel);
            return profissional ? ConsultaAutoInfracaoResponsavelPaginacao(consultaViewModel) : ConsultaAutoInfracaoPaginacao(consultaViewModel);
        }

        [PermissaoAcesso("GerarBoleto", controller)]
        public ActionResult GerarBoletoPelaVisualizacao(int id)
        {
            try
            {
                if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

                _business.UsuarioLogado = UsuarioLogado;
                _business.GerarBoleto(id);

                return !_business.EhValido ? AlertErro(_business.ObterMensagens()) : ImprimirBoletoMetodo(id);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao gerar boleto", ETipoMensagem.ERRO) });
            }
        }

        [PermissaoAcesso("GerarBoleto", controller)]
        public ActionResult ImprimirBoletoGerarBoleto() //AutoInfracaoID 
        {
            var id = ImprimirBoletoAutoInfracaoID;
            if (id == null) return AlertErro(new List<Mensagem> { new Mensagem("Erro ao carregar o boleto!", ETipoMensagem.ERRO) });

            ImprimirBoletoAutoInfracaoID = null;
            return ImprimirBoletoMetodo(id.Value);
        }

        [PermissaoAcesso("ImprimirBoleto", controller)]
        public ActionResult ImprimirBoleto(int id) //AutoInfracaoID 
        {
            return ImprimirBoletoMetodo(id);
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdf", new { id })));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult ImprimirPdf(int id)
        {
            _business.UsuarioLogado = UsuarioLogado;
            _business.EntidadeRelatorio = new AutoInfracaoRelatorio { ID = id };

            if (!_business.ExisteRelatorio()) return AlertErro(_business.ObterMensagens());

            return new EmitirRelatorio(_business.EmitirRelatorio());
        }

        [AllowAnonymous]
        public ActionResult ImprimirAutoAssinado(string id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirPdfAutoAssinado", new { id })));
        }

        [AllowAnonymous]
        public ActionResult ImprimirPdfAutoAssinado(string id)
        {
            var autoInfracao = _business.ObterPorNumero(id);
            if (autoInfracao == null) return ObterImagemInexistente();

            var anexo = _anexoApp.ObterAtivoPorChaveENomeTabela(autoInfracao.AutoInfracaoID, typeof(AutoInfracao).FullName);
            if (anexo?.Arquivo == null) return ObterImagemInexistente();

            if (anexo.EhPdf)
            {
                var ms = new MemoryStream(anexo.Arquivo);
                return File(ms.ToArray(), "application/pdf");
            }

            var webImage = new WebImage(anexo.Arquivo);
            return File(webImage.GetBytes(), webImage.ImageFormat);
        }

        private int? ImprimirBoletoAutoInfracaoID
        {
            get { return TempData["ImprimirBoletoAutoInfracaoID"] as int?; }
            set { TempData["ImprimirBoletoAutoInfracaoID"] = value; }
        }
        private ActionResult ImprimirBoletoMetodo(int id) //AutoInfracaoID 
        {
            //GerarBoletoImprimirBoleto
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            var boletoID = _business.ObterBoletoIdParaImpressao(id);
            if (!_business.EhValido) return AlertErro(_business.ObterMensagens());

            ViewBag.LinkID = boletoID;
            ViewBag.BoletoFoiTransmitido = _business.Entidade.TituloFinanceiro?.GuiasComSituacao(ESituacaoGuia.ATIVO).FirstOrDefault()?.Boleto?.DataTransmissaoCaixa.HasValue;
            ViewBag.LinhaDigitavel = boletoNetApp.GerarBoletoBancario(boletoID, UsuarioLogado)?.Boleto?.CodigoBarra?.LinhaDigitavel;
            return PartialView("_ImprimirRelatorio");
        }
        private VisualizarAutoInfracaoViewModel ConfigurarViewModelVisualizar(VisualizarAutoInfracaoViewModel viewModel, AutoInfracao autoInfracao)
        {
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;

            if (viewModel.PodeGerarAISubstituto)
                viewModel.SubstituirViewModel = Mapper.Map<SubstituirAutoInfracaoViewModel>(autoInfracao);

            if (viewModel.PodeTrocarDeArea)
            {
                viewModel.AreaViewModel = Mapper.Map<AreaAutoInfracaoViewModel>(autoInfracao);
                viewModel.AreaViewModel.Areas = _areaBusiness.ObterCamarasAtivas();
            }

            if (viewModel.PodeAlterarSituacao)
            {
                viewModel.AlterarSituacaoViewModel = Mapper.Map<AlterarSituacaoAutoViewModel>(autoInfracao);
                viewModel.AlterarSituacaoViewModel.Motivos = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Auto_Infração________Arquivamento).ToList();
            }

            viewModel.Defesas.ForEach(defesa => defesa.DefesaRecurso.Anexos = _anexoApp.ObterAtivosPorChaveENomeTabela(defesa.DefesaRecurso.DefesaRecursoID, typeof(DefesaRecurso).FullName).ToList());
            if(viewModel.UltimoControlePostagem != null)
                viewModel.UltimoControlePostagem.Anexos = _anexoApp
                .ObterAtivosSemArquivoPorChaveENomeTabela(viewModel.UltimoControlePostagem.ControlePostagemID,
                    typeof(ControlePostagem).FullName).ToList();

            viewModel.ControlesPostagem.ForEach(controlePostagem => controlePostagem.Anexos = _anexoApp.ObterAtivosSemArquivoPorChaveENomeTabela(controlePostagem.ControlePostagemID, typeof(ControlePostagem).FullName).ToList());
            return viewModel;
        }
        private ActionResult VisualizarAuto(string id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _business.UsuarioLogado = UsuarioLogado;
            _business.ObterParaVisualizar(id);

            if (!_business.EhValido)
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            return View("~/Views/Fiscalizacao/Auto/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizar(Mapper.Map<VisualizarAutoInfracaoViewModel>(_business.Entidade), _business.Entidade));
        }
    }
}