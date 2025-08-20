namespace Application.Interfaces.Modules.Autenticacao
{
    using System.Collections.Generic;
    using Domain.Logic.Entities;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Autenticacao.Metodo;
    public interface IMetodoApplication : IBaseApplication<Metodo>
    {
        AtribuirAliasMetodoViewModel AtribuirAlias(AtribuirAliasMetodoViewModel viewModel, UsuarioLogado usuarioLogado);
        IList<Select2> ObterPorPerfilID(int perfilID);
    }
}