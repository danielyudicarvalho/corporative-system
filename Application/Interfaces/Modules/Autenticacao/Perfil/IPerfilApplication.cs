namespace Application.Interfaces.Modules.Autenticacao.Perfil
{
    using System.Collections.Generic;
    using Application.ViewModel.Autenticacao.Perfil;
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    public interface IPerfilApplication : IBaseApplication<Perfil>
    {
        IList<Select2> ObterAtivos();
        IList<ResultadoConsultaPerfilViewModel> ObterTodosAtivos();
        PerfilViewModel ObterPorID(int id);
        PerfilViewModel Inserir(PerfilViewModel viewModel, UsuarioLogado usuarioLogado);
        PerfilViewModel Editar(PerfilViewModel viewModel, UsuarioLogado usuarioLogado);
        PerfilViewModel Cancelar(int id, UsuarioLogado usuarioLogado);
        AssociarPerfilMetodoViewModel ObterParaAssociarMetodos(int perfilID);

    }
}
