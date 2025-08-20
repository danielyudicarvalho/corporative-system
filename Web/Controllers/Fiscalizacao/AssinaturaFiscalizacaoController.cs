namespace MVC.Controllers.Fiscalizacao
{
    using System;
    using System.Web.Mvc;
    using System.Linq;
    using Business.Logic.Fiscalizacao.Auto;
    using Application.Interfaces.Modules.Administracao;
    using Application.ViewModel.Fiscalizacao.Assinatura;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using Application.Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using Application.Interfaces.Modules.Fiscalizacao.Ficha;
    using Architecture;
    public class AssinaturaFiscalizacaoController : BaseController
    {
        private const string controller = "AssinaturaFiscalizacao";

        private readonly IFichaVisitaApplication fichaVisitaApp;
        private readonly IAutoInfracaoApplication autoInfracaoApp;
        private readonly IVersaoApplication versaoApplication;
        private readonly IConfiguracaoSistemaApplication configuracaoSistemaApp;

        public AssinaturaFiscalizacaoController(IAutoInfracaoApplication autoInfracaoApp, IFichaVisitaApplication fichaVisitaApp, IVersaoApplication versaoApplication, IConfiguracaoSistemaApplication configuracaoSistemaApp)
        {
            this.autoInfracaoApp = autoInfracaoApp;
            this.fichaVisitaApp = fichaVisitaApp;
            this.versaoApplication = versaoApplication;
            this.configuracaoSistemaApp = configuracaoSistemaApp;
        }

        [HttpGet, PermissaoAcesso("Assinar", controller)]
        public ActionResult Assinar()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new AssinaturaViewModel
            {
                Autos = autoInfracaoApp.ObterAutosAguardandoAssinaturaPorFiscalID(UsuarioLogado.PessoaID),
                Fichas = fichaVisitaApp.ObterFichasAguardandoAssinaturaPorFiscalID(UsuarioLogado.PessoaID).ToList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                VersaoAssinador = versaoApplication.ObterUltimaVersaoAtivaPorTipo(ETipoVersao.ASSINADOR_DIGITAL)?.NomeVersao
            };

            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("AutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("FichaVisita"));

            return View("~/Views/Fiscalizacao/Assinatura/Assinar.cshtml", viewModel);
        }

        [PermissaoAcesso("Assinar", controller)]
        public JsonResult ObterAutoBase64(int id)
        {
            string retorno = string.Empty;

            try
            {
                var business = new AutoInfracaoBusiness {EntidadeRelatorio = new AutoInfracaoRelatorio {ID = id}};
                retorno = Convert.ToBase64String(new EmitirRelatorio(business.EmitirRelatorio()).ObtemRelatorioBinario());
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
            }

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Assinar", controller)]
        public JsonResult ObterFichaBase64(int id)
        {
            string retorno = string.Empty;

            try
            {
                var viewModel = fichaVisitaApp.ObterParaAssinaturaPorResponsavelID(id);
                if(viewModel == null) return Json(retorno, JsonRequestBehavior.AllowGet);

                var relatorioFicha = new EmitirRelatorio(fichaVisitaApp.EmitirRelatorioPorResponsavel(viewModel.FichaVisitaID, id)).ObtemRelatorioBinario();
                var relatorioComAnexos = fichaVisitaApp.EmitirRelatorioComAnexos(relatorioFicha, viewModel.FichaVisitaID);

                if (relatorioComAnexos.RelatorioFichaComAnexos.Arquivo == null) return Json(retorno, JsonRequestBehavior.AllowGet);

                retorno = Convert.ToBase64String(relatorioComAnexos.RelatorioFichaComAnexos.Arquivo);
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
            }

            var jsonResult = Json(retorno, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        [HttpPost, PermissaoAcesso("Assinar", controller)]
        public JsonResult AssinarCertificado(int id, string autoAssinado)
        {
            var status = "error";
            var msg = string.Empty;

            if (string.IsNullOrEmpty(autoAssinado)) return Json(new { status, msg = "Informe o PDF assinado." }, JsonRequestBehavior.AllowGet);

            var arquivo = Convert.FromBase64String(autoAssinado);
            var validaPdf = new PDFAssinadoDigitalmente();

            if (validaPdf.ValidarDocumentoAssinadoDigitalmente(arquivo))
            {
                //Removida pela tarefa 42932
                //business.EnviarEmailNotificador = EnviarEmailNotificador;
                var business = new AutoInfracaoBusiness {UsuarioLogado = UsuarioLogado};
                configuracaoSistemaApp.ObterConfiguracaoAtiva();
                business.ConfiguracaoSistema = configuracaoSistemaApp.Entidade;
                business.AnexarAutoAssinado(id, Configuracao.EnderecoDaAplicacao, WebConfig.NomeDoBancoArquivoAtivo, validaPdf.Firmas, new Anexo { Arquivo = arquivo });
                status = business.EhValido ? "success" : "error";
                msg = string.Join(", ", business.ObterMensagens().Select(x => x.Texto));
            }
            else
            {
                msg = "PDF não foi assinado digitalmente.";
            }

            return Json(new { status, msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Assinar", controller)]
        public JsonResult AssinarFichaCertificado(int id, string fichaAssinada)
        {
            var status = "error";
            var msg = string.Empty;

            if (string.IsNullOrEmpty(fichaAssinada)) return Json(new { status, msg = "Informe o PDF assinado." }, JsonRequestBehavior.AllowGet);

            var arquivo = Convert.FromBase64String(fichaAssinada);
            var validaPdf = new PDFAssinadoDigitalmente();

            if (validaPdf.ValidarDocumentoAssinadoDigitalmente(arquivo))
            {

                var viewModel = new AssinaturaFichaVisitaViewModel {ResponsavelFichaVisitaID = id,Firmas = validaPdf.Firmas};
                viewModel.InformarAnexo(arquivo);
                fichaVisitaApp.Assinar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
                status = viewModel.EhValido ? "success" : "error";
                msg = string.Join(", ", viewModel.ObterMensagensPorExtenso());
            }
            else
            {
                msg = "PDF não foi assinado digitalmente.";
            }

            return Json(new { status, msg }, JsonRequestBehavior.AllowGet);
        }
    }
}