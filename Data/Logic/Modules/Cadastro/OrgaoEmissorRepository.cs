namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    public class OrgaoEmissorRepository : BaseRepositorio<OrgaoEmissor,ECreaContext>, IOrgaoEmissorRepository
    {
    }
}
