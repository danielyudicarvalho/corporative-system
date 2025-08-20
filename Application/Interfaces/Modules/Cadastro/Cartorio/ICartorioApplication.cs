namespace Application.Interfaces.Modules.Cadastro.Cartorio
{
    using Architecture;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Application.ViewModel.Cadastro.Cartorio;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    public interface ICartorioApplication : IBaseApplication<Cartorio>
    {
        List<SelectListItem> ObterSelectListAtivos();

        List<Select2> ObterSelect2Ativos();

        CartorioViewModel Inserir(CartorioViewModel viewModel, UsuarioLogado usuarioLogado);

        void Cancelar(int cartorioID, UsuarioLogado usuarioLogado);
    }
}
