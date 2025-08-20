namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Processo;
    using Application.ViewModel.Processo.AutoInfracao.Julgamento;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("InformarJulgamento", _controller)]
        public ActionResult InformarJulgamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoAutoInfracaoViewModel = _processoAutoInfracaoApp.ObterParaInformarJulgamento(id);
            if (!processoAutoInfracaoViewModel.EhValido)
            {
                EmiteMensagem(processoAutoInfracaoViewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id });
            }

            var viewModel = new InformarJulgamentoProcessoAIViewModel();
            viewModel.ConfigurarParaInformarJulgamento(processoAutoInfracaoViewModel, _processoAIInstanciaJulgadoraApp.ObterTodasAtivas(), new List<ProcessoMotivoViewModel>(), null);
            EmiteMensagem(viewModel.ObterMensagens());
            RemoverAnexoDecisaoJulgamento();
            return View("~/Views/Processo/AutoInfracao/Julgamento/InformarJulgamento.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("InformarJulgamento", _controller)]
        public ActionResult InformarJulgamento(InformarJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoAutoInfracaoViewModel = _processoAutoInfracaoApp.ObterParaInformarJulgamento(viewModel.ProcessoAutoInfracaoID);
            if (!processoAutoInfracaoViewModel.EhValido)
            {
                EmiteMensagem(processoAutoInfracaoViewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAutoInfracaoID, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Julgamento });
            }

            viewModel = GerarRelatorioRecurso(viewModel);
            if (viewModel.EhValido)
            {
                viewModel.Anexo = AnexoDecisao;
                viewModel = _processoAutoInfracaoApp.InformarJulgamento(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            }

            if (viewModel.EhValido)
            {
                RemoverAnexoDecisaoJulgamento();
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAutoInfracaoID });
            }

            EmiteMensagem(viewModel.ObterMensagens());
            viewModel.ConfigurarParaInformarJulgamento(processoAutoInfracaoViewModel, _processoAIInstanciaJulgadoraApp.ObterTodasAtivas(), _processoMotivoApp.ObterAtivosPorSituacaoRelatoJulgamento((ESituacaoPenalidadeComSituacaoRelato)(viewModel.SituacaoPenalidadeValorID ?? 0)), _profissionalSistemaApp.ObterConvertendoEmViewModel(viewModel.RelatorProcessoID ?? 0));
            return View("~/Views/Processo/AutoInfracao/Julgamento/InformarJulgamento.cshtml", viewModel);
        }

        [PermissaoAcesso("InformarJulgamento", _controller)]
        public JsonResult Select2QueryProfissionaisSistema(Select2Query param)
        {
            return Json(_profissionalSistemaApp.Select2QueryProfissionaisSistema(param), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("InformarJulgamento", _controller)]
        public virtual JsonResult UploadAnexoDecisaoJulgamento()
        {
            var arquivos = Request.Files;
            if (arquivos == null || arquivos.Count == 0 || arquivos[0] == null || !UsuarioEstaLogado) return Json(new { status = "error" }, JsonRequestBehavior.AllowGet);

            var arquivo = arquivos[0];
            using (var inputStream = arquivo.InputStream)
            {
                using (var ms = new MemoryStream())
                {
                    inputStream.CopyTo(ms);
                    var nomes = arquivo.FileName.Split('\\');
                    AnexoDecisao = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = ms.ToArray() };
                }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InformarJulgamento", _controller)]
        public JsonResult RemoverAnexoDecisaoJulgamento()
        {
            AnexoDecisao = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("InformarJulgamento", _controller)]
        public JsonResult InstanciaJulgadoraEhPlenarioCONFEA(int processoAIInstanciaJulgadoraID)
        {
            return Json(_processoAIInstanciaJulgadoraApp.InstanciaJulgadoraEhPlenarioCONFEA(processoAIInstanciaJulgadoraID), JsonRequestBehavior.AllowGet);
        }

        private NovoAnexoViewModel AnexoDecisao
        {
            get
            {
                var anx = TempData["AnexoDecisaoInformarJulgamento"];
                return anx != null ? (NovoAnexoViewModel)TempData["AnexoDecisaoInformarJulgamento"] : null;
            }
            set { TempData["AnexoDecisaoInformarJulgamento"] = value; }
        }
        private InformarJulgamentoProcessoAIViewModel GerarRelatorioRecurso(InformarJulgamentoProcessoAIViewModel viewModel)
        {
            if (!viewModel.DefesaRecursoID.HasValue)
            {
                viewModel.DocumentoRecurso = null;
                return viewModel;
            }

            try
            {
                _defesaRecursoApp.EntidadeRelatorio = new Relatorio { ID = viewModel.DefesaRecursoID };
                if (!_defesaRecursoApp.ExisteRelatorio())
                {
                    viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do recurso!");
                    return viewModel;
                }

                viewModel.DocumentoRecurso = new DocumentoPdf
                {
                    DocumentoID = viewModel.DefesaRecursoID.Value,
                    Arquivo = new EmitirRelatorio(_defesaRecursoApp.EmitirRelatorio()).ObtemRelatorioBinario(),
                    Data = Now,
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                };

                return viewModel;
            }
            catch
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do recurso!");
                return viewModel;
            }
        }
    }
}