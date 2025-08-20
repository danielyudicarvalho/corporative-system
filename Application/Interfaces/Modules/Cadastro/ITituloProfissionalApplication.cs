namespace Application.Interfaces.Modules.Cadastro
{
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    public interface ITituloProfissionalApplication : IBaseApplication<TituloProfissional>
    {
        IList<SelectListItem> ObterAtivosSelectListItens();
        IList<Select2> ObterPorNomeSelec2(string nome);
    }
}
