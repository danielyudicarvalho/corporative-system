namespace Application.Interfaces.Modules.Fiscalizacao.Comunicado
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;

    public interface IDefesaComunicadoFiscalizacaoApplication : IBaseApplication<DefesaComunicadoFiscalizacao>
    {
        void ObterPorID(int id);
        bool PodeAnalisarDefesa(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao);
        void AnalisarDefesa(AnalisarDefesaComunicadoFiscalizacao analisarDefesa, string enderecoDaAplicacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}