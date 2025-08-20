namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DividaAtivaTermoConfissao
    {
        public bool PodeGerarBoletoUnico()
        {
            return SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.ATIVO
                 && ObterParcelasAtivasSemPagamento().Count() > 1;
        }

        internal void VerificaSePodeGerarBoletoIndependenteDaParcelaAnterior(int numeroParcela)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO);

            var parcela = ObterValidandoParcelaAtivaPorNumero(numeroParcela);

            if (!EhValido) return;

            parcela.VerificaSePodeGerarBoleto();

            if (!parcela.EhValido)
            {
                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return;
            }
        }

        internal void VerificaSePodeGerarBoleto(int numeroParcela)
        {
            VerificaSePodeGerarBoletoIndependenteDaParcelaAnterior(numeroParcela);
            VerificaSeParcelaAnteriorEstaPaga(numeroParcela);
        }

        private void VerificaSeParcelaAnteriorEstaPaga(int numeroParcela)
        {
            var parcela = ObterValidandoParcelaAtivaPorNumero(numeroParcela);

            if (!EhValido) return;

            if (numeroParcela == 1 || ParcelaEstaPaga(parcela.ObtemParcelaAnterior())) return;

            AdicionarQuebraDeRegra($"Não é permitido gerar o boleto da parcela {numeroParcela} pois a parcela {parcela.ObtemParcelaAnterior()} ainda não foi paga!");
        }


        public void InformarBoletoParaParcela(Boleto boleto, int usuarioID)
        {
            VerificaSePodeGerarBoletoIndependenteDaParcelaAnterior(boleto.ObterNumeroDaParcela());

            if (!EhValido) return;

            var parcela = ObterParcelaAtivaPorNumero(boleto.ObterNumeroDaParcela());

            parcela.InformarBoleto(boleto, usuarioID);

            if (parcela.EhValido) return;

            AdicionarQuebrasDeRegra(parcela.ObterMensagens());
        }


        internal void VerificaSePodeGerarBoletoUnificado(int numeroParcela)
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO);

            var parcelas = ObterParcelasAtivasSemPagamentoMenorIgual(numeroParcela);

            if (!parcelas.Any())
            {
                AdicionarQuebraDeRegra($"Não foram encontradas parcelas em aberto menor ou igual a parcela nº {numeroParcela}!");
                return;
            }

            foreach (var parcela in parcelas)
            {
                parcela.VerificaSePodeGearBoletoUnificado();

                if (parcela.EhValido) continue;

                AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                return;
            }
        }

        internal void InformarMemoriasDeCalculoEBoletoUnificado(List<DividaAtivaMemoriaCalculo> memoriasCalculo, int maiorParcela, Boleto boleto, int usuarioID)
        {
            VerificaSePodeGerarBoletoUnificado(maiorParcela);

            if (!EhValido) return;

            foreach (var memorioa in memoriasCalculo)
            {
                PagamentosAtivos.First().InformarMemoriaCalculo2Via(memorioa, boleto, usuarioID);
                if (!PagamentosAtivos.First().EhValido)
                {
                    AdicionarQuebrasDeRegra(PagamentosAtivos.First().ObterMensagens());
                    return;
                }
            }

            foreach (var parcela in ObterParcelasAtivasSemPagamentoMenorIgual(maiorParcela))
            {
                parcela.SubstituirPorBoletoUnico(boleto, usuarioID);

                if (!parcela.EhValido)
                {
                    AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                    return;
                }

            }
        }
    }
}