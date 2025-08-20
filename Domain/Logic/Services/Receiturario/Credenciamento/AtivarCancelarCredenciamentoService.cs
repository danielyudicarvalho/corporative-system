namespace Domain.Logic.Services.Receiturario.Credenciamento
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Receituario.Credenciamento;

    public partial class ReceitaAgroCredenciamentoService
    {
        public ReceitaAgroCredenciamento Cancelar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = ObterPorID(receitaAgroCredenciamentoID);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.VerificaSePodeSerCancelado(usuarioLogado);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.Cancelar(usuarioLogado.UsuarioID);
            receitaAgroCredenciamento.EhValido = _repository.Atualizar(receitaAgroCredenciamento);
            receitaAgroCredenciamento.AdicionarMensagem(receitaAgroCredenciamento.EhValido ? $"Credenciado {receitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome} cancelado com sucesso!" : $"Não foi possível cancelar o credenciado {receitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome}!", receitaAgroCredenciamento.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return receitaAgroCredenciamento;
        }

        public ReceitaAgroCredenciamento Ativar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = ObterPorID(receitaAgroCredenciamentoID);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.VerificaSePodeSerAtivado(usuarioLogado);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.Ativar(usuarioLogado.UsuarioID);
            receitaAgroCredenciamento.EhValido = _repository.Atualizar(receitaAgroCredenciamento);
            receitaAgroCredenciamento.AdicionarMensagem(receitaAgroCredenciamento.EhValido ? $"Credenciado {receitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome} ativado com sucesso!" : $"Não foi possível ativar o credenciado {receitaAgroCredenciamento.UsuarioWbs.Pessoa.Nome}!", receitaAgroCredenciamento.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return receitaAgroCredenciamento;
        }

        private ReceitaAgroCredenciamento ObterPorID(int receitaAgroCredenciamentoID)
        {
            var receitaAgroCredenciamento = _repository.ObterPorID(receitaAgroCredenciamentoID);
            if (receitaAgroCredenciamento != null) return receitaAgroCredenciamento;

            receitaAgroCredenciamento = new ReceitaAgroCredenciamento();
            receitaAgroCredenciamento.AdicionarQuebraDeRegra("Não foi possível obter o credenciado!");
            return receitaAgroCredenciamento;
        }
    }
}