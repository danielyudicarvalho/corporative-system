namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class Boleto
    {
        internal bool FoiGeradoPeloAutoDeInfracao()
        {
            return Guias.Any(g => g.Titulo.AutosInfracao.Any());
        }

        public bool PodeEmitirSegundaVia()
        {
            if (BloqueiaImpressaoManutencao || !EhValido || !Guias.Any() || Guias.All(g => g.Titulo == null)) return false;

            CopiarMensagensEstadoDoObjeto();

            VerificaSePodeGerarSegundaVia();
            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();
            return false;
        }

        internal void VerificaSePodeGerarSegundaVia(DateTime dataVencimento)
        {
            VerificaSePodeGerar2ViaOuSegundaViaAnuidadeProporcional(dataVencimento);
        }

        public void VerificaSePodeGerarSegundaVia()
        {
            VerificaSePodeGerar2ViaOuSegundaViaAnuidadeProporcional(null);
        }

        public List<Guia> CopiarGuiasParaGerar2Via(int usuarioID)
        {
            return GuiasAtivas.Where(g => g.NaoEhSegundaVia()).Select(g => g.Clonar(usuarioID)).ToList();
        }

        internal void Substituir(Boleto novoBoleto, int usuarioID)
        {
            VerificaSeEstaVencidoParaSubstituir();
            if (!EhValido) return;

            foreach (var guia in GuiasAtivas)
            {
                if (!novoBoleto.GuiasAtivas.Any(x => x.NumeroParcela == guia.NumeroParcela)) continue;

                guia.Substituir(usuarioID);
                guia.BoletoSubstituto = novoBoleto;
            }

            AtualizarSaldoTituloPara2Via(novoBoleto);
            AtribuirSituacao(ESituacaoBoleto.SUBSTITUÍDO, usuarioID);
        }

        internal void CopiarCamposBoletoSubstituido(Boleto boletoAnterior)
        {
            GeradoManual = boletoAnterior.GeradoManual;
            PermiteCancelar = boletoAnterior.PermiteCancelar;
        }

        internal string ObterMensagemCriterioParaGerar2Via()
        {
            return string.IsNullOrWhiteSpace(MensagemCriteriosCobranca) || MensagemCriteriosCobranca.Contains("Segunda Via") ? MensagemCriteriosCobranca : $"Segunda Via - {MensagemCriteriosCobranca}";
        }

        internal void AtualizarSaldoTituloPara2Via(Boleto novoBoleto)
        {
            Guias.First().Titulo.DebitarSaldo(Valor);
            Guias.First().Titulo.CreditarSaldo(novoBoleto.Valor);
        }

        private void VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValida()
        {
            Guias.First().Titulo.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios();
            if (Guias.First().Titulo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(Guias.First().Titulo.ObterMensagens());
        }
        public void VerificaSeEstaVencidoParaSubstituir()
        {
            if (EstaVencido()) return;

            AdicionarQuebraDeRegra($"O boleto {NossoNumero} vencê em {DataVencimento.ToShortDateString()}!");
        }
        private void VerificaSePodeGerar2ViaOuSegundaViaAnuidadeProporcional(DateTime? dataVencimento)
        {
            if (!GuiasComSituacao(ESituacaoGuia.ATIVO).Any())
            {
                AdicionarQuebraDeRegra($"O boleto {NossoNumero} não possui guias ativas!");
                return;
            }

            Guias.First().Titulo.VerificaSeTituloEstaComASituacao(ESituacaoTitulo.ATIVO);
            if (!Guias.First().Titulo.EhValido)
            {
                AdicionarQuebrasDeRegra(Guias.First().Titulo.ObterMensagens());
                return;
            }

            if (Guias.First().Titulo.TipoCriterioCobranca != null)
            {
                Guias.First().Titulo.TipoCriterioCobranca.VerificaSePodeGerarSegundaViaBoleto();
                if (!Guias.First().Titulo.TipoCriterioCobranca.EhValido)
                {
                    AdicionarQuebrasDeRegra(Guias.First().Titulo.TipoCriterioCobranca.ObterMensagens());
                    return;
                }
            }

            if (!new[] { ESituacaoBoleto.PENDENTE, ESituacaoBoleto.BAIXADO_MANUAL }.Contains(SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"O boleto {NossoNumero} está com a situação {SituacaoValorID.Descricao()}, só é permitido gerar segunda via de boletos com a situação pendente ou baixado manual!");
                return;
            }

            if (GuiasComSituacao(ESituacaoGuia.ATIVO).Any(g => g.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
            {
                AdicionarQuebraDeRegra($"O boleto {NossoNumero} possui pagamento, só é permitido gerar segunda via de boletos que não tenham pagamento parcial ou total realizados!");
                return;
            }

            if (dataVencimento.HasValue && dataVencimento.Value.Date < Today)
                AdicionarQuebraDeRegra("A data de vencimento não pode ser data anterior a data atual!");

            if (!EstaVencido())
                AdicionarQuebraDeRegra("Não é possível emitir segunda via de um boleto que não está vencido!");

            if (Guias.Any(x => x.Titulo.Arts.Any()) && Guias.Any(x => x.Titulo.Arts.Any(a => !a.EhAposteriori)))
                AdicionarQuebraDeRegra("Somente boletos de ART's a posteriori podem emitir segunda via!");

            if (!EhDeAnuidade()) return;

            var titulo = GuiasAtivas.First().Titulo;
            titulo.CopiarMensagensEstadoDoObjeto();
            titulo.VerificaSePodeGerar2ViaAnuidadeProporcional();
            if (!titulo.EhValido)
            {
                AdicionarQuebrasDeRegra(titulo.ObterMensagens());
                titulo.ReverterMensagensEstadoDoObjeto();
            }
        }
    }
}