namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Architecture;
    using Entities;
    using Entities.Financeiro;
    using System.Collections.Generic;

    public interface IBancoRepository : IBaseRepositorio<Banco>
    {
        List<Banco> ObterBancosAtivosSelect2Query(Select2Query param);
    }
}