namespace Domain.Logic.Services.Receiturario
{
    using Entities.Autenticacao;
    using Entities.Receituario;
    public partial class ReceitaAgronomicaService
    {
        public ReceitaAgronomica Finalizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            var receita = ObterParaEmissao(receitaAgronomicaID, usuarioLogado);
            if (!receita.EhValido) return receita;

            receita.Finalizar(repository.ObterMaiorNumeroReceitaAtivaDoAno(usuarioLogado.PessoaID), usuarioLogado.UsuarioID);
            if (!receita.EhValido) return receita;

            if (repository.Atualizar(receita))
                receita.AdicionarMensagemDeSucesso($"Receita nº {receita.NumeroReceita} finalizada com sucesso!");
            else
                receita.AdicionarQuebraDeRegra("Não foi possível finalizar a receita!");

            return receita;
        }

        public ReceitaAgronomica Excluir(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            var receita = ObterPorID(receitaAgronomicaID);

            if (!receita.EhValido) return receita;

            receita.Excluir(usuarioLogado.PessoaID);

            if (!receita.EhValido) return receita;

            if (repository.Atualizar(receita))
                receita.AdicionarMensagemDeSucesso("Receita excluída com sucesso!");
            else
                receita.AdicionarQuebraDeRegra("Não foi possível excluir a receita!");

            return receita;
        }

        public ReceitaAgronomica ObterParaEmissao(int receitaAgronomicaID, UsuarioLogado usuarioLogado)
        {
            var receita = ObterPorID(receitaAgronomicaID);

            if (!receita.EhValido) return receita;

            receita.VerificaSePermiteEmissao(usuarioLogado.PessoaID);

            return receita;
        }

        private ReceitaAgronomica ObterPorID(int receitaAgronomicaID)
        {
            var receita = repository.ObterPorID(receitaAgronomicaID);

            if (receita != null) return receita;

            receita = new ReceitaAgronomica();
            receita.AdicionarQuebraDeRegra("Receita não encontrada!");

            return receita;
        }
    }
}