namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    public partial class TarefaService
    {
        public Tarefa Atribuir(int tarefaID, int usuarioID, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(tarefaID);

            if (!tarefa.EhValido) return tarefa;

            tarefa.Atribuir(usuarioID, usuarioLogado);

            if (!tarefa.EhValido) return tarefa;

            if (_repository.Atualizar(tarefa))
                tarefa.AdicionarMensagem("Ocorrência atribuída com sucesso.", ETipoMensagem.SUCESSO);
            else
                tarefa.AdicionarQuebraDeRegra("Não foi possível atribuir a ocorrência para o usuário.");

            return tarefa;
        }
    }
}