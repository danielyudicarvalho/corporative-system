using Domain.Logic.Entities.Anuidade;

namespace Repository.Logic.Modules.Financeiro
{
    using Architecture;
    using Data.Logic.Context;
    using IFinanceiro;

    public class AnuidadeAutomaticaMensagemRepository : RepositorioGenerico<AnuidadeAutomaticaAuditoria, ECreaContext>, IAnuidadeAutomaticaMensagemRepository
    {
    }
}