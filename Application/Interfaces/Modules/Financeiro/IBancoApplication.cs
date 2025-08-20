namespace Application.Interfaces.Modules.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Financeiro;
    using System.Collections.Generic;

    public interface IBancoApplication : IBaseApplication<Banco>
    {
        IEnumerable<Select2> ObterBancosAtivosSelect2Query(Select2Query param);
    }
}