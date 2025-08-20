namespace Domain.Logic.Services.RecuperacaoCredito.Passo2
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;

    public partial class DividaRecuperacaoCreditoService
    {
        public RecuperacaoCredito AdicionarDividaAtiva(RecuperacaoCreditoDividaAtiva recuperacaoCreditoDividaAtiva, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoDividaAtiva.RecuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito = VerificaSeExisteRecuperacaoCreditoComDividaAtivaValidaPorNumeroProcesso(recuperacaoCredito, recuperacaoCreditoDividaAtiva.NumeroProcesso);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.AdicionarDividaAtiva(recuperacaoCreditoDividaAtiva, usuarioLogado.UsuarioID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
            recuperacaoCredito.AdicionarMensagem(recuperacaoCredito.EhValido ? "Dívida Ativa adicionada com sucesso!" : "Não foi possível adicionar a Dívida Ativa!", recuperacaoCredito.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return recuperacaoCredito;
        }

        public RecuperacaoCredito ExcluirDividaAtiva(int recuperacaoCreditoID, int recuperacaoCreditoDividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.ExcluirDividaAtiva(recuperacaoCreditoDividaAtivaID, usuarioLogado.UsuarioID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
            recuperacaoCredito.AdicionarMensagem(recuperacaoCredito.EhValido ? "Dívida Ativa excluída com sucesso!" : "Não foi possível excluir a Dívida Ativa!", recuperacaoCredito.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return recuperacaoCredito;
        }

        private RecuperacaoCredito VerificaSeExisteRecuperacaoCreditoComDividaAtivaValidaPorNumeroProcesso(RecuperacaoCredito recuperacaoCredito, string numeroProcesso)
        {
            if (!_repository.ExisteRecuperacaoCreditoComDividaAtivaValidaPorNumeroProcesso(recuperacaoCredito.RecuperacaoCreditoID, numeroProcesso)) return recuperacaoCredito;

            recuperacaoCredito.AdicionarQuebraDeRegra($"A Dívida Ativa Nº {numeroProcesso} já foi utilizada por outra Recuperação de Crédito!");
            return recuperacaoCredito;
        }
    }
}