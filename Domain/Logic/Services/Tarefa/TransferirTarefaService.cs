namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    public partial class TarefaService
    {
        public Tarefa Transferir(int tarefaID, int areaID,int servicoID, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(tarefaID);

            if (!tarefa.EhValido) return tarefa;

            tarefa.Transferir(areaID,servicoID, usuarioLogado);

            if (!tarefa.EhValido) return tarefa;

            if (_repository.Atualizar(tarefa))
                tarefa.AdicionarMensagem("Ocorrência transferida com sucesso.", ETipoMensagem.SUCESSO);
            else
                tarefa.AdicionarQuebraDeRegra("Não foi possível transferir a ocorrência.");

            return tarefa;
        }
    }
}