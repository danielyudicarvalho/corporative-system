namespace Domain.Logic.Interfaces.Service.Modules.Autenticacao
{
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    public interface IWbsLogAcessoService : IBaseService<WbsLogAcesso> {
        WbsLogAcesso Inserir(WbsLogAcesso logAcesso);
    }
}
