using System.Collections.Generic;
using System.Web.Mvc;
using Application.Interfaces.Architecture;
using Application.ViewModel.Cadastro.Judicial;
using Domain.Logic.Entities;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.Judicial;

namespace Application.Interfaces.Modules.Cadastro.Judicial
{
    public interface IOrgaoJulgadorApplication : IBaseApplication<OrgaoJulgador>
    {
        List<SelectListItem> ObterSelectListAtivos();

        List<Select2> ObterSelect2Ativos();

        OrgaoJulgadorViewModel Inserir(OrgaoJulgadorViewModel viewModel, UsuarioLogado usuarioLogado);

        void Cancelar(int orgaoJulgadorID, UsuarioLogado usuarioLogado);


        
    }
}
