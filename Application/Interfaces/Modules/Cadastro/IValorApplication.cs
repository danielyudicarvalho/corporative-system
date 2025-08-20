namespace Application.Interfaces.Modules.Cadastro
{

    using Architecture;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;

    public interface IValorApplication :IBaseApplication<Valor>
    {
        IList<SelectListItem> ObterPorTipo(ETipo tipo);

    }
}
