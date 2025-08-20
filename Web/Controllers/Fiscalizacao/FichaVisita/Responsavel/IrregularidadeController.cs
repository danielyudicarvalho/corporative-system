namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalIrregularidadeAtividade(int id)
        {
            var tipoPessoa = _atividadeResponsavelFichaVisitaBusiness.Obter(id)?.ResponsavelFichaVisita?.TipoPessoa;

            var viewModel = new IrregularidadeFiscalizadaViewModel
            {
                AtividadeResponsavelFichaVisitaID = id,
                Irregularidades = tipoPessoa.HasValue && tipoPessoa != 0 ? _irregularidadeFiscalizadaBusiness.ObterAtivasPorTipoPessoa(tipoPessoa.Value) : _irregularidadeFiscalizadaBusiness.ObterTodasAtivas()
            };
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalIrregularidadeAtividade.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult CarregarTextoPadraoIrregularidadeAtividade(int atividadeResponsavelFichaVisitaID, int irregularidadeFiscalizadaID)
        {
            return Json(_irregularidadeFiscalizadaBusiness.ObterTextoPadraoPorAtividadeResponsavelFichaVisita(atividadeResponsavelFichaVisitaID, irregularidadeFiscalizadaID), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult IncluirIrregularidadeAtividade(IrregularidadeFiscalizadaViewModel viewModel)
        {
            _atividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _atividadeResponsavelFichaVisitaBusiness.InserirIrregularidade(viewModel);
            EmiteMensagem(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());

            if (!_atividadeResponsavelFichaVisitaBusiness.EhValido) return AlertErro(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());

            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_IrregularidadesAtividade.cshtml", _atividadeResponsavelFichaVisitaBusiness.Entidade);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalExcluirIrregularidadeAtividade(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalExcluirIrregularidadeAtividade.cshtml", _atividadeResponsavelFichaVisitaBusiness.Obter(id));
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult ExcluirIrregularidadeAtividade(IrregularidadeFiscalizadaViewModel vm)
        {
            _atividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _atividadeResponsavelFichaVisitaBusiness.ExcluirIrregularidade(vm.AtividadeResponsavelFichaVisitaID, vm.IrregularidadesFiscalizadaIDExcluir);

            if (!_atividadeResponsavelFichaVisitaBusiness.EhValido) return AlertErro(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_atividadeResponsavelFichaVisitaBusiness.ObterMensagens());
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_IrregularidadesAtividade.cshtml", _atividadeResponsavelFichaVisitaBusiness.Entidade);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalVisualizarIrregularidadeAtividade(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/Responsavel/_ModalVisualizarIrregularidadeAtividade.cshtml", _atividadeResponsavelFichaVisitaBusiness.Obter(id));
        }
    }
}