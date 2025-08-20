namespace Domain.Logic.Entities.Anuidade
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Financeiro;
    using Financeiro.Boleto;
    using Galera.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class AnuidadeEmpresaParcela : BaseEntity
    {
        private const int QuantidadeDiasValidadeBaixa = 5;

        public AnuidadeEmpresaParcela() { }

        internal AnuidadeEmpresaParcela(List<Guia> guias)
        {
            DataVencimento = guias.First().DataVencimento;
            NumeroParcela = guias.First().NumeroParcela;
            Boleto = guias.First().Boleto;
            SituacaoValorID = ESituacaoAnuidade.ATIVA;
            Guias = guias;
        }

        public AnuidadeEmpresaParcela(DateTime dataVencimento, decimal valorPago, int? boletoID, int numeroParcela = 1)
        {
            DataVencimento = dataVencimento;
            ValorPago = valorPago;
            BoletoID = boletoID;
            NumeroParcela = numeroParcela;
            SituacaoValorID = ESituacaoAnuidade.ATIVA;
        }

        public int AnuidadeEmpresaParcelaID { get; set; }
        public int AnuidadeEmpresaID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NumeroParcela { get; set; }
        public decimal ValorPago { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? BoletoID { get; set; }
        public DateTime? DataPagamentoBaixaManual { get; set; }
        public DateTime? DataValidadePagamentoBaixaManual { get; set; }
        public int? UsuarioIDDataPagamentoBaixaManual { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public ESituacaoBaixaAnuidade? SituacaoBaixaValorID { get; set; }
        public string NossoNumero { get; set; }

        public virtual AnuidadeEmpresa AnuidadeEmpresa { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioDataPagamentoBaixaManual { get; set; }
        public virtual Boleto Boleto { get; set; }

        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();

        public bool ParcelaEstaPaga => DataPagamento.HasValue && ValorPago > 0;
        public bool PagouValorMenorQueValorDoBoleto => DataPagamento.HasValue && ValorPago < Boleto?.Valor;
        public bool ParcelaEstaAtrasada => ParcelaEstaAtrasadaPorDataAtual(Today);
        public bool ParcelaEstaAtrasadaPorDataAtual(DateTime dataAtual) => SituacaoValorID == ESituacaoAnuidade.ATIVA && !DataPagamento.HasValue && DataVencimento < dataAtual.Date;
        public bool PodeRealizarBaixaManual => !DataPagamentoBaixaManual.HasValue && !DataPagamento.HasValue && !SituacaoBaixaValorID.HasValue && SituacaoValorID == ESituacaoAnuidade.ATIVA;
        public bool EhBaixaManualECrea => SituacaoBaixaValorID.HasValue && SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && string.IsNullOrEmpty(NossoNumero);
        public IEnumerable<Guia> GuiasAtivas => Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO);

        public decimal ObtarValorDevido()
        {
            return GuiasAtivas.Any() ? GuiasAtivas.Sum(x => x.ValorMenosDesconto()) : 0;
        }

        internal int ObtemParcelaAnterior()
        {
            return NumeroParcela - 1;
        }

        public bool PermiteGerarBoletoPorGuias()
        {
            return SituacaoValorID == ESituacaoAnuidade.ATIVA && !ParcelaEstaPaga &&
                   GuiasAtivas.Any(g => !g.BoletoID.HasValue && !g.EstaVencida())
                   && (NumeroParcela == 1 || AnuidadeEmpresa != null && AnuidadeEmpresa.ParcelaEstaPaga(ObtemParcelaAnterior()));
        }

        public override bool EstadoValido()
        {
            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Informe uma data de vencimento!");

            if (ValorPago < 0)
                AdicionarQuebraDeRegra("Valor pago não pode ser negativo!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (Guias.Any(g => g.NumeroParcela != NumeroParcela))
                AdicionarQuebraDeRegra($"Existe guia(s) vinculada(s) que não são da parcela nº {NumeroParcela}!");

            if (Guias.Any() && Guias.Any(x => x.Exercicio != AnuidadeEmpresa?.Ano))
                AdicionarQuebraDeRegra($"Existe guia(s) vinculada(s) que não são do exercício {AnuidadeEmpresa?.Ano}!");

            return EhValido;
        }

        public List<AnuidadeEmpresaParcela> MontaParcelas(Titulo titulo)
        {
            return MontaParcelas(titulo, false);
        }

        internal void Cancelar(int usuarioID)
        {
            if (!PodeCancelar()) return;

            SituacaoValorID = ESituacaoAnuidade.CANCELADA;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void CancelarPorCobrancaDividaAtiva(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA) return;

            SituacaoValorID = ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        public AnuidadeEmpresaParcela MontaParcela(BoletoGaleraPoco boletoGalera)
        {
            return new AnuidadeEmpresaParcela
            {
                DataPagamento = boletoGalera.Retorno?.DataPagamento,
                DataVencimento = boletoGalera.Vencimento.Value,
                NumeroParcela = !boletoGalera.Parcela.HasValue || boletoGalera.Parcela.Value == 0 ? 1 : boletoGalera.Parcela.Value,
                ValorPago = boletoGalera.Retorno?.ValorPago ?? 0,
                NossoNumero = boletoGalera.NossoNumero,
                SituacaoValorID = ESituacaoAnuidade.ATIVA
            };
        }

        internal void VerificaSePodeRealizarBaixaManual()
        {
            if(SituacaoValorID != ESituacaoAnuidade.ATIVA)
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} não está ativa!");

            if (string.IsNullOrEmpty(NossoNumero) && !BoletoID.HasValue)
                AdicionarQuebraDeRegra($"Não é permitido realizar baixa manual da parcela nº {NumeroParcela}, pois o boleto ainda não foi gerado!");
        }

        internal void BaixarManual(int usuarioID, DateTime? dataPagamento, decimal valorPago)
        {
            if (!PodeRealizarBaixaManual) return;

            VerificaSePodeRealizarBaixaManual();
            if(!EhValido) return;

            ValorPago = valorPago;
            DataPagamento = dataPagamento;
            DataPagamentoBaixaManual = Now;
            DataValidadePagamentoBaixaManual = Today.AddDays(QuantidadeDiasValidadeBaixa);
            UsuarioIDDataPagamentoBaixaManual = usuarioID;
            SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_MANUAL;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void BaixarManualPelaDividaAtiva(decimal valorPago, DateTime dataPagamento, string observacao, int usuarioID)
        {
            NossoNumero = observacao;
            BaixarManual(usuarioID, dataPagamento, valorPago);
        }

        internal void BaixarPorRetornoAutomatico(int usuarioID)
        {
            VerificaSePodeSerBaixadaPorRetornoBancario();
            if (!EhValido) return;

            var guiasDaParcelaAtiva = AnuidadeEmpresa.Titulo.ObterGuiasAtivasPorExercicioEParcela(AnuidadeEmpresa.Ano, NumeroParcela).Where(g => g.Valor > 0); 
            var listaMovimento = new List<TituloMovimento>();

            foreach (var guia in guiasDaParcelaAtiva.Where(g => g.Movimentos.Any(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
                listaMovimento.AddRange(guia.Movimentos.Where(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO));

            if (!listaMovimento.Any())
            {
                AdicionarQuebraDeRegra($"Não foi possível obter os pagamentos da empresa {AnuidadeEmpresa.EmpresaSistema.Nome} referente a parcela n° {NumeroParcela}!");
                return;
            }

            SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            DataPagamento = listaMovimento.Max(m => m.DataPagamento);
            ValorPago = guiasDaParcelaAtiva.Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto);

            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal bool ValidarBaixaManual()
        {
            if (DataPagamento == null || DataPagamento == MinValue)
                AdicionarQuebraDeRegra("Informe a data de pagamento!");

            if (UsuarioIDDataPagamentoBaixaManual == null || UsuarioIDDataPagamentoBaixaManual <= 0)
                AdicionarQuebraDeRegra("Informe o  usuário da baixa!");

            if (ValorPago <= 0)
                AdicionarQuebraDeRegra("Informe o valor do pagamento!");
                

            if (DataPagamentoBaixaManual == null || DataPagamentoBaixaManual == MinValue)
                AdicionarQuebraDeRegra("Informe a data da baixa!");

            if (DataValidadePagamentoBaixaManual == null || DataValidadePagamentoBaixaManual == MinValue)
                AdicionarQuebraDeRegra("Informe a data de validade da baixa!");

            if (DataPagamento > Today)
                AdicionarQuebraDeRegra($"A Data de Pagamento não pode ser maior que {Today.ToShortDateString()}!");

            if (DataValidadePagamentoBaixaManual.HasValue && DataPagamentoBaixaManual.HasValue &&
                DataValidadePagamentoBaixaManual.Value.Date.Subtract(DataPagamentoBaixaManual.Value.Date).Days !=
                QuantidadeDiasValidadeBaixa)
                AdicionarQuebraDeRegra("Data de validade da baixa não confere com a configurada no sistema!");

            return EhValido;
        }

        public void EstaComSituacao(ESituacaoAnuidade situacaoAnuidade)
        {
            if (SituacaoValorID == situacaoAnuidade) return;

            AdicionarQuebraDeRegra($"Parcela está {SituacaoValorID.Descricao()}!");
        }

        public void VerificaSePodeSerBaixadaPorRetornoBancario()
        {
            if (SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} não pode ser baixada pois possui Data de Pagamento informada!");
            

            if (AnuidadeEmpresa.Titulo != null && !AnuidadeEmpresa.Titulo.GuiasAtivas.Any(g => g.Exercicio == AnuidadeEmpresa.Ano && g.NumeroParcela == NumeroParcela && g.Valor > 0))
            {
                AdicionarMensagem($"A parcela nº {NumeroParcela} não pode ser baixada pois não possui guias com valor maior que {0:C}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (AnuidadeEmpresa.Titulo != null && !AnuidadeEmpresa.Titulo.GuiasAtivas.Where(g => g.Exercicio == AnuidadeEmpresa.Ano && g.NumeroParcela == NumeroParcela && g.Valor > 0).All(g => g.Boleto != null && g.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO))
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} não pode ser baixada pois algumas guias não possuem boleto ou os boletos não estão com a situação { ESituacaoBoleto.BAIXADO_AUTOMÁTICO.Descricao()}!");
            
        }

        public bool PodeSerBaixadaPorRetornoBancario => SituacaoBaixaValorID != ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO
            && AnuidadeEmpresa.Titulo != null
            && AnuidadeEmpresa.Titulo.GuiasAtivas.Any(g => g.Exercicio ==AnuidadeEmpresa.Ano && g.NumeroParcela == NumeroParcela && g.Valor > 0)
            && AnuidadeEmpresa.Titulo.GuiasAtivas.Where(g => g.Exercicio == AnuidadeEmpresa.Ano && g.NumeroParcela == NumeroParcela && g.Valor > 0).All(g => g.Boleto != null && g.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO);

        internal void AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade situacaoAnuidade, int usuarioID)
        {
            if (SituacaoValorID == situacaoAnuidade) return;

            SituacaoValorID = situacaoAnuidade;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void ConfiguraBaixaAutomaticaPorBoleto(int usuarioID)
        {
            if (Boleto == null || Boleto.SituacaoValorID != ESituacaoBoleto.BAIXADO_AUTOMÁTICO || SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)
                return;

            ValorPago = Boleto.GuiasAtivasPorParcela(NumeroParcela).Where(t=>t.Exercicio == AnuidadeEmpresa.Ano).Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto);
            DataPagamento = Boleto.GuiasAtivasPorParcela(NumeroParcela).Select(g => g.DataPagamentoArquivoDeRetorno).Max();
            SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;

            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void ConfigurarBoletoDasGuiasVinculadasNaParcela(int usuarioID)
        {
            if (GuiasAtivas.Any(g => !g.BoletoID.HasValue || g.BoletoID == BoletoID)) return;

            BoletoID = GuiasAtivas.First().BoletoID;
            Boleto = GuiasAtivas.First().Boleto;

            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void VincularBoletoSegundaVia(Boleto boleto, int usurioID)
        {
            if (BoletoID == boleto.BoletoID) return;

            foreach (var guia in boleto.Guias.Where(g => g.Exercicio == AnuidadeEmpresa.Ano && g.NumeroParcela == NumeroParcela))
                Guias.Add(guia);

            Boleto = boleto;

            AtribuirDataEUsuarioDeAtualizacao(usurioID);
        }

        public void AdicionarGuia(Guia guia, int usuarioID)
        {
            Guias.Add(guia);
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        private List<AnuidadeEmpresaParcela> MontaParcelas(Titulo titulo, bool ehSistemaLegado)
        {
            return titulo.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).GroupBy(g => g.NumeroParcela).Select(g => new AnuidadeEmpresaParcela
            {
                DataPagamento = ehSistemaLegado ? g.First().Movimentos.OrderBy(m => m.DataPagamento).LastOrDefault()?.DataPagamento : null,
                DataVencimento = g.First().DataVencimento,
                NumeroParcela = g.First().NumeroParcela,
                Boleto = g.First().Boleto,
                ValorPago = ehSistemaLegado ? titulo.Valor : 0,
                SituacaoValorID = ESituacaoAnuidade.ATIVA
            }).ToList();
        }
        private bool PodeCancelar()
        {
            if (SituacaoValorID == ESituacaoAnuidade.CANCELADA)
            {
                AdicionarMensagem("Parcela já está cancelada!", ETipoMensagem.INFORMATIVO);
                return false;
            }
            if (DataPagamento != null || ValorPago > 0)
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} já foi paga, portanto a anuidade não pode ser cancelada!");

            return EhValido;
        }
        private void AtribuirDataEUsuarioDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}