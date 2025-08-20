namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;
    using System.Linq;

    public partial class RecuperacaoCredito
    {
        internal void BaixarParcelaManual(int numeroParcela, int usuarioID)
        {
            VerificaSePodeRealizarBaixaManual(numeroParcela);
            if (!EhValido) return;

            var parcela = ObterParcelaAtivaPorNumero(numeroParcela);
            parcela.BaixarManual(usuarioID);

            if (parcela.ValidarBaixaManual())
            {
                AtualizarTotalDeParcelasPagas();
                AtribuirDataEUsuarioDeAtualizacao(usuarioID);
            }
            else
            {
                AdicionarMensagens(parcela.ObterMensagens());
                EhValido = false;
            }
        }

        internal void VerificaSePodeRealizarBaixaManual(int numeroParcela)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito.ATIVA);
            if (!EhValido) return;

            if (!SituacaoPagamentoValorID.HasValue || !new[] { ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO, ESituacaoPagamentoRecuperacaoCredito.INADIMPLENTE }.Contains(SituacaoPagamentoValorID.Value))
            {
                AdicionarQuebraDeRegra($"A recuperação de crédito não está {ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO.Descricao()} ou {ESituacaoPagamentoRecuperacaoCredito.INADIMPLENTE.Descricao()}");
                return;
            }

            if (ParcelasAtivas.All(x => x.NumeroParcela != numeroParcela))
            {
                AdicionarQuebraDeRegra($"Não existe parcela de nº {numeroParcela}!");
                return;
            }

            if (ExisteParcelamentoEmAtraso)
            {
                AdicionarQuebraDeRegra("Não é permitido realizar Baixa Manual quando o  parcelamento está em atraso!");
                return;
            }

            if (ParcelasAtivas.Any(x => x.NumeroParcela < numeroParcela && !x.ParcelaEstaPaga))
                AdicionarQuebraDeRegra($"Não é permitido realizar Baixa Manual pois existe parcela anterior a {numeroParcela} sem pagamento!");

            if (ParcelasAtivas.Any(x => x.NumeroParcela == numeroParcela && x.DataBaixaManual.HasValue))
            {
                AdicionarQuebraDeRegra($"Já existe baixa manual para a parcela de nº {numeroParcela}!");
                return;
            }

            if (ParcelasAtivas.Any(x => x.NumeroParcela == numeroParcela && x.ParcelaEstaPaga))
                AdicionarQuebraDeRegra($"A parcela de nº {numeroParcela} já foi paga!");

            if (ParcelasAtivas.Any(x => x.NumeroParcela == numeroParcela && !x.BoletoID.HasValue))
                AdicionarQuebraDeRegra($"A parcela de nº {numeroParcela} não possui Boleto Gerado!");
        }
    }
}