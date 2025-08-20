namespace Data.Logic.Modules.Autenticacao
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    public class WbsLogAcessoRepository : BaseRepositorio<WbsLogAcesso,ECreaContext>, IWbsLogAcessoRepository
    {
    }
}
