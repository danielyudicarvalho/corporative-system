namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Entities.Autenticacao;
    using Entities.RecuperacaoCredito;
    using Commons.Util;
    public partial class RecuperacaoCreditoService
    {
        public RecuperacaoCredito BaixarParcelaManual(int recuperacaoCreditoID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);

            if (recuperacaoCredito.EhValido)
                recuperacaoCredito.BaixarParcelaManual(numeroParcela, usuarioLogado.UsuarioID);

            if(recuperacaoCredito.EhValido && _repository.Atualizar(recuperacaoCredito))
                recuperacaoCredito.AdicionarMensagem($"Parcela nº {numeroParcela} baixada com sucesso!",ETipoMensagem.SUCESSO);
            else
                recuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível realizar a baixa!");

            return recuperacaoCredito;
        }
    }
}