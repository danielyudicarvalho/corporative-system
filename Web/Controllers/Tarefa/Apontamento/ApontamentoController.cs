namespace MVC.Controllers.Tarefa.Apontamento
{
    using Architecture;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Tarefa;
    using Application.Interfaces.Modules.Tarefa.Manutencao;
    using Application.ViewModel.Tarefa.Apontamento;
    using Business.Logic.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using static System.DateTime;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;

    [Authorize]
    public partial class ApontamentoController : BaseController
    {
        private const string Controller = "Apontamento";
        private readonly IConsultaApontamentoApplication consultaApontamentoApp;
        private readonly IAreaApplication areaApp;
        private readonly ITarefaApplication tarefaApp;
        private readonly IUsuarioApplication usuarioApp;

        public ApontamentoController(IConsultaApontamentoApplication consultaApontamentoApp, IAreaApplication areaApp, ITarefaApplication tarefaApp, IUsuarioApplication usuarioApp)
        {
            this.consultaApontamentoApp = consultaApontamentoApp;
            this.areaApp = areaApp;
            this.tarefaApp = tarefaApp;
            this.usuarioApp = usuarioApp;
        }

        [HttpGet, PermissaoAcesso("Interagir", Controller)]
        public ActionResult Interagir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = tarefaApp.ObterParaInteragir(id, UsuarioLogado);

            if (viewModel.EhValido)
            {
                viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina("Tarefa");
                viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ClassificacaoTarefa"));

                return View("~/Views/Tarefa/Apontamento/Interagir.cshtml", viewModel);
            }

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Interagir", Controller)]
        public ActionResult PrepararAtribuir(int areaID, int tarefaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Tarefa/Apontamento/_AtribuirModal.cshtml", new AtribuirApontamentoViewModel { Usuarios = usuarioApp.ObterUsuariosLotadosNaAreaSelectList(areaID), TarefaID = tarefaID });
        }

        [HttpPost, PermissaoAcesso("Interagir", Controller)]
        public ActionResult Atribuir(AtribuirApontamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = tarefaApp.Atribuir(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido || viewModel.UsuarioID == UsuarioLogado.UsuarioID)
                return RedirectToAction("Interagir", new {id = viewModel.TarefaID});

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Interagir", Controller)]
        public ActionResult PrepararTransferencia(int tarefaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Tarefa/Apontamento/_TransferirModal.cshtml", new TransferirApontamentoViewModel { Areas = new AreaBusiness().ObterTodasAtivas(), TarefaID = tarefaID });
        }

        [HttpPost, PermissaoAcesso("Interagir", Controller)]
        public ActionResult Transferir(TransferirApontamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = tarefaApp.Transferir(viewModel, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            UsuarioLogado.TempoNotificacao = AtualizarTempoNotificacao();
            return null;
        }

        [PermissaoAcesso("Interagir", Controller)]
        public ActionResult PrepararAutorizacao(int tarefaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Tarefa/Apontamento/_AutorizacaoModal.cshtml", new AutorizacaoApontamentoViewModel { TarefaID = tarefaID });
        }

        [HttpPost, PermissaoAcesso("Interagir", Controller)]
        public ActionResult Autorizar(AutorizacaoApontamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            tarefaApp.Autorizar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            UsuarioLogado.TempoNotificacao = AtualizarTempoNotificacao();
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Interagir", Controller)]
        public ActionResult PrepararIteracao(int tarefaID, int prioridadeID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Anexos = null;
            var viewModel = new IterarApontamentoViewModel { PrioridadeValorID = (EPrioridade)prioridadeID, TarefaID = tarefaID };
            return PartialView("~/Views/Tarefa/Apontamento/_IterarModal.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Interagir", Controller)]
        public ActionResult Iterar(IterarApontamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexos = Anexos;

            viewModel = tarefaApp.Inteirar(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());          

            return Json(new { id = viewModel.EncerrouTarefa ? 0 : viewModel.TarefaID }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Interagir", Controller)]
        public virtual JsonResult Upload()
        {
            var arquivos = Request.Files;
            var anxs = Anexos;

            if (arquivos != null && arquivos.Count > 0)
            {
                for (var i = 0; i < arquivos.Count; i++)
                {
                    var arquivo = arquivos[i];
                    if (arquivo == null) continue;

                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }

                        var nomes = arquivo.FileName.Split('\\');
                        anxs.Add(new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
                    }
                }
            }
            Anexos = anxs;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Interagir", Controller)]
        public JsonResult RemoverAnexos()
        {
            Anexos = null;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Interagir", Controller)]
        public ActionResult CarregarModalAlterarServico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Tarefa/Apontamento/_AlterarServicoModal.cshtml", tarefaApp.ObterParaAlterarServico(id, UsuarioLogado));
        }

        [HttpPost, PermissaoAcesso("Interagir", Controller)]
        public ActionResult AlterarServicoTarefa(AlterarServicoTarefaApontamentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var apontamentoViewModel = tarefaApp.AlterarServico(viewModel, UsuarioLogado);

            if (!apontamentoViewModel.EhValido) return AlertErro(apontamentoViewModel.ObterMensagens());

            EmiteMensagem(apontamentoViewModel.ObterMensagens());

            return Json(new { id = viewModel.TarefaID }, JsonRequestBehavior.AllowGet);
        }

        private List<NovoAnexoViewModel> Anexos
        {
            get
            {
                var anx = TempData["AnexoApontamento"];
                return (List<NovoAnexoViewModel>)(anx != null ? TempData["AnexoApontamento"] : new List<NovoAnexoViewModel>());
            }
            set { TempData["AnexoApontamento"] = value; }
        }
        private TimeSpan AtualizarTempoNotificacao()
        {
            return new TimeSpan(Now.Hour, Now.Minute - 1, Now.Second);
        }
    }
}