namespace Domain.Logic.Interfaces.Service.Modules.Tarefa
{
    using ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    using Architecture;
    public interface ITarefaService : IBaseService<Tarefa>
    {
        Tarefa ObterParaVisualizarPeloInteressado(int tarefaID, UsuarioLogado usuarioLogado);
        Tarefa Inserir(Tarefa tarefa, string nomeBanco, UsuarioLogado usuarioLogado);
        Tarefa Classificar(TarefaClassificacao classificacao, UsuarioLogado usuarioLogado);
        Tarefa Anotar(TarefaAnotacao anotacao, UsuarioLogado usuarioLogado);
        Tarefa Autorizar(int tarefaID, ESituacaoAcaoApontamento situacaoValorAcaoID, string descricao, UsuarioLogado usuarioLogado);
        Tarefa Cancelar(int tarefaID, UsuarioLogado usuarioLogado);
        Tarefa Atribuir(int tarefaID, int usuarioID, UsuarioLogado usuarioLogado);
        Tarefa Transferir(int tarefaID, int areaID, int servicoID, UsuarioLogado usuarioLogado);
        Tarefa Inteirar(Apontamento apontamento, string nomeBanco, UsuarioLogado usuarioLogado);
        Tarefa AlterarServico(int tarefaID, int servicoID, UsuarioLogado usuarioLogado);
        bool PodeAlterarServico(int tarefaID, UsuarioLogado usuarioLogado);
       
    }
}