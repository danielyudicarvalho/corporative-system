namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    public partial class TarefaService
    {
        public Tarefa Classificar(TarefaClassificacao classificacao, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(classificacao.TarefaID);
            if (!tarefa.EhValido) return tarefa;

            classificacao = new TarefaClassificacao(classificacao, usuarioLogado.UsuarioID);
            tarefa.AdicionarClassificacao(classificacao);

            if (tarefa.EhValido && _repository.Atualizar(tarefa))
                tarefa.AdicionarMensagem("Tarefa classificada com sucesso!", ETipoMensagem.SUCESSO);
            else
                tarefa.AdicionarQuebraDeRegra("Não foi possível classificar a tarefa!");

            return tarefa;
        }
    }
}