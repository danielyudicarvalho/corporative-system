namespace Domain.Logic.Interfaces.Service.Modules.Cadastro
{
    using Entities.Cadastro;
    using Architecture;
    using ConstantTypes;

    public interface IProtocoloService : IBaseService<Protocolo>
    {
        Protocolo GerarProtocolo(ETipoProtocolo tipo);
        Protocolo GerarProtocolo(ETipoProtocolo tipo, long protocoloPaiID);
        Protocolo ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj);
        Protocolo ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj, string captchaSessao, string valorCaptcha);
    }
}