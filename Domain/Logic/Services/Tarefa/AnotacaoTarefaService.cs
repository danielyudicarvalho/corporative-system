namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    public partial class TarefaService
    {
        public Tarefa Anotar(TarefaAnotacao anotacao, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(anotacao.TarefaID);
            if (!tarefa.EhValido) return tarefa;

            anotacao = new TarefaAnotacao(anotacao, usuarioLogado.UsuarioID);
            tarefa.AdicionarAnotacao(anotacao);

            if (tarefa.EhValido && _repository.Atualizar(tarefa))
                tarefa.AdicionarMensagem("Tarefa anotada com sucesso!", ETipoMensagem.SUCESSO);
            else
                tarefa.AdicionarQuebraDeRegra("Não foi possível anotar a tarefa!");

            return tarefa;
        }
    }
}