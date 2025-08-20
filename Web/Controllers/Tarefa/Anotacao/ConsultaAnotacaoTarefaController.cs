using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Tarefa.Anotacao.Manutencao;
using MVC.Architecture;

namespace MVC.Controllers.Tarefa.Anotacao
{
    public partial class AnotacaoTarefaController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaAnotacaoTarefaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Areas = _areaApp.ObterAreasAtivasVinculadasAoUsuario(UsuarioLogado.PessoaID),
                Usuarios = _usuarioApp.ObterUsuariosQueAnotaramTarefa()
            };

            if (viewModel.Areas.Count == 1)
                viewModel.AreasFilhas = _areaApp.ObterAreasFilhasAtivas(int.Parse(viewModel.Areas.First().Value));

            return View("~/Views/Tarefa/Anotacao/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaPaginacao(ConsultaAnotacaoTarefaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/Tarefa/Anotacao/Manutencao/_ResultadoPesquisa.cshtml", viewModel);
        }

        private void Consulta(ref ConsultaAnotacaoTarefaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            if (viewModel.EstadoValido())
                viewModel = _consultaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }
    }
}