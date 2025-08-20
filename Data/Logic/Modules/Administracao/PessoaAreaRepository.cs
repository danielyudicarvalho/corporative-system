namespace Data.Logic.Modules.Administracao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;

    public class PessoaAreaRepository : BaseRepositorio<PessoaArea, ECreaContext>, IPessoaAreaRepository
    {
    }
}