namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using ConstantTypes;
    using System.Linq;
    using static System.DateTime;

    public partial class RecuperacaoCredito
    {
        public void SalvarDadosPasso2TermoConfissao(int usuarioID)
        {
            VerificaSePodeSalvarDadosPasso2OuPasso2TermoConfissao();
            if (!EhValido) return;

            EstadoValidoSalvarDadosPasso2TermoConfissao();
            if (!EhValido) return;

            CalcularValorTotalJurosTermoComValorDevidoPorTermoConfissao();
            AtribuirProximoPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento, usuarioID);
        }

        public void PreencherCamposTermoConfissao(RecuperacaoCredito recuperacaoCreditoTela, int usuarioID)
        {
            NumeroTermo = recuperacaoCreditoTela.NumeroTermo;
            ValorTermoCelebrado = recuperacaoCreditoTela.ValorTermoCelebrado;
            DataCelebracaoTermo = recuperacaoCreditoTela.DataCelebracaoTermo;
            QuantidadeTotalParcelasTermo = recuperacaoCreditoTela.QuantidadeTotalParcelasTermo;
            QuantidadeTotalParcelasPagasTermo = recuperacaoCreditoTela.QuantidadeTotalParcelasPagasTermo;
            ValorParcelaTermo = recuperacaoCreditoTela.ValorParcelaTermo;

            foreach (var recuperacaoCreditoParcelaTermo in recuperacaoCreditoTela.ParcelasTermoConfissao)
            {
                recuperacaoCreditoParcelaTermo.ConfigurarCamposInsercao(usuarioID);
                AdicionarParcelaTermoConfissao(recuperacaoCreditoParcelaTermo);
                if (EhValido) continue;
            }
        }

        private void EstadoValidoSalvarDadosPasso2TermoConfissao()
        {
            if (string.IsNullOrWhiteSpace(NumeroTermo))
                AdicionarQuebraDeRegra("Obrigatório informar o Número do Termo de Confissão!");

            if (!ValorTermoCelebrado.HasValue || ValorTermoCelebrado <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor do Termo Celebrado!");
            else if (CalcularValorDevidoTermoConfissao() > 0 && ValorTermoCelebrado < CalcularValorDevidoTermoConfissao())
            {
                var valorStrMensagem = TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Dívida_Ativa ? "a soma dos processos informados" : "o Valor Devido";
                AdicionarQuebraDeRegra($"O Valor do Termo Celebrado não pode ser menor que {valorStrMensagem}!");
            }

            if (!DataCelebracaoTermo.HasValue || DataCelebracaoTermo == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Celebração do Termo de Confissão!");
            else if (DataCelebracaoTermo.Value.Date > Today)
                AdicionarQuebraDeRegra($"A Data de Celebração do Termo de Confissão não pode ser maior que {Calendario.DataLimiteDebito.ToShortDateString()}!");

            if (!QuantidadeTotalParcelasTermo.HasValue || QuantidadeTotalParcelasTermo <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Quantidade Total de Parcelas do Termo de Confissão!");

            if (!QuantidadeTotalParcelasPagasTermo.HasValue || QuantidadeTotalParcelasPagasTermo <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Quantidade Total de Parcelas Pagas do Termo de Confissão!");
            else if (QuantidadeTotalParcelasTermo > 0 && QuantidadeTotalParcelasPagasTermo >= QuantidadeTotalParcelasTermo)
                AdicionarQuebraDeRegra("A Quantidade Total de Parcelas Pagas deve ser menor que a Quantidade Total de Parcelas do Termo de Confissão!");

            if (!ValorParcelaTermo.HasValue || ValorParcelaTermo <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor da Parcela do Termo de Confissão!");
            else
            {
                if (!(ValorTermoCelebrado > 0) || !(QuantidadeTotalParcelasTermo > 0)) return;

                if (decimal.Round(ValorParcelaTermo.Value) < decimal.Round(ValorTermoCelebrado.Value / QuantidadeTotalParcelasTermo.Value))
                    AdicionarQuebraDeRegra("O Valor da Parcela do Termo de Confissão não pode ser inferior ao Valor do Termo Celebrado dividido pela Quantidade Total de Parcelas!");

                if (decimal.Round(ValorTermoCelebrado ?? 0) != decimal.Round((ValorParcelaTermo ?? 0) * (QuantidadeTotalParcelasTermo ?? 0)))
                    AdicionarQuebraDeRegra("O Valor da Parcela multiplicado pela Quantidade Total de Parcelas deve corresponder ao Valor do Termo Celebrado!");
            }

            if (!ParcelasTermoConfissaoAtivas.Any())
                AdicionarQuebraDeRegra("Obrigatório informar as parcelas do Termo de Confissão!");
        }
        private void CalcularValorTotalJurosTermoComValorDevidoPorTermoConfissao()
        {
            ValorDevido = decimal.Round((ValorParcelaTermo.Value * ParcelasTermoConfissaoAtivas.Count()) + ParcelasTermoConfissaoAtivas.Sum(p => p.ValorINPC), 2);
            ValorTotalJuros = decimal.Round(ParcelasTermoConfissaoAtivas.Sum(p => p.ValorJurosMora), 2);
            ValorTotalJurosTermo = ValorTotalJuros;
        }
        private decimal CalcularValorDevidoTermoConfissao()
        {
            switch (TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    return decimal.Round(ValorDevido ?? 0, 2);
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    return decimal.Round(DividasAtivasValidas.Sum(d => d.ValorTotalDevido), 2);
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    return decimal.Round(Anuidades.Sum(d => d.ValorTotalDevido ?? 0), 2);
            }

            return 0;
        }
    }
}