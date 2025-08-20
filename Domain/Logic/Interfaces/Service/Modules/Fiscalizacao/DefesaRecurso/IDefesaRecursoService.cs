namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso
{
    using Entities.Fiscalizacao.DefesaRecurso;
    using Architecture;
    using Entities.Cadastro;
    using Domain.Architecture;
    using Entities.Autenticacao;
    using Entities.Processo.AutoInfracao;

    public interface IDefesaRecursoService : IBaseService<DefesaRecurso>
    {
        bool PodeApresentarDefesa(Protocolo protocolo, string numero);
        DefesaRecurso ApresentarDefesaRecurso(DefesaRecurso defesaRecurso, Protocolo protocolo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        bool ExisteRelatorio(Relatorio relatorio);
        DefesaRecurso ApresentarRecursoProcessoAI(ProcessoAutoInfracao processoAutoInfracao, DefesaRecurso defesaRecurso, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}