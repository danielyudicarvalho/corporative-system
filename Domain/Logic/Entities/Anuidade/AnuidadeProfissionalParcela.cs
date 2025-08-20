namespace Domain.Logic.Entities.Anuidade
{
    using Architecture;
    using Autenticacao;
    using BaixaAnuidadeOutroCrea;
    using Commons.Util;
    using ConstantTypes;
    using Financeiro;
    using Financeiro.Boleto;
    using Galera.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class AnuidadeProfissionalParcela : BaseEntity
    {
        private const int QuantidadeDiasValidadeBaixa = 5;

        public AnuidadeProfissionalParcela() { }

        internal AnuidadeProfissionalParcela(List<Guia> guias)
        {
            DataVencimento = guias.First().DataVencimento;
            NumeroParcela = guias.First().NumeroParcela;
            Boleto = guias.First().Boleto;
            SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Pendente;
            SituacaoValorID = ESituacaoAnuidade.ATIVA;
            Guias = guias;
        }

        public AnuidadeProfissionalParcela(DateTime dataVencimento, decimal valorPago, int? boletoID, int numeroParcela = 1)
        {
            DataVencimento = dataVencimento;
            ValorPago = valorPago;
            BoletoID = boletoID;
            NumeroParcela = numeroParcela;
            SituacaoValorID = ESituacaoAnuidade.ATIVA;
            SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Pendente;
        }

        public int AnuidadeProfissionalParcelaID { get; set; }
        public int AnuidadeProfissionalID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NumeroParcela { get; set; }
        public decimal ValorPago { get; set; }
        public DateTime? DataEnvioRecebimento { get; set; }
        public ESituacaoEnvioRecebimento SituacaoEnvioRecebimentoValorID { get; set; }
        public int? BoletoID { get; set; }
        public DateTime? DataPagamentoBaixaManual { get; set; }
        public DateTime? DataValidadePagamentoBaixaManual { get; set; }
        public int? UsuarioIDDataPagamentoBaixaManual { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public ESituacaoAnuidade SituacaoValorID { get; set; }
        public ESituacaoBaixaAnuidade? SituacaoBaixaValorID { get; set; }
        public string NossoNumero { get; set; }

        public virtual AnuidadeProfissional AnuidadeProfissional { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioDataPagamentoBaixaManual { get; set; }
        public virtual Boleto Boleto { get; set; }

        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();
        public virtual ICollection<AnuidadeProfissionalLogTransmissaoConfea> LogsTransmissaoConfea { get; set; } = new List<AnuidadeProfissionalLogTransmissaoConfea>();

        public bool ParcelaEstaPaga => DataPagamento.HasValue && ValorPago > 0;
        public bool PagouValorMenorQueValorDoBoleto => DataPagamento.HasValue && BoletoID.HasValue && ValorPago < Boleto?.Valor;
        public bool ParcelaEstaAtrasada => ParcelaEstaAtrasadaPorDataAtual(Today);
        internal bool ParcelaEstaAtrasadaPorDataAtual(DateTime dataAtual) => !DataPagamento.HasValue && DataVencimento < dataAtual.Date;
        public bool PodeRealizarBaixaManual => !DataPagamentoBaixaManual.HasValue && !DataPagamento.HasValue && !SituacaoBaixaValorID.HasValue && SituacaoValorID == ESituacaoAnuidade.ATIVA && (BoletoID.HasValue || !string.IsNullOrEmpty(NossoNumero));
        public bool PodeRealizarBaixaPorSolicitacao => SituacaoValorID == ESituacaoAnuidade.ATIVA && !SituacaoBaixaValorID.HasValue && !DataPagamento.HasValue && ValorPago == 0;
        public bool EhBaixaManualECrea => SituacaoBaixaValorID.HasValue && SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && string.IsNullOrEmpty(NossoNumero);
        public IEnumerable<Guia> GuiasAtivas => Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO);

        public decimal ObtarValorDevido()
        {
            return GuiasAtivas.Any() ? GuiasAtivas.Sum(x => x.ValorMenosDesconto()) : 0;
        }

        public decimal? ObterValorBoletoPorParcela() 
        { 
           if(Boleto == null) return null;

            return Boleto.EhResidualDeParcelamento() ? Boleto.ObterValorPorParcela(NumeroParcela) : Boleto.Valor;
        
        }

        public bool PermiteGerarBoletoPorGuias()
        {
            return SituacaoValorID == ESituacaoAnuidade.ATIVA && !ParcelaEstaPaga &&
                                        GuiasAtivas.Any(g => !g.BoletoID.HasValue && !g.EstaVencida())
                                                        && (NumeroParcela == 1 || AnuidadeProfissional != null && AnuidadeProfissional.ParcelaEstaPaga(NumeroParcela - 1));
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

            if (Guias.Any() && Guias.Any(x => x.Exercicio != AnuidadeProfissional?.Ano))
                AdicionarQuebraDeRegra($"Existe guia(s) vinculada(s) que não são do exercício {AnuidadeProfissional?.Ano}!");

            return EhValido;
        }

        public AnuidadeProfissionalParcela MontarParcelaDoConfea(decimal valorAnuidade)
        {
            return new AnuidadeProfissionalParcela
            {
                DataPagamento = Today,
                DataVencimento = Today,
                NumeroParcela = 1,
                ValorPago = valorAnuidade,
                SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Recebida,
                SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_PELO_CONFEA,
                SituacaoValorID = ESituacaoAnuidade.ATIVA
            };
        }

        public List<AnuidadeProfissionalParcela> MontarParcelasPorSolicitacaoDeBaixaDeAnuidade(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            return solicitacaoBaixaAnuidade.Parcelas.Where(p => p.SituacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcela.ATIVA).Select(x => new AnuidadeProfissionalParcela
            {
                DataVencimento = x.DataVencimento,
                NumeroParcela = x.NumeroParcela,
                SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade,
                SituacaoValorID = ESituacaoAnuidade.ATIVA
            }).ToList();
        }

        public AnuidadeProfissionalParcela MontaParcelaSistemaLegado(BoletoGaleraPoco boletoGalera)
        {
            return new AnuidadeProfissionalParcela
            {
                DataPagamento = boletoGalera.Retorno?.DataPagamento,
                DataVencimento = boletoGalera.Vencimento.Value,
                NumeroParcela = !boletoGalera.Parcela.HasValue || boletoGalera.Parcela.Value == 0 ? 1 : boletoGalera.Parcela.Value,
                ValorPago = boletoGalera.Retorno?.ValorPago ?? 0,
                NossoNumero = boletoGalera.NossoNumero,
                SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Recebida,
                SituacaoValorID = ESituacaoAnuidade.ATIVA
            };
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

        internal void BaixarManualPelaDividaAtiva(decimal valorPago, DateTime dataPagamento, string observacao, int usuarioID)
        {
            NossoNumero = observacao;
            BaixarManual(usuarioID, dataPagamento, valorPago);
        }

        internal void VerificaSePodeRealizarBaixaManual()
        {
            if (SituacaoValorID != ESituacaoAnuidade.ATIVA)
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} não está ativa!");

            if (string.IsNullOrEmpty(NossoNumero) && !BoletoID.HasValue)
                AdicionarQuebraDeRegra($"Não é permitido realizar baixa manual da parcela nº {NumeroParcela}, pois o boleto ainda não foi gerado!");
        }

        internal void BaixarManual(int usuarioID, DateTime dataPagamento, decimal valorPago)
        {
            if (!PodeRealizarBaixaManual) return;

            VerificaSePodeRealizarBaixaManual();
            if (!EhValido) return;

            ValorPago = valorPago;
            DataPagamento = dataPagamento;
            DataPagamentoBaixaManual = Now;
            DataValidadePagamentoBaixaManual = Today.AddDays(QuantidadeDiasValidadeBaixa);
            UsuarioIDDataPagamentoBaixaManual = usuarioID;
            SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_MANUAL;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void BaixarPorSolicitacao(DateTime dataPagamento, decimal valorPago)
        {
            if (!PodeRealizarBaixaPorSolicitacao)
            {
                EhValido = false;
                AdicionarMensagem($"A parcela n° {NumeroParcela} não pode ser baixada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            ValorPago = valorPago;
            DataPagamento = dataPagamento;
            UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_POR_SOLICITAÇÃO;
            AnuidadeProfissional.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(UsuarioLogado.UsuarioID);
        }

        internal void BaixarPorRetornoAutomatico(int usuarioID)
        {
            VerificaSePodeSerBaixadaPorRetornoBancario();
            if (!EhValido) return;

            var guiasDaParcelaAtiva = AnuidadeProfissional.Titulo.ObterGuiasAtivasPorExercicioEParcela(AnuidadeProfissional.Ano, NumeroParcela).Where(g => g.Valor > 0); 
            var listaMovimento = new List<TituloMovimento>();

            foreach (var guia in guiasDaParcelaAtiva.Where(g => g.Movimentos.Any(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
                listaMovimento.AddRange(guia.Movimentos.Where(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO));

            if (!listaMovimento.Any())
            {
                AdicionarQuebraDeRegra($"Não foi possível obter os pagamentos do profissional {AnuidadeProfissional.ProfissionalSistema.Nome} referente a parcela n° {NumeroParcela}!");
                return;
            }

            SituacaoBaixaValorID = ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO;
            DataPagamento = listaMovimento.OrderBy(m => m.DataPagamento).Last().DataPagamento;
            ValorPago = guiasDaParcelaAtiva.Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto);
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
            AnuidadeProfissional.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioID);
        }

        internal bool ValidarBaixaManual()
        {
            if (DataPagamento == null || DataPagamento == MinValue)
            {
                AdicionarMensagem("Informe a data de pagamento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            if (UsuarioIDDataPagamentoBaixaManual == null || UsuarioIDDataPagamentoBaixaManual <= 0)
            {
                AdicionarMensagem("Informe o  usuário da baixa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (ValorPago <= 0)
            {
                AdicionarMensagem("Informe o valor do pagamento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (DataPagamentoBaixaManual == null || DataPagamentoBaixaManual == MinValue)
            {
                AdicionarMensagem("Informe a data da baixa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (DataValidadePagamentoBaixaManual == null || DataValidadePagamentoBaixaManual == MinValue)
            {
                AdicionarMensagem("Informe a data de validade da baixa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (DataPagamento > Today)
            {
                AdicionarMensagem($"A Data de Pagamento não pode ser maior que {Today.ToShortDateString()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (DataValidadePagamentoBaixaManual.HasValue && DataPagamentoBaixaManual.HasValue &&
                DataValidadePagamentoBaixaManual.Value.Date.Subtract(DataPagamentoBaixaManual.Value.Date).Days !=
                QuantidadeDiasValidadeBaixa)
            {
                AdicionarMensagem("Data de validade da baixa não confere com a configurada no sistema!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public void EstaComSituacao(ESituacaoAnuidade situacaoAnuidade)
        {
            if (SituacaoValorID == situacaoAnuidade) return;

            AdicionarQuebraDeRegra($"Parcela está {SituacaoValorID.Descricao()}!");
        }

        public void VerificaSePodeEnviarParcelaAoConfea()
        {
            if (SituacaoEnvioRecebimentoValorID != ESituacaoEnvioRecebimento.Pendente)
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} não pode ser atualizada pois a situação do envio/recebimento é {SituacaoEnvioRecebimentoValorID.Descricao()}!");
            
        }

        public void VerificaSePodeSerBaixadaPorRetornoBancario()
        {
            if (SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela}já foi Baixada!");

            if (!AnuidadeProfissional.Titulo.GuiasAtivas.Any(g => g.Exercicio == AnuidadeProfissional.Ano && g.NumeroParcela == NumeroParcela && g.Valor > 0))
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} não pode ser baixada pois não possui guias com valor maior que {0:C}!");

            if (!AnuidadeProfissional.Titulo.GuiasAtivas.Where(g => g.NumeroParcela == NumeroParcela && g.Exercicio == AnuidadeProfissional.Ano && g.Valor > 0).All(g => g.Boleto != null && g.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO))
                AdicionarQuebraDeRegra($"A parcela nº {NumeroParcela} não pode ser baixada pois algumas guias não possuem boleto ou os boletos não estão com a situação { ESituacaoBoleto.BAIXADO_AUTOMÁTICO.Descricao()}!");
        }

        internal void ConfiguraBaixaAutomaticaPorBoleto(int usuarioID)
        {
            if (Boleto == null || Boleto.SituacaoValorID != ESituacaoBoleto.BAIXADO_AUTOMÁTICO || SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO) return;

            ValorPago = Boleto.GuiasAtivasPorParcela(NumeroParcela).Where(t => t.Exercicio == AnuidadeProfissional.Ano).Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto);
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

        internal void AdicionarGuia(Guia guia, int usuarioID)
        {

            Guias.Add(guia);
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        internal void VincularBoletoSegundaVia(Boleto boleto, int usurioID)
        {
            if (BoletoID == boleto.BoletoID) return;

            foreach (var guia in boleto.Guias.Where(x => x.Exercicio == AnuidadeProfissional.Ano && x.NumeroParcela == NumeroParcela))
                Guias.Add(guia);

            Boleto = boleto;

            AtribuirDataEUsuarioDeAtualizacao(usurioID);
        }

        public bool PodeSerBaixadaPorRetornoBancario => SituacaoBaixaValorID != ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO
                                                        && AnuidadeProfissional.Titulo != null
                                                        && AnuidadeProfissional.Titulo.GuiasAtivas.Any(g => g.Exercicio == AnuidadeProfissional.Ano && g.NumeroParcela == NumeroParcela && g.Valor > 0)
                                                        && AnuidadeProfissional.Titulo.GuiasAtivas.Where(g => g.Exercicio == AnuidadeProfissional.Ano && g.NumeroParcela == NumeroParcela && g.Valor > 0).All(g => g.Boleto != null && g.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO);

        internal void AtribuirSituacaoUsuarioDataAtualizacao(ESituacaoAnuidade situacaoAnuidade, int usuarioID)
        {
            if (SituacaoValorID == situacaoAnuidade) return;

            SituacaoValorID = situacaoAnuidade;
            AtribuirDataEUsuarioDeAtualizacao(usuarioID);
        }

        private void AtribuirDataEUsuarioDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}