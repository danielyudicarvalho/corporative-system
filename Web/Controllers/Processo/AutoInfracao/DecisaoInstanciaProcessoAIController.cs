namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Processo.AutoInfracao.Julgamento;
    using Application.ViewModel.Processo.AutoInfracao.Julgamento.Decicao;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Commons.Util;
    public partial class ProcessoAutoInfracaoController
    {
        [HttpGet, PermissaoAcesso("DecisaoInstancia", _controller)]
        public ActionResult DecisaoInstancia(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var visualizarViewModel = _processoAutoInfracaoApp.ObterParaVisualizar(id);
            if (!visualizarViewModel.EhValido || !visualizarViewModel.PodeInformarDecisaoInstancia)
            {
                EmiteMensagem(visualizarViewModel.ObterMensagens());
                return RedirectToAction("Index");
            }

            if (visualizarViewModel.ProcessoAIJulgamentoValido.AreaJulgamentoID.HasValue &&
                visualizarViewModel.ProcessoAdministrativo.AreaAtualID !=
                visualizarViewModel.ProcessoAIJulgamentoValido.AreaJulgamentoID)
            {
                AdicionarMensagem($"O processo ADM não está na {visualizarViewModel.ProcessoAIJulgamentoValido.DescricaoProcessoAIInstanciaJulgadora}!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
            }

            AnexoDecisaoInstancia = null;

            return View("~/Views/Processo/AutoInfracao/Decisao/Decisao.cshtml", ConfigurarViewModelInformarDecisaoInstancia(Mapper.Map<DecisaoInstanciaProcessoAIViewModel>(visualizarViewModel)));
        }

        [HttpPost, PermissaoAcesso("DecisaoInstancia", _controller)]
        public ActionResult DecisaoInstancia(DecisaoInstanciaProcessoAIViewModel viewModel)
        {
            viewModel.Anexo = AnexoDecisaoInstancia;
            _processoAutoInfracaoApp.InformarDecisaoInstancia(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            EmiteMensagem(_processoAutoInfracaoApp.Entidade.ObterMensagens());

            if (_processoAutoInfracaoApp.Entidade.EhValido)
            {
                AnexoDecisaoInstancia = null;
                return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAutoInfracaoID, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Julgamento });
            }

            return View("~/Views/Processo/AutoInfracao/Decisao/Decisao.cshtml", ConfigurarViewModelInformarDecisaoInstancia(viewModel));
        }

        [PermissaoAcesso("DecisaoInstancia", _controller)]
        public virtual JsonResult UploadAnexoDecisaoInstancia()
        {
            var arquivos = Request.Files;
            if (arquivos == null || arquivos.Count == 0 || arquivos[0] == null) return Json(new { status = "error" }, JsonRequestBehavior.AllowGet);

            var arquivo = arquivos[0];
            using (var inputStream = arquivo.InputStream)
            {
                using (var ms = new MemoryStream())
                {
                    inputStream.CopyTo(ms);
                    var nomes = arquivo.FileName.Split('\\');
                    AnexoDecisaoInstancia = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = ms.ToArray() };
                }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("DecisaoInstancia", _controller)]
        public JsonResult RemoverAnexoDecisaoInstancia(int id)
        {
            AnexoDecisaoInstancia = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("AlterarSituacaoJulgamento", _controller)]
        public ActionResult CarregarFormModalAlterarSituacaoJulgamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var julgamentoValido = _processoAutoInfracaoApp.ObterParaVisualizar(id)?.ProcessoAIJulgamentoValido;
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_FormModalAlterarSituacaoJulgamento.cshtml", new AlterarSituacaoJulgamentoProcessoAIViewModel
            {
                ProcessoAutoInfracaoID = id,
                SituacaoAtualPenalidadeValorID = julgamentoValido?.SituacaoPenalidadeValorID,
                ProcessoMotivoAtualID = julgamentoValido?.ProcessoMotivoID,
                DescricaoProcessoMotivoAtual = julgamentoValido?.ProcessoMotivoDescricao
            });
        }

        [HttpPost, PermissaoAcesso("AlterarSituacaoJulgamento", _controller)]
        public ActionResult AlterarSituacaoJulgamento(AlterarSituacaoJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.AlterarSituacaoPenalidadeJulgamento(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Julgamento));
        }

        private NovoAnexoViewModel AnexoDecisaoInstancia
        {
            get
            {
                var anx = TempData["AnexoDecisaoInstancia"];
                return anx != null ? (NovoAnexoViewModel)TempData["AnexoDecisaoInstancia"] : null;
            }
            set { TempData["AnexoDecisaoInstancia"] = value; }
        }
        private DecisaoInstanciaProcessoAIViewModel ConfigurarViewModelInformarDecisaoInstancia(DecisaoInstanciaProcessoAIViewModel viewModel)
        {
            viewModel.Usuarios = _usuarioApp.ObterUsuariosCoordenadorDeCamaraOuAdjuntoOuConselheiroLotadosNaAreaSelectList(viewModel.AreaAtualID);

            if (!viewModel.SituacaoPenalidadeValorID.HasValue || !new[] { ESituacaoPenalidadeInformarJulgamentoOuDecisao.Arquivamento, ESituacaoPenalidadeInformarJulgamentoOuDecisao.Nulidade }.Contains(viewModel.SituacaoPenalidadeValorID.Value)) return viewModel;

            viewModel.Motivos = _processoMotivoApp.ObterAtivosPorSituacaoRelatoJulgamento((ESituacaoPenalidadeComSituacaoRelato)viewModel.SituacaoPenalidadeValorID);
            return viewModel;
        }
    }
}