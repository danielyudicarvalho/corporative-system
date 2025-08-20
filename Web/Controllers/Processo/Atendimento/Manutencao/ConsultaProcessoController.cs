namespace MVC.Controllers.Processo.Atendimento
{
    using Application.ViewModel.Processo.Atendimento.Manutencao;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/Atendimento/Manutencao/Index.cshtml", new ConsultaProcessoAtendimentoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                UsuarioLogado = UsuarioLogado,
                Servicos = _consultaProcessoAtendimentoApp.ObterServicosUtilizados(),
                AreasDiligencia = areaDiligenciaBusiness.ObterTodosUtilizadosEmDiligencias(),
                ConselheirosValidadores = _conselheiroProfissionalSistemaApp.ObterConselheirosQuePossuemRelatosParaValidacao()
            });
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaProcessoPaginacao(ConsultaProcessoAtendimentoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Atendimento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(vm));
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult Select2QueryParticipantesProcesso(Select2Query query)
        {
            var relatores = pessoaAreaBusiness.ObterParticipantesProcesso(query.q).OrderBy(x => x.Nome).ToList().Select(pa => new Select2 { id = pa.PessoaID.ToString(), text = $"{pa.CpfCnpj.FormatarCPF()} - {pa.Nome}" });
            return Json(relatores, JsonRequestBehavior.AllowGet);
        }

        private ConsultaProcessoAtendimentoViewModel Consulta(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            viewModel = _consultaProcessoAtendimentoApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}