namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Comunicado
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Fiscalizacao.Comunicado;
    using Entities.Fiscalizacao.DefesaRecurso;

    public interface IDefesaComunicadoFiscalizacaoService : IBaseService<DefesaComunicadoFiscalizacao>
    {
        void ApresentarDefesa(DefesaRecurso entidade, Protocolo protocolo, string enderecoDaAplicacao);
        DefesaComunicadoFiscalizacao ObterPorID(int defesaRecursoComunicadoFiscalizacaoID);
        bool PodeAnalisarDefesa(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao);
        void AnalisarDefesa(AnalisarDefesaComunicadoFiscalizacao analisarDefesa, string enderecoDaAplicacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}