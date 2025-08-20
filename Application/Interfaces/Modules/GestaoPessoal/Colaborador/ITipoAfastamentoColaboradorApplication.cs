namespace Application.Interfaces.Modules.GestaoPessoal.Colaborador
{

    using Application.Interfaces.Architecture;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using System.Collections.Generic;
    using System.Web.Mvc;
    public interface ITipoAfastamentoColaboradorApplication : IBaseApplication<TipoAfastamentoColaborador>
    {
        IList<SelectListItem> ObterAtivos();
    }
}
