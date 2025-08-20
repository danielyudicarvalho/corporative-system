namespace Application.Interfaces.Modules.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro;

    public interface IProtocoloApplication : IBaseApplication<Protocolo>
    {
        void ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj);
        void ObterPorNumeroParaApresentarDefesaRecurso(string numeroProtocolo, string cpfCnpj, string captchaSessao, string valorCaptcha);
    }
}