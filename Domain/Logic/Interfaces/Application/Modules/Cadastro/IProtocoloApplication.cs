namespace Domain.Logic.Interfaces.Application.Modules.Cadastro
{
    using Entities.Cadastro;
    using Architecture;

    public interface IProtocoloApplication : IBaseApplication<Protocolo>
    {
        Protocolo ObterPorNumero(string numeroProtocolo);
    }
}