namespace Application.Interfaces.Modules.Cadastro.Calendario
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.ViewModel.Cadastro.Calendario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Calendario;
    public interface ICalendarioApplication : IBaseApplication<Calendario>
    {
        CalendarioViewModel Inserir(CalendarioViewModel viewModel, UsuarioLogado usuarioLogado);
        CalendarioViewModel ObterParaEditar(int id);
        CalendarioViewModel Editar(CalendarioViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarCalendarioViewModel Cancelar(int id, UsuarioLogado usuarioLogado);
        VisualizarCalendarioViewModel ObterParaVisualizar(int id);
        VisualizarCalendarioViewModel ObterValidoParaAtualizacaoCadastralNaoRespondido(UsuarioLogado usuarioLogado);
        VisualizarCalendarioViewModel ObterValidoPorTipoEPrefil(ETipoCalendario tipo, int perfilID);
        VisualizarCalendarioViewModel ObterValidoPorTipo(ETipoCalendario tipo);
        IList<SelectListItem> ObterValidoPorTipos(ETipoCalendario[] tipos);
    }
}
