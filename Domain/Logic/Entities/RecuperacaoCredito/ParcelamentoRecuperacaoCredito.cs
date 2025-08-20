namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Financeiro;
    using Financeiro.Boleto;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class RecuperacaoCredito
    {
        public const int PorcetagemDescontoJurosMoraCotaUnica = 90;
        public const int PorcetagemDescontoJurosMoraEmAte6X = 60;
        public const int PorcetagemDescontoJurosMoraEmAte12X = 40;
        public const int PorcetagemDescontoJurosMoraEmAte24X = 30;
        public const int QuantidadeDeDiasVencimentoParcela = 30;

        public void SalvarDadosPasso3(Titulo titulo, int usuarioID)
        {
            VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento);
            if (!EhValido) return;

            CriarParcelamento(titulo, usuarioID);
            if (!EhValido) return;

            Titulo = titulo;
            TotalParcelas = titulo.TotalParcelas;
            AtribuirPorcentagemDescontoJuros(titulo.TotalParcelas);
            ValorTotalDevido = (ValorDevido ?? 0) + (ValorTotalJuros ?? 0);
            ValorTotalDevidoComDesconto = (ValorDevido ?? 0) + (ValorTotalJurosComDesconto ?? 0);
            AtribuirProximoPasso(EPassoRecuperacaoCredito.Passo_4________Assinatura, usuarioID);
        }

        public int ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(int quantidadeParcela)
        {
            if (quantidadeParcela == 1)
                return PorcetagemDescontoJurosMoraCotaUnica;

            if (quantidadeParcela <= 6)
                return PorcetagemDescontoJurosMoraEmAte6X;

            return quantidadeParcela <= 12 ? PorcetagemDescontoJurosMoraEmAte12X : PorcetagemDescontoJurosMoraEmAte24X;
        }

        internal decimal ObterValorParaGeracaoDeTituloFinanceiro()
        {
            switch (TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    return decimal.Round(AnuidadesAtivas.Sum(a => a.ValorTotalDevido ?? 0), 2);
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    return decimal.Round(ValorTermoCelebrado.HasValue ? (ValorDevido ?? 0) + (ValorTotalJuros ?? 0) : DividasAtivasValidas.Sum(d => d.ValorTotalDevido), 2);
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    return decimal.Round((ValorDevido ?? 0) + (ValorTotalJuros ?? 0), 2);
            }

            return 0;
        }

        internal void EstadoValidoGerarTituloFinanceiro()
        {
            if (!TotalParcelas.HasValue || TotalParcelas <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Quantidade de Parcelas!");
            else if (TotalParcelas > Calendario.QuantidadeMaximaParcelas)
                AdicionarQuebraDeRegra($"A Quantidade de Parcelas não pode ser maior que {Calendario.QuantidadeMaximaParcelas}!");

            if (!DataVencimentoPrimeiraParcela.HasValue || DataVencimentoPrimeiraParcela == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a Data de Vencimento da Primeira Parcela!");
            else if (DataVencimentoPrimeiraParcela.Value.Date == Today)
                AdicionarQuebraDeRegra($"A Data de Vencimento da Primeira Parcela não pode ser o dia atual!");
            else if (DataVencimentoPrimeiraParcela.Value.Date < Today)
                AdicionarQuebraDeRegra($"A Data de Vencimento da Primeira Parcela não pode ser menor que {Today.ToShortDateString()}!");
            else if (DataVencimentoPrimeiraParcela.Value.Date > Today.AddMonths(1))
                AdicionarQuebraDeRegra($"A Data de Vencimento da Primeira Parcela não pode ser maior que {Today.AddMonths(1).ToShortDateString()}!");
        }

        internal void VerificaSeValorDasParcelasDoTituloEstaoValidas(Titulo titulo)
        {
            var valorMinimo = Pessoa.ObterTipoPessoa() == ETipoPessoa.FÍSICA ? RecuperacaoCreditoParcela.ValorMinimoParcelaPF : RecuperacaoCreditoParcela.ValorMinimoParcelaPJ;
            if (titulo.TotalParcelas == 1 || titulo.GuiasAtivas.GroupBy(g => g.NumeroParcela).All(g => g.Sum(guia => guia.Valor - (guia.ValorDesconto ?? 0)) >= valorMinimo)) return;

            AdicionarQuebraDeRegra($"O valor das parcelas não podem ser menor que {valorMinimo:C}!");
        }

        public DateTime ObterMenorDataDeValidadeDaParcelaSemPagamento()
        {
            return ParcelasAtivas.Where(p => !p.DataPagamento.HasValue || p.SituacaoBaixaValorID == ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL).Select(p => p.DataValidadeBaixaManual ?? p.DataVencimento).DefaultIfEmpty(MinValue).Min();
        }

        public void VerificaSePodeGerarBoletoPorParcela(int numeroParcela)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito.ATIVA);
            if (!EhValido) return;

            var parcela = ObterParcelaAtivaPorNumero(numeroParcela);
            if (parcela == null)
            {
                AdicionarQuebraDeRegra($"Não foi encontrada parcela ativa com o número {numeroParcela}!");
                return;
            }

            parcela.VerificaSePodeGerarBoleto();
            if (parcela.EhValido) return;

            EhValido = false;
            AdicionarMensagens(parcela.ObterMensagens());
        }

        public void ValidarPasso3()
        {
            if (!TituloID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o título!");
            else if (ParcelasAtivas.Count() != Titulo.TotalParcelas)
                AdicionarQuebraDeRegra("O total de parcelas deve corresponder ao total de parcelas do título!");

            if (!ParcelasAtivas.Any())
                AdicionarQuebraDeRegra("Obrigatório informar o parcelamento!");

            if (!PorcentagemDescontoJuros.HasValue && ValorTotalJuros > 0)
                AdicionarQuebraDeRegra("Obrigatório informar a porcentagem de desconto dos juros!");
        }

        public void AtribuirBoletoBoletoPorParcela(int numeroParcela, Boleto boleto, int usuarioID)
        {
            VerificaSePodeGerarBoletoPorParcela(numeroParcela);
            if (!EhValido) return;

            ParcelasAtivas.First(p => p.NumeroParcela == numeroParcela).AtribuirBoleto(boleto, usuarioID);
            if (ParcelasAtivas.First(p => p.NumeroParcela == numeroParcela).EhValido) return;

            EhValido = false;
            AdicionarMensagens(ParcelasAtivas.First(p => p.NumeroParcela == numeroParcela).ObterMensagens());
        }

        private void AtribuirPorcentagemDescontoJuros(int quantidadeParcela)
        {
            if (TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade || !ValorTotalJuros.HasValue || ValorTotalJuros <= 0) return;

            PorcentagemDescontoJuros = ObterPorcetagemDescontoJurosMoraPorQuantidadeDeParcelas(quantidadeParcela);
            ValorTotalJurosComDesconto = decimal.Round((ValorTotalJuros ?? 0) - ((ValorTotalJuros ?? 0) / 100 * (PorcentagemDescontoJuros ?? 0)), 2);
        }
        private void CriarParcelamento(Titulo titulo, int usuarioID)
        {
            foreach (var guiaAgrupada in titulo.GuiasAtivas.GroupBy(g => g.NumeroParcela))
            {
                var parcela = new RecuperacaoCreditoParcela(guiaAgrupada.ToList(), guiaAgrupada.Key, ETipoRecuperacaoCreditoParcela.Termo_Confissão, usuarioID);

                parcela.EstadoValido(Pessoa.ObterTipoPessoa(), titulo.TotalParcelas);
                if (parcela.EhValido)
                {
                    Parcelas.Add(parcela);
                    continue;
                }

                EhValido = false;
                AdicionarMensagens(parcela.ObterMensagens());
            }
        }
    }
}