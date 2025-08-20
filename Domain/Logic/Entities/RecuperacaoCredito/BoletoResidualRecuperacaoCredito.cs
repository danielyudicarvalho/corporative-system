namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using System;
    using Commons.Util;
    using ConstantTypes;
    using Financeiro;
    using Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class RecuperacaoCredito
    {
        internal Boleto ObterBoletoResidual()
        {
            return ParcelasAtivas.First(p => p.TipoParcelaValorID == ETipoRecuperacaoCreditoParcela.Boleto_Residual)?.Boleto;
        }
        public bool PodeGerarBoletoResidual()
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeGerarBoletoResidual();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public bool PodeGerar2ViaBoletoResidual()
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeGerarSegundaViaBoletoResidual();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void VerificaSePodeGerarBoletoResidual()
        {
            VerificaSeEstaAtivaComParcelaVencidaSemPagamento();

            if (PossuiBoletoResidualGerado())
                AdicionarQuebraDeRegra("A recuperação de crédito já possui boleto residual gerado!");
        }

        public void VerificaSePodeGerarSegundaViaBoletoResidual()
        {
            VerificaSeEstaAtivaComParcelaVencidaSemPagamento();

            if (!PossuiBoletoResidualGerado())
            {
                AdicionarQuebraDeRegra("A recuperação de crédito não possui boleto residual gerado!");
                return;
            }

            if (!ObterBoletoResidual().EstaVencido())
                AdicionarQuebraDeRegra("O boleto residual não está vencido!");
        }

        public void SubstituirGuiasGerandoNovasGuiasParaGeracaoDeBoletoResidual(int usuarioID)
        {
            foreach (var parcela in ParcelasAtivas.Where(p => !p.ParcelaEstaPaga))
            {
                SubstituirGuiasParaGeracaoDeBoletoResidual(parcela.Guias, usuarioID);
                if (!EhValido) return;

                GerarNovasGuiasParaGeracaoDeBoletoResidual(parcela.Guias, usuarioID);
                if (!EhValido) return;
            }
        }

        public void GerarParcelaBoletoResidualCancelandoParcelasSemPagamento(Boleto boletoResidual, int usuarioID)
        {
            foreach (var parcela in ParcelasAtivas.Where(p => !p.ParcelaEstaPaga))
            {
                parcela.Substituir(usuarioID);
                if (parcela.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(parcela.ObterMensagens());
                return;
            }

            var parcelaResidual = new RecuperacaoCreditoParcela(boletoResidual.Guias.ToList(), boletoResidual.Guias.First().NumeroParcela, ETipoRecuperacaoCreditoParcela.Boleto_Residual, usuarioID);
            parcelaResidual.EstadoValido();
            if (!parcelaResidual.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(parcelaResidual.ObterMensagens());
                return;
            }

            Parcelas.Add(parcelaResidual);
            TotalParcelas = ParcelasAtivas.Count();
            Titulo.TotalParcelas = ParcelasAtivas.Count();
            AtribuirSituacaoPagamento(ESituacaoPagamentoRecuperacaoCredito.INADIMPLENTE);
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        private void SubstituirGuiasParaGeracaoDeBoletoResidual(IEnumerable<Guia> guias, int usuarioID)
        {
            foreach (var guia in guias)
            {
                guia.Substituir(usuarioID);
                if (guia.EhValido) continue;

                AdicionarQuebrasDeRegra(guia.ObterMensagens());
                return;
            }
        }
        private void GerarNovasGuiasParaGeracaoDeBoletoResidual(IEnumerable<Guia> guias, int usuarioID)
        {
            var novasGuias = guias.Select(g => g.Clonar(usuarioID)).ToList();
            novasGuias.ToList().ForEach(g =>
            {
                g.ValorDesconto = null;
                g.DataVencimento = Today.AddMonths(1);
            });

            foreach (var guia in novasGuias)
            {
                Titulo.AdicionarGuia(guia);
                if (Titulo.EhValido) continue;

                AdicionarQuebrasDeRegra(Titulo.ObterMensagens());
                return;
            }
        }

        internal void Informar2ViaBoleto(DateTime dataVencimento, Boleto novoBoleto, int usuarioID)
        {
            VerificaSePodeGerarSegundaViaBoletoResidual();

            if (!EhValido) return;

            novoBoleto.DataVencimento = dataVencimento;
            var parcela = ParcelasAtivas.First(p => p.TipoParcelaValorID == ETipoRecuperacaoCreditoParcela.Boleto_Residual);

            parcela.Boleto.Substituir(novoBoleto,usuarioID);

            if (!parcela.Boleto.EhValido)
            {
                AdicionarQuebrasDeRegra(parcela.Boleto.ObterMensagens());
                return;
            }

            parcela.Boleto = novoBoleto;
        }

        private bool PossuiBoletoResidualGerado()
        {
            return ParcelasAtivas.Any(p => p.TipoParcelaValorID == ETipoRecuperacaoCreditoParcela.Boleto_Residual);
        }
    }
}