namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using Financeiro;
    using Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class RecuperacaoCreditoParcela : BaseEntity
    {
        public const decimal ValorMinimoParcelaPF = 100;
        public const decimal ValorMinimoParcelaPJ = 150;
        private const int QuantidadeDiasValidadeBaixa = 5;

        public RecuperacaoCreditoParcela() { }

        public RecuperacaoCreditoParcela(List<Guia> guias, int numeroParcela, ETipoRecuperacaoCreditoParcela tipoParcelaValorID, int usuarioID)
        {
            Guias = guias;
            NumeroParcela = numeroParcela;
            DataVencimento = guias.First().DataVencimento;
            Valor = guias.Sum(g => g.Valor - (g.ValorDesconto ?? 0));
            BoletoID = Guias.First().BoletoID;
            Boleto = Guias.First().Boleto;
            TipoParcelaValorID = tipoParcelaValorID;
            SituacaoValorID = ESituacaoRecuperacaoCreditoParcela.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int RecuperacaoCreditoParcelaID { get; set; }
        public int RecuperacaoCreditoID { get; set; }
        public decimal Valor { get; set; }
        public int NumeroParcela { get; set; }
        public DateTime DataVencimento { get; set; }
        public ETipoRecuperacaoCreditoParcela TipoParcelaValorID { get; set; }
        public decimal? ValorPago { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int? BoletoID { get; set; }
        public ESituacaoRecuperacaoCreditoParcela SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataBaixaManual { get; set; }
        public DateTime? DataValidadeBaixaManual { get; set; }
        public int? UsuarioBaixaManualID { get; set; }
        public ESituacaoBaixaRecuperacaoCredito? SituacaoBaixaValorID { get; set; }

        public virtual RecuperacaoCredito RecuperacaoCredito { get; set; }
        public virtual Boleto Boleto { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioBaixaManual { get; set; }

        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();

        public bool ParcelaEstaPaga => DataPagamento.HasValue && ValorPago > 0;
        internal bool PagouPorBaixaManual => ParcelaEstaPaga && SituacaoBaixaValorID == ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL;
        public bool ParcelaEstaAtrasada => !DataPagamento.HasValue && ParcelaEstaVencida;
        internal bool ParcelaEstaVencida => DataVencimento < Today;

        public override bool EstadoValido()
        {
            if (!Guias.Any())
                AdicionarQuebraDeRegra("Obrigatório informar as Guias!");

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor!");
            else if (Valor != Guias.Sum(g => g.Valor - (g.ValorDesconto ?? 0)) && Guias.Any())
                AdicionarQuebraDeRegra("O Valor deve ser a somatória das Guias!");

            if (NumeroParcela <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Número da Parcela!");
            else
                switch (TipoParcelaValorID)
                {
                    case ETipoRecuperacaoCreditoParcela.Termo_Confissão when NumeroParcela != Guias.First().NumeroParcela && Guias.Any():
                        AdicionarQuebraDeRegra("O Número da Parcela deve ser o Número da Parcela da Guia!");
                        break;
                }

            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Vencimento!");
            else if (DataVencimento != Guias.First().DataVencimento && Guias.Any())
                AdicionarQuebraDeRegra("A Data de Vencimento deve ser a Data de Vencimento da Guia!");

            if (TipoParcelaValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        internal void EstadoValido(ETipoPessoa tipoPessoa, int totalParcelas)
        {
            EstadoValido();
            if (!EhValido) return;

            var valorMinimo = tipoPessoa == ETipoPessoa.FÍSICA ? ValorMinimoParcelaPF : ValorMinimoParcelaPJ;
            if (Valor >= valorMinimo || totalParcelas == 1) return;

            AdicionarQuebraDeRegra($"O valor da parcela {NumeroParcela} não pode ser menor que {valorMinimo:C}!");
        }

        internal bool ValidarBaixaAutomatica()
        {
            VerificaSeDataEValorPagamentoEstaoPreenchidos();

            VerificaSeEstaComSituacaoBaixa(ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO);

            return EhValido;
        }

        internal bool ValidarBaixaManual()
        {
            VerificaSeDataEValorPagamentoEstaoPreenchidos();

            VerificaSeEstaComSituacaoBaixa(ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL);

            if (UsuarioBaixaManualID == null || UsuarioBaixaManualID <= 0)
                AdicionarQuebraDeRegra("Informe o  usuário da baixa!");

            if (DataBaixaManual == null || DataBaixaManual == MinValue)
                AdicionarQuebraDeRegra("Informe a data da baixa!");

            if (DataValidadeBaixaManual == null || DataValidadeBaixaManual == MinValue)
                AdicionarQuebraDeRegra("Informe a data de validade da baixa!");

            if (DataValidadeBaixaManual.HasValue && DataBaixaManual.HasValue && DataValidadeBaixaManual.Value.Subtract(DataBaixaManual.Value.Date).Days != QuantidadeDiasValidadeBaixa)
                AdicionarQuebraDeRegra("Data de validade da baixa não confere com a configurada no sistema!");

            return EhValido;
        }

        internal void BaixarManual(int usuarioID)
        {
            if (SituacaoBaixaValorID.HasValue || DataBaixaManual.HasValue) return;

            ValorPago = Valor;
            DataPagamento = Today;
            DataBaixaManual = Now;
            DataValidadeBaixaManual = Today.AddDays(QuantidadeDiasValidadeBaixa);
            UsuarioBaixaManualID = usuarioID;
            SituacaoBaixaValorID = ESituacaoBaixaRecuperacaoCredito.BAIXADO_MANUAL;
        }

        internal void BaixarAutomatica(int usuarioID)
        {
            VerificaSePodeSerBaixadaPorRetornoBancario();
            if (!EhValido) return;

            ValorPago = Boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto);
            DataPagamento = Boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).Select(g => g.DataPagamentoArquivoDeRetorno).Max();
            SituacaoBaixaValorID = ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO;

            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        public bool PodeRealizarBaixaManual()
        {
            if (RecuperacaoCredito == null) return false;
            var mensagensAnteriores = new List<Mensagem>(RecuperacaoCredito.ObterMensagens());

            RecuperacaoCredito.VerificaSePodeRealizarBaixaManual(NumeroParcela);
            if (RecuperacaoCredito.EhValido) return true;

            RecuperacaoCredito.EhValido = true;
            RecuperacaoCredito.LimparMensagem();
            RecuperacaoCredito.AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public bool PodeImprimirBoleto()
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeImprimirBoleto();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public bool PodeGerarBoleto()
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeGerarBoleto();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        internal void Cancelar(int usuarioID)
        {
            CancelarOuSubstituir(ESituacaoRecuperacaoCreditoParcela.CANCELADA, usuarioID);
        }

        internal void Substituir(int usuarioID)
        {
            CancelarOuSubstituir(ESituacaoRecuperacaoCreditoParcela.SUBSTITUÍDA, usuarioID);
        }

        internal void AtribuirBoleto(Boleto boleto, int usuarioID)
        {
            BoletoID = boleto.BoletoID;
            Boleto = boleto;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void AtribuirDataEUsuarioDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void VerificaSePodeGerarBoleto()
        {
            if (ParcelaEstaVencida)
                AdicionarQuebraDeRegra("A parcela está vencida!");

            if (!Guias.Any())
                AdicionarQuebraDeRegra("A parcela não possui guias!");

            if (BoletoID.HasValue)
                AdicionarQuebraDeRegra("A parcela já possui boleto gerado!");

            VerificaSePodeImprimirOuGerarBoleto("gerar");
        }

        public void VerificaSePodeSerBaixadaPorRetornoBancario()
        {
            if (SituacaoBaixaValorID == ESituacaoBaixaRecuperacaoCredito.BAIXADO_AUTOMÁTICO)
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela}já foi Baixada!");

            VerificaSePossuiBoletoGerado();

            if (!EhValido) return;

            Boleto.VerificaSeEstaComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO);

            if (Boleto.EhValido) return;

            AdicionarMensagens(Boleto.ObterMensagens());
            EhValido = false;
        }

        private void VerificaSePodeImprimirBoleto()
        {
            VerificaSePossuiBoletoGerado();

            if (EhValido)
            {
                Boleto.VerificaSePodeSerImpresso();
                if (!Boleto.EhValido)
                    AdicionarQuebrasDeRegra(Boleto.ObterMensagens());
            }

            if (DataPagamento.HasValue)
                AdicionarQuebraDeRegra("A parcela já possui pagamento!");

            VerificaSePodeImprimirOuGerarBoleto("imprimir");
        }
        private void VerificaSePossuiBoletoGerado()
        {
            if (BoletoID.HasValue) return;

            AdicionarQuebraDeRegra("A parcela não possui boleto gerado!");
        }
        private void VerificaSePodeImprimirOuGerarBoleto(string mensagemGerarOuImprimir)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA);
            if (!EhValido) return;

            if (RecuperacaoCredito.TotalParcelas > 1 && RecuperacaoCredito.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada && p.TipoParcelaValorID != ETipoRecuperacaoCreditoParcela.Boleto_Residual))
                AdicionarQuebraDeRegra($"Não é permitido {mensagemGerarOuImprimir} boleto de uma recuperação de crédito com parcelas vencidas em aberto!");

            if (RecuperacaoCredito.TotalParcelas == 1 || NumeroParcela == 1) return;

            var parcelaAnterior = RecuperacaoCredito.ParcelasAtivas.LastOrDefault(p => p.NumeroParcela < NumeroParcela);
            if (parcelaAnterior != null && !parcelaAnterior.BoletoID.HasValue)
                AdicionarQuebraDeRegra($"A parcela {parcelaAnterior.NumeroParcela} não possui boleto gerado!");
        }
        private void VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoParcela situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A parcela não está {situacaoValorID.Descricao()}");
        }
        private void VerificaSeEstaComSituacaoBaixa(ESituacaoBaixaRecuperacaoCredito situacaoBaixaValorID)
        {
            if (SituacaoBaixaValorID == situacaoBaixaValorID) return;

            AdicionarQuebraDeRegra($"A Situação da baixa não é {situacaoBaixaValorID.Descricao()}");
        }
        private void VerificaSeDataEValorPagamentoEstaoPreenchidos()
        {
            if (!ValorPago.HasValue || ValorPago < Valor)
                AdicionarQuebraDeRegra("Informe o valor do pagamento!");

            if (DataPagamento == null || DataPagamento == MinValue)
                AdicionarQuebraDeRegra("Informe a data de pagamento!");

            if (DataPagamento > Today)
                AdicionarQuebraDeRegra($"A Data de Pagamento não pode ser maior que {Today.ToShortDateString()}!");
        }
        private void CancelarOuSubstituir(ESituacaoRecuperacaoCreditoParcela situacaoValorID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoParcela.ATIVA);
            if (!EhValido) return;

            SituacaoValorID = situacaoValorID;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }
    }
}