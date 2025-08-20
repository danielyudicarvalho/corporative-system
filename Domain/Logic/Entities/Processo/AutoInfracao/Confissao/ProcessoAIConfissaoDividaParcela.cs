namespace Domain.Logic.Entities.Processo.AutoInfracao.Confissao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Financeiro;
    using Financeiro.Boleto;
    using Galera.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoAIConfissaoDividaParcela : BaseEntity
    {
        private const int _prazoDiasEncaminhaDividaAtiva = 1;

        public ProcessoAIConfissaoDividaParcela()
        {
        }

        public ProcessoAIConfissaoDividaParcela(List<Guia> guias, int usuarioID)
        {
            Numero = guias.First().NumeroParcela;
            Valor = guias.Sum(x => x.Valor);
            DataVencimento = guias.First().DataVencimento;
            ConfigurarDataUsuarioSituacaoCadastro(usuarioID);

            foreach (var guia in guias) Guias.Add(guia);
        }

        public int ProcessoAIConfissaoDividaParcelaID { get; set; }
        public int ProcessoAIConfissaoDividaID { get; set; }
        public int? ParcelaSubstitutaID { get; set; }
        public int Numero { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataVencimento { get; set; }
        public decimal? ValorPago { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string NossoNumero { get; set; }
        public int? BoletoID { get; set; }
        public ESituacaoProcessoAIConfissaoDivida SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAIConfissaoDivida ConfissaoDivida { get; set; }
        public virtual Boleto Boleto { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProcessoAIConfissaoDividaParcela ParcelaSubstituta { get; set; }

        public virtual ICollection<ProcessoAIConfissaoDividaParcela> ParcelasSubstituidas { get; set; } = new List<ProcessoAIConfissaoDividaParcela>();
        public virtual ICollection<Guia> Guias { get; set; } = new List<Guia>();

        public DateTime DataEncaminharParaDividaAtiva => DataVencimento.AddDays(_prazoDiasEncaminhaDividaAtiva);
        public bool ParcelaEstaPaga => DataPagamento.HasValue && ValorPago > 0;
        public bool PagouValorMenorQueValorDoBoleto => DataPagamento.HasValue && BoletoID.HasValue && ValorPago < Boleto?.Valor;
        public bool ParcelaEstaAtrasada => !DataPagamento.HasValue && DataVencimento < Today;
        public bool PodeAlterarNossoNumeroOuInformarQuitacao => SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
            && ConfissaoDivida.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
            && (!string.IsNullOrEmpty(NossoNumero) || BoletoID.HasValue)
            && !Guias.Any()
            && !DataPagamento.HasValue;
        public bool PodeGerarSegundaViaBoleto => (DataVencimento.Date < Today && !BoletoID.HasValue || BoletoID.HasValue && Boleto.DataVencimento.Date < Today)
            && SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
            && ConfissaoDivida.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
            && !DataPagamento.HasValue;
        public bool PodeImprimirBoleto => BoletoID.HasValue
            && Boleto.DataVencimento.Date >= Today
            && Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE
            && SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
            && !DataPagamento.HasValue;

        public bool PodeGerarBoleto => Guias.Any() && ConfissaoDivida.ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.EM_PAGAMENTO
            && ConfissaoDivida.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
            && ConfissaoDivida.ProcessoAdmDocumentoID.HasValue
            && ConfissaoDivida.ProcessoAdmDocumento.AssinaturasAtivas.Any()
            && SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO;

        public bool BoletoEstaSubstituido()
        {
            return BoletoID.HasValue && Boleto.SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO;
        }

        public bool BoletoEstaGeradoENaoVinculado()
        {
            return !BoletoID.HasValue && Guias.Any(x => x.BoletoID.HasValue);
        }

        public void ConfigurarDataUsuarioSituacaoCadastro(int usuarioID)
        {
            if (ProcessoAIConfissaoDividaParcelaID > 0) return;

            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.ATIVO;
        }

        public void ValidarNossoNumero()
        {
            if (string.IsNullOrEmpty(NossoNumero) && !DataPagamento.HasValue)
                AdicionarQuebraDeRegra("Informe o Nosso Número da parcela!");

            if (ConfissaoDivida.Parcelas.Count(x => x.NossoNumero == NossoNumero) > 1)
                AdicionarQuebraDeRegra($"A parcela com o nosso número {NossoNumero} foi informada mais de uma vez!");
        }

        public override bool EstadoValido()
        {
            if (Numero <= 0)
            {
                AdicionarQuebraDeRegra("Informe o Número da Parcela!");
                return false;
            }

            if (Numero > (int)ELimiteParcelaConfissaoDivida.Máximo)
            {
                AdicionarQuebraDeRegra($"A parcela não pode ser superior a {(int)ELimiteParcelaConfissaoDivida.Máximo}!");
                return false;
            }

            if (Valor <= 0)
            {
                AdicionarQuebraDeRegra("Informe o Valor da Parcela!");
                return false;
            }

            if (DataVencimento == MinValue)
            {
                AdicionarQuebraDeRegra("Informe a Data de Vencimento da parcela!");
                return false;
            }

            if (SituacaoValorID == 0)
            {
                AdicionarQuebraDeRegra("Informe a situação!");
                return false;
            }

            if (DataCadastro == MinValue)
            {
                AdicionarQuebraDeRegra("Informe a data de cadastro!");
                return false;
            }

            if (UsuarioCadastroID == 0)
            {
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");
                return false;
            }

            if (ConfissaoDivida.Parcelas.Count(x => x.Numero == Numero) > 1)
            {
                AdicionarQuebraDeRegra($"A parcela número {Numero} foi informada mais de uma vez!");
                return false;
            }

            return true;
        }

        public void AtribuirSituacao(ESituacaoProcessoAIConfissaoDivida situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        public void AlterarNossoNumero(ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela, int usuarioID)
        {
            if (SituacaoValorID != ESituacaoProcessoAIConfissaoDivida.ATIVO) return;

            AtribuirSituacao(ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO, usuarioID);
            processoAIConfissaoDividaParcelaTela.ParcelaSubstitutaID = ProcessoAIConfissaoDividaParcelaID;
            processoAIConfissaoDividaParcelaTela.ConfigurarDataUsuarioSituacaoCadastro(usuarioID);
            ConfissaoDivida.Parcelas.Add(processoAIConfissaoDividaParcelaTela);
            ConfissaoDivida.Valor -= Valor;
            ConfissaoDivida.Valor += processoAIConfissaoDividaParcelaTela.Valor;
        }

        public void InformarQuitacaoBoletoECrea(int usuarioID)
        {
            InformarQuitacao(usuarioID, null);
        }

        public void InformarQuitacao(int usuarioID, BoletoRetornoGaleraPoco retornoBancario)
        {
            if (SituacaoValorID != ESituacaoProcessoAIConfissaoDivida.ATIVO) return;

            if (DataPagamento.HasValue)
            {
                EhValido = false;
                AdicionarMensagem($"A quitação da parcela {Numero} com o nosso número {NossoNumero} já foi realizada!", ETipoMensagem.INFORMATIVO);
                return;
            }

            if (BoletoID.HasValue)
            {
                if (Boleto.SituacaoValorID != ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                {
                    AdicionarQuebraDeRegra($"Não é permitido informar a quitação da parcela {Numero} com o nosso número {NossoNumero}, pois o boleto não está {ESituacaoBoleto.BAIXADO_AUTOMÁTICO.Descricao()}!");
                    return;
                }

                ValorPago = Boleto.Guias.Sum(g => g.ValorPagoComArquivoDeRetornoSemDesconto);
                DataPagamento = Boleto.Guias.Select(g => g.DataPagamentoArquivoDeRetorno).Max();
            }
            else
            {
                if (retornoBancario == null)
                {
                    AdicionarQuebraDeRegra($"Não é permitido informar a quitação da parcela {Numero} com o nosso número {NossoNumero}, pois o boleto do Sistema Legado</stron> não possui retorno bancário!");
                    return;
                }

                ValorPago = retornoBancario.ValorPago;
                DataPagamento = retornoBancario.DataPagamento;
            }

            if (ValorPago <= 0 || !DataPagamento.HasValue || DataPagamento == MinValue)
            {
                AdicionarQuebraDeRegra($"Não foi possível obter o  Valor Pago ou a Data de Pagamento da parcela {Numero} com o nosso número {NossoNumero}!");
                return;
            }

            ConfissaoDivida.TotalParcelaPaga = ConfissaoDivida.ObterTotalDeParcelasPagas();

            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        public void SubstituirParcelaAposGerarSegundaViaBoleto(Boleto novoBoleto, int usuarioID)
        {
            if (SituacaoValorID != ESituacaoProcessoAIConfissaoDivida.ATIVO) return;

            AtribuirSituacao(ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO, usuarioID);
            var novaParcela = new ProcessoAIConfissaoDividaParcela
            {
                DataCadastro = Now,
                DataVencimento = DataVencimento,
                NossoNumero = novoBoleto.NossoNumero,
                Numero = Numero,
                SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.ATIVO,
                UsuarioCadastroID = usuarioID,
                Boleto = novoBoleto,
                BoletoID = novoBoleto.BoletoID,
                ParcelaSubstituta = this,
                ParcelaSubstitutaID = ProcessoAIConfissaoDividaParcelaID,
                Valor = novoBoleto.Valor
            };
            ConfissaoDivida.Parcelas.Add(novaParcela);
            ConfissaoDivida.Valor -= Valor;
            ConfissaoDivida.Valor += novaParcela.Valor;
        }

        public void VerificaSePodeGerarSegundaViaBoleto()
        {
            if (!BoletoID.HasValue && DataVencimento >= Today)
            {
                AdicionarQuebraDeRegra("Só é permitido emitir 2ª via de parcelas vencidas!");
                return;
            }

            if (DataPagamento.HasValue)
                AdicionarQuebraDeRegra("Só é permitido emitir 2ª via de parcelas que não tenham sido pagas!");
        }

        public void VerificaSePodeAlterarNossoNumero(ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela)
        {
            if (NossoNumero == processoAIConfissaoDividaParcelaTela.NossoNumero)
            {
                AdicionarQuebraDeRegra($"Para realizara a alteração, informe um Nosso Número diferente do já cadastrado {NossoNumero}!");
                return;
            }

            if (ConfissaoDivida.QuantidadeParcela > 1 && ConfissaoDivida.ParcelasAtivas.Any(p =>
                p.Numero > processoAIConfissaoDividaParcelaTela.Numero && p.DataVencimento < processoAIConfissaoDividaParcelaTela.DataVencimento))
            {
                AdicionarQuebraDeRegra("Não é permitido informar Data de Vencimento maior que a da próxima parcela!");
                return;
            }

            if (DataPagamento.HasValue)
            {
                AdicionarQuebraDeRegra($"Não é permitido alterar o Nosso Número da parcela {Numero}, pois a mesma já foi quitada!");
                return;
            }
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoProcessoAIConfissaoDivida.ATIVO) return;

            SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO;

            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        public void AtualizarBoletoSubstiuido(int usuarioID)
        {
            if (!BoletoEstaSubstituido() || ParcelaEstaPaga) return;

            var boletoValido = Boleto.Guias.FirstOrDefault()?.Titulo.ObterGuiasAtivasPorParcela(Numero).FirstOrDefault()?.Boleto;

            if (boletoValido == null) return;

            InformarBoleto(boletoValido);
            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        public void AtualizarBoletoGeradoNaoVinculado(int usuarioID)
        {
            if (!BoletoEstaGeradoENaoVinculado()) return;

            var boleto = Guias.FirstOrDefault()?.Boleto;

            if (boleto == null) return;

            InformarBoleto(boleto);
            AtribuirUsuarioDataDeAtualizacao(usuarioID);
        }

        private void InformarBoleto(Boleto boleto)
        {
            NossoNumero = boleto.NossoNumero;
            BoletoID = boleto.BoletoID;
        }
        private void AtribuirUsuarioDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}