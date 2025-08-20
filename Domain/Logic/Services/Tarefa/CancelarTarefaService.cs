namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    public partial class TarefaService
    {
        public Tarefa Cancelar(int tarefaID, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(tarefaID);

            if (!tarefa.EhValido) return tarefa;

            tarefa.VerificaSePodeCancelar(usuarioLogado.UsuarioID);

            if (!tarefa.EhValido) return tarefa;

            tarefa.Cancelar(usuarioLogado.UsuarioID);

            if (tarefa.EhValido && _repository.Atualizar(tarefa))
                tarefa.AdicionarMensagem("Tarefa cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
                tarefa.AdicionarQuebraDeRegra("Não foi possível cancelar a tarefa!");

            return tarefa;
        }
    }
}