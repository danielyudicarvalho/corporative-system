namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Entities.Cadastro;
    using Architecture;

    public interface IProtocoloRepository : IBaseRepositorio<Protocolo>
    {
        Protocolo ObterPorNumero(string numeroProtocolo);
    }
}