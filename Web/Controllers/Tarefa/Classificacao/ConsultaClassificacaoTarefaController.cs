using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Tarefa.Classificacao.Mnt;
using MVC.Architecture;

namespace MVC.Controllers.Tarefa.Classificacao
{
    [Authorize]
    public partial class ClassificacaoTarefaController
    {

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            
            var viewModel = new ConsultaClassificacaoTarefaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Areas = _areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID),
                Usuarios =  _usuarioApp.ObterUsuariosQueClassificaramTarefa()
            };

            if (viewModel.Areas.Any() && viewModel.Areas.Count == 1)
                viewModel.AreasFilhas = _areaApp.ObterAreasFilhasAtivas(int.Parse(viewModel.Areas.First().Value));

            return View("~/Views/Tarefa/Classificacao/Mnt/Index.cshtml", viewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaClassificacaoTarefaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            EmiteMensagem(viewModel.ObterMensagens(),true);

            return PartialView("~/Views/Tarefa/Classificacao/Mnt/_ResultadoPesquisa.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterAreasFilhas(int areaID)
        {
            return Json(_areaApp.ObterAreasFilhasAtivasSelect2(areaID, UsuarioLogado?.UsuarioID ?? 0), JsonRequestBehavior.AllowGet);
        }

        private void Consulta(ref ConsultaClassificacaoTarefaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            if(viewModel.EstadoValido())
                viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}