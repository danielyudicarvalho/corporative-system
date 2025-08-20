namespace MVC.Controllers.Reuniao.Votacao
{
    using Application.ViewModel.Reuniao.Votacao;
    using Application.ViewModel.Reuniao.Votacao.ConsultaItemVotacao;
    using Architecture;
    using Hubs.Reuniao;
    using System;
    using System.Web.Mvc;

    public partial class ReuniaoController
    {
        [HttpPost, PermissaoAcesso("IniciarVotacao", controller)]
        public ActionResult IniciarVotacao(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.IniciarVotacao(id, UsuarioLogado);
            if (viewModel.EhValido)
            {
                var hubAcompanharVotacao = new AcompanharVotacaoReuniaoHub();
                hubAcompanharVotacao.iniciarVerificacaoQuorumOuVotacao(viewModel.Codigo);
            }

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_Visualizar.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModel));
        }

        [PermissaoAcesso("Votar", controller)]
        public ActionResult Votar(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaVotar(id, UsuarioLogado);

            if (viewModel.EhValido) return View("~/Views/Reuniao/Votacao/Votar/Votar.cshtml", ConfigurarViewModelVotar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("Votar", controller)]
        public ActionResult Votar(VotarReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _reuniaoApp.Votar(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                var hubAcompanharVotacao = new AcompanharVotacaoReuniaoHub();
                hubAcompanharVotacao.votacaoParticipanteRealizada(viewModel.CodigoParticipante);
                return RedirectToAction("Visualizar", new { id = viewModel.Codigo });
            }

            viewModel = _reuniaoApp.ObterParaVotar(viewModel.Codigo, UsuarioLogado);


            return View("~/Views/Reuniao/Votacao/Votar/Votar.cshtml", ConfigurarViewModelVotar(viewModel));
        }

        [PermissaoAcesso("Votar", controller)]
        public ActionResult VotarPresidente(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaPresidenteVotar(id, UsuarioLogado);

            if (viewModel.EhValido) return View("~/Views/Reuniao/Votacao/Votar/VotarPresidente.cshtml", ConfigurarViewModelVotar(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [HttpPost, PermissaoAcesso("Votar", controller)]
        public ActionResult VotarPresidente(VotarReuniaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _reuniaoApp.VotarPresidente(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                var hubAcompanharVotacao = new AcompanharVotacaoReuniaoHub();
                if (viewModel.VotoValorID.HasValue)
                    hubAcompanharVotacao.votacaoParticipantePresidenteRealizada(viewModel.CodigoParticipante, (int)viewModel.VotoValorID, null);
                else
                    hubAcompanharVotacao.votacaoParticipantePresidenteRealizada(viewModel.CodigoParticipante, null, viewModel.DescricaoOpcaoVotada);

                return RedirectToAction("Visualizar", new { id = viewModel.Codigo });
            }

            viewModel = _reuniaoApp.ObterParaPresidenteVotar(viewModel.Codigo, UsuarioLogado);

            return View("~/Views/Reuniao/Votacao/Votar/VotarPresidente.cshtml", ConfigurarViewModelVotar(viewModel));
        }

        [PermissaoAcesso("ColocarEmVotacao", controller)]
        public ActionResult GerenciarVotacao(Guid id, int? reuniaoVotacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaGerenciarVotacao(id, reuniaoVotacaoID);

            if (viewModel.EhValido && viewModel.ReuniaoVotacaoID > 0)
                return View("~/Views/Reuniao/Votacao/Visualizar/Votacao/Visualizar.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Visualizar", "Reuniao", new { id });
        }


        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarVotacao(Guid id, int reuniaoVotacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaGerenciarVotacao(id, reuniaoVotacaoID);

            if (viewModel.EhValido && viewModel.ReuniaoVotacaoID > 0)
                return View("~/Views/Reuniao/Votacao/Visualizar/Votacao/Visualizar.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModel));

            EmiteMensagem(viewModel.ObterMensagens());

            return RedirectToAction("Visualizar", "Reuniao", new { id });
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ConsultarItensVotacao(ConsultaItemVotacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = consultaReuniaoVotacaoItemApp.ConsultarPaginacao(viewModel, UsuarioLogado);

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));

            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_ItensPaginado.cshtml", viewModel);
        }


        [HttpPost, PermissaoAcesso("ColocarEmVotacao", controller)]
        public ActionResult AdicionarOpcaoVotacao(AdicionarOpcaoVotacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelGerenciar = _reuniaoApp.AdicionarOpcaoVotacao(viewModel, UsuarioLogado);
            if (!viewModelGerenciar.EhValido) return AlertErro(viewModelGerenciar.ObterMensagens());

            EmiteMensagem(viewModelGerenciar.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_Visualizar.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModelGerenciar));
        }

        [HttpPost, PermissaoAcesso("ColocarEmVotacao", controller)]
        public ActionResult CancelarOpcaoVotacao(Guid codigo, int reuniaoVotacaoOpcaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelGerenciar = _reuniaoApp.CancelarOpcaoVotacao(codigo, reuniaoVotacaoOpcaoID, UsuarioLogado);
            if (!viewModelGerenciar.EhValido) return AlertErro(viewModelGerenciar.ObterMensagens());

            EmiteMensagem(viewModelGerenciar.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_Visualizar.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModelGerenciar));
        }

        [HttpGet, PermissaoAcesso("ColocarEmVotacao", controller)]
        public ActionResult RecarregarParticipantes(Guid id, int reuniaoVotacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.ObterParaGerenciarVotacao(id, reuniaoVotacaoID);

            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_Participantes.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModel));
        }

        [HttpGet, PermissaoAcesso("EncerrarVotacao", controller)]
        public ActionResult EncerrarVotacao(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _reuniaoApp.EncerrarVotacao(id, UsuarioLogado);
            if (viewModel.EhValido)
            {
                var hubAcompanharVotacao = new AcompanharVotacaoReuniaoHub();
                hubAcompanharVotacao.votacaoEncerrada(viewModel.Codigo);
            }

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Reuniao/Votacao/Visualizar/Votacao/_Visualizar.cshtml", ConfigurarGerenciarVotacaoViewModel(viewModel));
        }

        [PermissaoAcesso("PainelVerificacaoQuorumVotacao", controller)]
        public ActionResult PainelVerificacaoQuorumVotacao(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Reuniao/Votacao/PainelVerificacaoQuorumVotacao/Painel.cshtml", _reuniaoApp.ObterParaAcompanharVotacao(id));
        }

        [PermissaoAcesso("PainelVerificacaoQuorumVotacao", controller)]
        public ActionResult PainelVotacaoEncerrada(Guid id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Reuniao/Votacao/PainelVerificacaoQuorumVotacao/_VotacaoEncerrada.cshtml", _reuniaoApp.ObterParaAcompanharVotacao(id));
        }

        private GerenciarVotacaoViewModel ConfigurarGerenciarVotacaoViewModel(GerenciarVotacaoViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            return viewModel;
        }
        private VotarReuniaoViewModel ConfigurarViewModelVotar(VotarReuniaoViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAutoInfracao"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Processo"));
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("ProcessoAdministrativo"));
            return viewModel;
        }
    }
}