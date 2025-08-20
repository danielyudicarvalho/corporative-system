namespace Domain.Logic.Services.Tarefa
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Tarefa;
    public partial class TarefaService
    {
        public bool PodeAlterarServico(int tarefaID, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(tarefaID);
            if (!tarefa.EhValido) return false;

            tarefa.VerificaSePodeAlterarServico(usuarioLogado);
            return tarefa.EhValido;
        }

        public Tarefa AlterarServico(int tarefaID, int servicoID, UsuarioLogado usuarioLogado)
        {
            var tarefa = ObterPorID(tarefaID);
            if (!tarefa.EhValido) return tarefa;

            tarefa.AlterarServico(servicoRepository.ObterPorID(servicoID), usuarioRepository.ObterPorID(usuarioLogado.UsuarioID), usuarioLogado);
            if (!tarefa.EhValido) return tarefa;

            tarefa.EhValido = _repository.Atualizar(tarefa);
            tarefa.AdicionarMensagem(tarefa.EhValido ? "Serviço alterado com sucesso!" : "Não foi possível alterar o serviço da tarefa!", tarefa.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return tarefa;
        }
    }
}