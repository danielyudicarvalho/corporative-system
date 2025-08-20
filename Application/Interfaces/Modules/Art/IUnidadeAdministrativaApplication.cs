using Domain.Logic.ConstantTypes.Art;

namespace Application.Interfaces.Modules.Art
{
    using System.Web.Mvc;
    using Architecture;
    using System.Collections.Generic;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art;
    public interface IUnidadeAdministrativaApplication :IBaseApplication<UnidadeAdministrativa>
    {
        IList<Select2> ObterPorTipoAdministracao(int tipoAdministracaoValorID);
        IList<SelectListItem> ObterPorTipoAdministracaoSelectListItem(ETipoAdministracao tipoAdministracaoValorID);
    }
}
