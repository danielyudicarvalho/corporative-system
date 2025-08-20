namespace Domain.Logic.Services.Tarefa
{
    using ConstantTypes;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    public partial class TarefaService
    {
        public Tarefa Autorizar(int tarefaID, ESituacaoAcaoApontamento situacaoValorAcaoID, string descricao, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(tarefaID);

            if (!tarefa.EhValido) return tarefa;

            tarefa.Autorizar(situacaoValorAcaoID,descricao, usuarioLogado);

            if (!tarefa.EhValido) return tarefa;

            if (_repository.Atualizar(tarefa))
                tarefa.AdicionarMensagem($"Ocorrência {situacaoValorAcaoID.Descricao()} com sucesso!", ETipoMensagem.SUCESSO);
            else
                tarefa.AdicionarQuebraDeRegra($"Não foi possível  {situacaoValorAcaoID.Descricao()} a ocorrência!");

            return tarefa;
        }
    }
}