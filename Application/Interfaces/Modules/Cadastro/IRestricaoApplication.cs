namespace Application.Interfaces.Modules.Cadastro
{
    using Application.ViewModel.Cadastro.Restricao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;

    public interface IRestricaoApplication : IBaseApplication<Domain.Logic.Entities.Cadastro.Restricao>
    {
        VisualizarRestricaoViewModel ObterPorID(int id);
        RestricaoViewModel Inserir(RestricaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        RestricaoViewModel ObterParaEditar(int id);
        RestricaoViewModel Editar(RestricaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        FinalizarRestricaoViewModel Finalizar(FinalizarRestricaoViewModel viewModel, UsuarioLogado usuarioLogado);
        RestricaoViewModel Cancelar(int restricaoID, UsuarioLogado usuarioLogado);
        IList<SelectListItem> ObterAtivasSelectList();
    }
}
