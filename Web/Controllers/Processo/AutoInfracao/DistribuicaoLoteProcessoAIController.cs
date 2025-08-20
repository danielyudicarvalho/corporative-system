namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Logic.Processo;
    using Application.Logic.Processo.AutoInfracao;
    using Application.Logic.Processo.AutoInfracao.Distribuicao;
    using Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes.Processo;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public partial class DistribuicaoLoteProcessoAIController : BaseController
    {
        private const string controller = "DistribuicaoLoteProcessoAI";
        private readonly ConsultaDistribuicaoLoteProcessoAIApplication _consultaApp;
        private readonly ProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly DistribuirEmLoteProcessoAIApplication _distribuirEmLoteProcessoAiApp;
        private readonly ProcessoAIInstanciaJulgadoraApplication _processoAIInstanciaJulgadoraApp;

        public DistribuicaoLoteProcessoAIController(ConsultaDistribuicaoLoteProcessoAIApplication consultaApp, ProfissionalSistemaApplication profissionalSistemaApp, DistribuirEmLoteProcessoAIApplication distribuirEmLoteProcessoAiApp, ProcessoAIInstanciaJulgadoraApplication processoAiInstanciaJulgadoraApp)
        {
            _consultaApp = consultaApp;
            _profissionalSistemaApp = profissionalSistemaApp;
            _distribuirEmLoteProcessoAiApp = distribuirEmLoteProcessoAiApp;
            _processoAIInstanciaJulgadoraApp = processoAiInstanciaJulgadoraApp;
        }

        [HttpGet, PermissaoAcesso("Distribuir", controller)]
        public ActionResult Distribuir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Processo/AutoInfracao/Distribuir/Lote/Distribuir.cshtml", new DistribuirProcessoAIEmLoteViewModel());
        }

        [HttpPost, PermissaoAcesso("Distribuir", controller)]
        public ActionResult Distribuir(DistribuirProcessoAIEmLoteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _distribuirEmLoteProcessoAiApp.GerarLote(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            if (viewModel.NivelInstanciaValorID.HasValue)
                viewModel.InstanciasJulgadorasSelectList = Mapper.Map<List<SelectListItem>>(_processoAIInstanciaJulgadoraApp.ObterTodasAtivasPorNivelQueUsuarioEstaLotadoNaAreaSelect2(viewModel.NivelInstanciaValorID.Value, UsuarioLogado));
            if (viewModel.ConselheiroPessoaID.HasValue && viewModel.ProcessoAIInstanciaJulgadoraID.HasValue)
                viewModel.ConselheirosSelectList = Mapper.Map<IList<SelectListItem>>(_profissionalSistemaApp.ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadoraSelect2(viewModel.ProcessoAIInstanciaJulgadoraID.Value));
            if (viewModel.AnalistaTecnicoPessoaID.HasValue)
                viewModel.SelectListAnalistas = Mapper.Map<IList<SelectListItem>>(_profissionalSistemaApp.ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadoraSelect2(viewModel.ProcessoAIInstanciaJulgadoraID.Value));

            return View("~/Views/Processo/AutoInfracao/Distribuir/Lote/Distribuir.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Processar", controller)]
        public ActionResult Processar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _distribuirEmLoteProcessoAiApp.ProcessarDistribuicao(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id });
        }

        [PermissaoAcesso("Distribuir", controller)]
        public JsonResult ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadoraSelect2(int instanciaJulgadoraID)
        {
            return Json(_profissionalSistemaApp.ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadoraSelect2(instanciaJulgadoraID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Distribuir", controller)]
        public JsonResult ObterProfissionaisAanlistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadoraSelect2(int instanciaJulgadoraID)
        {
            return Json(_profissionalSistemaApp.ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadoraSelect2(instanciaJulgadoraID), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Distribuir", controller)]
        public JsonResult ObterTodasInstanciasAtivasPorNivelSelect2(ENivelInstanciaProcesso nivelInstancia)
        {
            return Json(_processoAIInstanciaJulgadoraApp.ObterTodasAtivasPorNivelQueUsuarioEstaLotadoNaAreaSelect2(nivelInstancia, UsuarioLogado), JsonRequestBehavior.AllowGet);
        }
    }
}