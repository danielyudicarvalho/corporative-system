namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Poco.DividaAtiva;
    using Financeiro;
    using Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DividaAtivaTermoConfissaoParcela : BaseEntity
    {
        public const decimal ValorMinimoDaParcela = 70;
        public const int QuantidadeDiasValidadeBaixa = 5;

        public DividaAtivaTermoConfissaoParcela() { }

        internal DividaAtivaTermoConfissaoParcela(int numeroParcela, Boleto boleto, int usuarioID)
        {
            Boleto = boleto;
            BoletoID = boleto.BoletoID;
            var valorPago = boleto.ObterValorPagoPorParcela(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO, numeroParcela);
            ValorPago = valorPago.HasValue && valorPago > 0 ? valorPago : null;
            DataPagamento = boleto.GuiasAtivasPorParcela(numeroParcela).First()?.DataPagamentoArquivoDeRetorno;
            ConfigurarCamposDependentesDasGuias(Boleto.GuiasAtivasPorParcela(numeroParcela).ToList());
            ConfigurarDataUsuarioSituacaoCadastro(usuarioID);
        }

        internal DividaAtivaTermoConfissaoParcela(List<Guia> guias, int usuarioID)
        {
            ConfigurarCamposDependentesDasGuias(guias);
            ConfigurarDataUsuarioSituacaoCadastro(usuarioID);
        }

        public DividaAtivaTermoConfissaoParcela(GerarDividaAtivaTermoConfissaoParcelaPoco parcelaSistemaLegado, int usuarioID)
        {
            Numero = parcelaSistemaLegado.NumeroParcela;
            DataVencimento = parcelaSistemaLegado.ObterDataVencimento();
            Valor = parcelaSistemaLegado.ObterValor();
            ValorPago = parcelaSistemaLegado.ObterValorPago();
            ValorDevido = CalcularValorDevido();
            DataPagamento = parcelaSistemaLegado.ObterDataPagamento();

            if (parcelaSistemaLegado.Boleto != null)
            {
                Boleto = parcelaSistemaLegado.Boleto;
                Boleto.BloquearSegundaViaNaManutencao(usuarioID);
                BoletoID = parcelaSistemaLegado.Boleto.BoletoID;
            }
            else
                NossoNumero = parcelaSistemaLegado.NossoNumeroParcela;

            ConfigurarDataUsuarioSituacaoCadastro(usuarioID);

            if (!ValorPago.HasValue) return;

            if (parcelaSistemaLegado.Boleto != null)
                AtualizarSituacaoPagamento(usuarioID);
            else
                SituacaoBaixaValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
        }

        public int DividaAtivaTermoConfissaoParcelaID { get; set; }
        public int DividaAtivaTermoConfissaoID { get; set; }
        public int Numero { get; set; }
        public int? BoletoID { get; set; }
        public string NossoNumero { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal? ValorDesconto { get; set; }
        public decimal? ValorPago { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime? DataBaixaManual { get; set; }
        public DateTime? DataValidadeBaixaManual { get; set; }
        public int? UsuarioBaixaManualID { get; set; }
        public ESituacaoBoleto? SituacaoBaixaValorID { get; set; }
        public ESituacaoDividaAtivaTermoConfissaoParcela SituacaoValorID { get; set; }
        public int? DividaAtivaTermoConfissaoParcelaSubstituidaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DividaAtivaTermoConfissao TermoConfissao { get; set; }
        public virtual DividaAtivaTermoConfissaoParcela ParcelaSubstituida { get; set; }
        public virtual Boleto Boleto { get; set; }
        public virtual Usuario UsuarioBaixaManual { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DividaAtivaTermoConfissaoParcela> ParcelasSubstitutas { get; set; } = new List<DividaAtivaTermoConfissaoParcela>();
        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();

        internal IEnumerable<Guia> GuiasAtivas => Guias.Where(x => x.SituacaoValorID == ESituacaoGuia.ATIVO);
        public bool ParcelaEstaPaga => DataPagamento.HasValue && ValorPago > 0;
        public bool ParcelaEstaPagaPorBaixaAutomatica => ParcelaEstaPaga && SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
        public bool PagouValorMenorQueValorDoBoleto => DataPagamento.HasValue && BoletoID.HasValue && ValorPago < Boleto?.Valor;
        public bool ParcelaEstaAtrasada => !DataPagamento.HasValue && DataVencimento < Today;
        public bool ParcelaDoSistemaLegado => !string.IsNullOrWhiteSpace(NossoNumero);

        internal int ObterPrincipalCriterioCobrancaID()
        {
            return GuiasAtivas.FirstOrDefault(x => x.EhGuiaPrincipal)?.CriterioCobrancaID ?? 0;
        }

        internal List<Guia> CopiarGuiasParaGerar2Via(int usuarioID)
        {
            return GuiasAtivas
                .Where(g => !g.EhINPC && (!g.AcrescimoDecrescimoID.HasValue || !g.AcrescimoDecrescimo.EhAcrescimo2Via()))
                .Select(g => g.Clonar(usuarioID)).ToList();
        }

        internal int ObtemParcelaAnterior()
        {
            return Numero - 1;
        }

        public bool PermiteGerarBoletoPorGuias()
        {
            return PermiteGerarBoletoPorGuiasIndependenteDaParcelaAnterior()
                   && (Numero == 1 || TermoConfissao != null && TermoConfissao.ParcelaEstaPaga(ObtemParcelaAnterior()));
        }

        public bool PermiteGerarBoletoPorGuiasIndependenteDaParcelaAnterior()
        {
            return SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA && !ParcelaEstaPaga &&
                   GuiasAtivas.Any(g => !g.BoletoID.HasValue && !g.EstaVencida());
        }


        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A parcela {Numero} não está com a situação {situacao.Descricao()}!");
        }

        public override bool EstadoValido()
        {
            if (Numero <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Número!");

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor!");

            if (ValorDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor devido!");

            if (CalcularValorDevido() != ValorDevido)
                AdicionarQuebraDeRegra($"O Valor devido não pode ser diferente de {CalcularValorDevido()}!");

            if (ValorDesconto.HasValue && ValorDesconto > Valor)
                AdicionarQuebraDeRegra("O valor do desconto não pode ser maior que o valor da parcela!");

            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Vencimento!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (TermoConfissao != null && TermoConfissao.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA)
                VerificaSeOValorDaParcelaEMaiorQueOMinimo();

            return EhValido;
        }



        public bool PodeImprimirBoleto()
        {
            return Boleto != null && !Boleto.EstaVencido() && Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE;
        }

        internal void InformarBoleto(Boleto boleto, int usuarioID)
        {
            VerificaSePodeGerarBoleto();

            if (!EhValido) return;

            Boleto = boleto;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void Substituir(Boleto novBoleto, int usuarioID)
        {
            VerificaSePodeSubstituir();

            if (!EhValido) return;

            SubstituirParcela(new DividaAtivaTermoConfissaoParcela(Numero, novBoleto, usuarioID));

            if (BoletoID.HasValue)
                Boleto.Substituir(novBoleto, usuarioID);

            AtualizaSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA, usuarioID);

        }

        internal void SubstituirPorBoletoUnico(Boleto novBoleto, int usuarioID)
        {
            VerificaSePodeGearBoletoUnificado();

            if (!EhValido) return;

            SubstituirParcela(new DividaAtivaTermoConfissaoParcela(Numero, novBoleto, usuarioID));

            if (BoletoID.HasValue)
                Boleto.Cancelar(usuarioID);

            CancelarGuiasAtivas(usuarioID);

            AtualizaSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA, usuarioID);

        }


        private void SubstituirParcela(DividaAtivaTermoConfissaoParcela parcelaSubstituta)
        {
            if (!parcelaSubstituta.EstadoValido())
            {
                AdicionarQuebrasDeRegra(parcelaSubstituta.ObterMensagens());
                return;
            }

            parcelaSubstituta.Valor = Valor;
            parcelaSubstituta.DividaAtivaTermoConfissaoID = DividaAtivaTermoConfissaoID;
            ParcelasSubstitutas.Add(parcelaSubstituta);
        }


        private void CancelarGuiasAtivas(int usuarioID)
        {
            foreach (var guia in GuiasAtivas)
            {
                guia.Cancelar(usuarioID);

                if (guia.EhValido) continue;

                AdicionarQuebrasDeRegra(guia.ObterMensagens());
                break;
            }
        }

        private void AtualizaSituacao(ESituacaoDividaAtivaTermoConfissaoParcela situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();

            if (!EhValido) return;

            AtualizaSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.CANCELADA, usuarioID);
        }

        internal bool DeveAtualizarSituacaoPagamento()
        {
            return Boleto != null
                && Boleto.EstaBaixadoAutomaticoOuPorRetornoOnline()
                && (!SituacaoBaixaValorID.HasValue || SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE);
        }

        public void AtualizarSituacaoPagamento(int usuarioID)
        {
            VerificaSePodeAtualizarSituacaoPagamento();
            if (!EhValido) return;

            SituacaoBaixaValorID = Boleto.SituacaoValorID;
            ValorPago = Boleto.ObterValorPagoPorParcela(Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto(), Numero);
            DataPagamento = Boleto.ObterDataPagamento(Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto());
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);

            if (SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE && !DataBaixaManual.HasValue)
            {
                DataBaixaManual = Now;
                DataValidadeBaixaManual = Today.AddDays(QuantidadeDiasValidadeBaixa);
                UsuarioBaixaManualID = usuarioID;
            }

            EstadoValidoAtualizarSituacaoPagamento();
        }

        public void EstadoValidoAtualizarSituacaoPagamento()
        {
            if (!SituacaoBaixaValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a situação da baixa!");
            else if (SituacaoBaixaValorID != Boleto.SituacaoValorID)
                AdicionarQuebraDeRegra("A situação da baixa deve ser a situação atual do boleto!");
            else if (SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE)
            {
                if (!DataBaixaManual.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar a data da baixa manual!");

                if (!UsuarioBaixaManualID.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar o usuário da baixa manual!");

                if (!DataValidadeBaixaManual.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar a data da validade da baixa manual!");
                else if (DataValidadeBaixaManual > Today.AddDays(QuantidadeDiasValidadeBaixa))
                    AdicionarQuebraDeRegra($"A data da validade da baixa manual não pode ser maior que {Today.AddDays(QuantidadeDiasValidadeBaixa)}!");
            }

            if (!DataPagamento.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de pagamento!");
            else if (DataPagamento != Boleto.ObterDataPagamento(Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto()))
                AdicionarQuebraDeRegra("A data de pagamento deve ser a data de pagamento atual do boleto!");

            if (!ValorPago.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o valor pago!");
            else if (ValorPago != Boleto.ObterValorPagoPorParcela(Boleto.ObterSituacaoMovimentoDeAcordoComSituacaoBoleto(), Numero))
                AdicionarQuebraDeRegra("O valor pago deve ser o valor pago atual do boleto!");
        }

        internal void VerificaSePodeSubstituir()
        {

            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA);

            if (!ParcelaEstaAtrasada)
                AdicionarQuebraDeRegra("Não é permitido substituir parcela que não está vencida!");

            VerificaSeAindaNaoFoiPaga();

            if (!BoletoID.HasValue) return;

            Boleto.VerificaSePodeGerarSegundaVia();

            if (Boleto.EhValido) return;

            AdicionarMensagens(Boleto.ObterMensagens());
            EhValido = false;
        }

        internal void VerificaSePodeGerarBoleto()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA);

            if (ParcelaEstaAtrasada)
                AdicionarQuebraDeRegra("Não é permitido gerar boleto para uma parcela que está vencida!");

            VerificaSeAindaNaoFoiPaga();

            if (BoletoID.HasValue || Boleto != null)
                AdicionarQuebraDeRegra("Não é permitido gerar boleto para uma parcela que já possui boleto!");
        }
        internal void VerificaSePodeGearBoletoUnificado()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA);
            VerificaSeAindaNaoFoiPaga();

            if (Boleto == null)
                return;

            Boleto.VerificaSeEstaComSituacao(new[] { ESituacaoBoleto.CANCELADO, ESituacaoBoleto.PENDENTE, ESituacaoBoleto.SUBSTITUÍDO });

            if (!Boleto.EhValido)
                AdicionarQuebrasDeRegra(Boleto.ObterMensagens());

        }

        private void AtribuirDataEUsuarioDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void VerificaSeOValorDaParcelaEMaiorQueOMinimo()
        {
            if (Valor < ValorMinimoDaParcela)
                AdicionarQuebraDeRegra($"O valor da parcela não pode ser inferior a {ValorMinimoDaParcela}!");
        }
        private void ConfigurarDataUsuarioSituacaoCadastro(int usuarioID)
        {
            if (DividaAtivaTermoConfissaoParcelaID > 0) return;

            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA;
        }
        private void ConfigurarCamposDependentesDasGuias(List<Guia> guias)
        {
            Numero = guias.First().NumeroParcela;
            DataVencimento = guias.First().DataVencimento;
            foreach (var guia in guias) Guias.Add(guia);
            Valor = guias.Sum(x => x.Valor);
            ValorDesconto = guias.Any(x => x.ValorDesconto.HasValue) ? guias.Sum(x => x.ValorDesconto ?? 0) : (decimal?)null;
            ValorDevido = CalcularValorDevido();
        }
        private void VerificaSeAindaNaoFoiPaga()
        {
            if (!ParcelaEstaPaga) return;

            AdicionarQuebraDeRegra($"A parcela nº {Numero} já possui pagamento!");
        }
        private void VerificaSePodeCancelar()
        {
            VerificaSeAindaNaoFoiPaga();

            VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA);
        }
        private void VerificaSePodeAtualizarSituacaoPagamento()
        {
            if (Boleto == null)
                AdicionarQuebraDeRegra("Não é possível atualizar a situação de pagamento de parcela sem boleto!");
            else if (!Boleto.EstaBaixadoAutomaticoOuPorRetornoOnline())
                AdicionarQuebraDeRegra($"Não é possível atualizar a situação de pagamento de parcela de boleto com a situação {Boleto.SituacaoValorID.Descricao().ToLower()}!");

            if (SituacaoBaixaValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                AdicionarQuebraDeRegra("A parcela já foi baixada automática!");
        }

        private decimal CalcularValorDevido()
        {
            return Valor - (ValorDesconto ?? 0);
        }
    }
}