namespace Data.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Architecture;
    using Context;
    using Commons.Util;

    public class ProtocoloRepository : BaseRepositorio<Protocolo, ECreaContext>, IProtocoloRepository
    {
        public Protocolo ObterPorNumero(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            return Obter(x => x.NumeroProtocolo == numeroProtocolo);
        }
    }
}