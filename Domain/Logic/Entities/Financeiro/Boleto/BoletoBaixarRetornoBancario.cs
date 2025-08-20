namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using BancoBrasil;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using System;
    using System.Linq;

    public partial class Boleto
    {
        public bool PodeSerBaixadoPorRetornoBancario()
        {
            return DataTransmissaoCaixa.HasValue
                && BeneficiarioContaBancaria.BancoID == (int)EBanco.BANCO_DO_BRASIL_S__________A__________
                && new[] { ESituacaoBoleto.PENDENTE, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE, ESituacaoBoleto.BAIXADO_MANUAL }.Contains(SituacaoValorID);
        }

        internal void BaixarPorArquivoRetorno(ArquivoRetornoCaixa arquivoRetorno, int usuarioID)
        {
            VerificaSePodeSerBaixadoPorRetornoBancario(arquivoRetorno.ObterSituacaoTituloMovimento(), arquivoRetorno.ObterDataDeCredito());
            if (!EhValido) return;

            RealizarOperacoesSeBoletoEstiverCanceladoOuSubstituido(usuarioID);
            if (!EhValido) return;

            CriarMovimentosPorRetornoBancario(arquivoRetorno, null, usuarioID);
            if (!EhValido) return;

            AtribuirSituacaoAposBaixaPorRetornoBancario(arquivoRetorno.ObterValorPago(), (ESituacaoBoleto)arquivoRetorno.ObterSituacaoTituloMovimento(), usuarioID);
            AtualizarSaldoTituloAposBaixaPorRetornoBancario(arquivoRetorno.ObterValorPago(), arquivoRetorno.ObterDataDeCredito(), usuarioID);
        }

        internal void AtribuirExecutouRotinaAposBaixa(EBoleano executouRotinaAposBaixa, int usuarioID)
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoBoleto.BAIXADO_AUTOMÁTICO, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE });
            if (!EhValido) return;

            ExecutouRotinaAposBaixa = Convert.ToBoolean(executouRotinaAposBaixa);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            AdicionarHistorico(new BoletoHistorico(ExecutouRotinaAposBaixa, usuarioID));
        }

        internal void BaixarPorRetornoBoletoDetalheBancoBrasil(BoletoBancoBrasilDetalhe boletoDetalhe, int usuarioID)
        {
            if (boletoDetalhe == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o detalhe do retorno bancário!");
                return;
            }

            boletoDetalhe.VerificaSePoseSerUtilizadoParaBaixarBoleto();
            if (!boletoDetalhe.EhValido)
            {
                AdicionarQuebrasDeRegra(boletoDetalhe.ObterMensagens());
                return;
            }

            VerificaSePodeSerBaixadoPorRetornoBancario(boletoDetalhe.ObterSituacaoTituloMovimento(), boletoDetalhe.ObterDataCredito());
            if (!EhValido) return;

            RealizarOperacoesSeBoletoEstiverCanceladoOuSubstituido(usuarioID);
            if (!EhValido) return;

            CriarMovimentosPorRetornoBancario(null, boletoDetalhe, usuarioID);
            if (!EhValido) return;

            boletoDetalhe.ConfigurarCamposInsercao(usuarioID);
            AtribuirSituacaoAposBaixaPorRetornoBancario(boletoDetalhe.ObterValorPagoPeloSacado(), (ESituacaoBoleto)boletoDetalhe.ObterSituacaoTituloMovimento(), usuarioID);
            AtualizarSaldoTituloAposBaixaPorRetornoBancario(boletoDetalhe.ObterValorPagoPeloSacado(), boletoDetalhe.ObterDataCredito(), usuarioID);
            boletoDetalhe.BoletoBB?.MarcarComoProcessadoAposLiquidacao(usuarioID);
        }

        private void VerificaSePodeSerBaixadoPorRetornoBancario(ESituacaoTituloMovimento situacaoTituloMovimento, DateTime dataCredito)
        {
            if (SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
            {
                if (situacaoTituloMovimento == ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                {
                    AdicionarQuebraDeRegra($"O boleto {NossoNumero} já foi {ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO.Descricao()}!");
                    return;
                }

                if (Guias.All(g => g.FoiBaixadaComSituacaoComDataCredito(dataCredito, ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
                    AdicionarQuebraDeRegra($"O boleto {NossoNumero} já foi {ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO.Descricao()} com a data de crédito {dataCredito.DateToStr()}!");

                return;
            }

            if (situacaoTituloMovimento == ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE && SituacaoValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE)
                AdicionarQuebraDeRegra($"O boleto {NossoNumero} já foi {ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE.Descricao()}!");
        }
        private void RealizarOperacoesSeBoletoEstiverCanceladoOuSubstituido(int usuarioID)
        {
            if (!new[] { ESituacaoBoleto.CANCELADO, ESituacaoBoleto.SUBSTITUÍDO }.Contains(SituacaoValorID)) return;

            switch (SituacaoValorID)
            {
                case ESituacaoBoleto.CANCELADO:
                    AtivarBoletoGuiaTituloParaBaixarPorRetornoBancario(usuarioID);
                    break;
                case ESituacaoBoleto.SUBSTITUÍDO:
                    {
                        AtivarBoletoGuiaTituloParaBaixarPorRetornoBancario(usuarioID);
                        CancelarBoletoGuiaParaBaixarPorRetornoBancario(usuarioID);
                        break;
                    }
            }
        }
        private void AtivarBoletoGuiaTituloParaBaixarPorRetornoBancario(int usuarioID)
        {
            AtribuirSituacao(ESituacaoBoleto.PENDENTE, usuarioID);
            foreach (var guia in Guias) guia.AtivarGuiaAtivandoTitulo(usuarioID);
        }
        private void CancelarBoletoGuiaParaBaixarPorRetornoBancario(int usuarioID)
        {
            foreach (var guia in Guias.Where(g => g.BoletoSubstitutoID.HasValue && g.BoletoSubstituto.Guias.Any(gs => gs.SituacaoValorID == ESituacaoGuia.ATIVO)))
            {
                foreach (var segundaVia in guia.BoletoSubstituto.Guias)
                {
                    segundaVia.Cancelar(usuarioID);
                    if (segundaVia.EhValido) continue;

                    AdicionarQuebrasDeRegra(segundaVia.ObterMensagens());
                    return;
                }
            }
        }
        private void CriarMovimentosPorRetornoBancario(ArquivoRetornoCaixa arquivoRetorno, BoletoBancoBrasilDetalhe boletoDetalhe, int usuarioID)
        {
            var valorPagoPeloSacado = arquivoRetorno?.ObterValorPago() ?? boletoDetalhe.ObterValorPagoPeloSacado();
            Guia ultimaGuiaBaixada = null;

            foreach (var guia in Guias)
            {
                if (valorPagoPeloSacado <= 0) break;

                ultimaGuiaBaixada = guia;
                var valorDesconto = guia.ValorDesconto ?? 0;
                var novoValor = guia.Valor - valorDesconto;
                var valorPago = novoValor > valorPagoPeloSacado ? valorPagoPeloSacado : novoValor;
                var situacaoTituloMovimento = arquivoRetorno?.ObterSituacaoTituloMovimento() ?? boletoDetalhe.ObterSituacaoTituloMovimento();

                CriarMovimentoCancelamentoRetornoOnline(situacaoTituloMovimento, guia, usuarioID);
                if (!EhValido) return;

                CriarMovimentoValorPagoPorArquivoRetornoOuPorBoletoBancoBrasilDetalhe(boletoDetalhe, arquivoRetorno, guia, valorPago, usuarioID);
                if (!EhValido) return;

                valorPagoPeloSacado -= valorPago;
                if (valorDesconto == 0) continue;

                CriarMovimentoValorDescontoPorArquivoRetornoOuPorBoletoBancoBrasilDetalhe(boletoDetalhe, arquivoRetorno, guia, valorDesconto, usuarioID);
                if (!EhValido) return;
            }

            if (valorPagoPeloSacado <= 0 || ultimaGuiaBaixada == null) return;

            CriarMovimentoValorResidualPorArquivoRetornoOuPorBoletoBancoBrasilDetalhe(boletoDetalhe, arquivoRetorno, ultimaGuiaBaixada, valorPagoPeloSacado, usuarioID);
        }
        private void CriarMovimentoValorPagoPorArquivoRetornoOuPorBoletoBancoBrasilDetalhe(BoletoBancoBrasilDetalhe boletoDetalhe, ArquivoRetornoCaixa arquivoRetorno, Guia guia, decimal valorPago, int usuarioID)
        {
            var tituloMovimento = arquivoRetorno != null ? new TituloMovimento(valorPago, arquivoRetorno, guia, usuarioID) : new TituloMovimento(valorPago, boletoDetalhe, guia, usuarioID);

            if (arquivoRetorno != null)
                tituloMovimento.EstadoValidoBaixaPorArquivoRetorno();
            else
                tituloMovimento.EstadoValidoBaixaPorBoletoBancoBrasilDetalhe();

            if (tituloMovimento.EhValido)
            {
                guia.Movimentos.Add(tituloMovimento);
                return;
            }

            AdicionarQuebrasDeRegra(tituloMovimento.ObterMensagens());
        }
        private void CriarMovimentoCancelamentoRetornoOnline(ESituacaoTituloMovimento situacao, Guia guia, int usuarioID)
        {
            if (situacao != ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO || SituacaoValorID != ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE) return;

            var movimentoEstorno = guia.Movimentos.Where(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE && !m.MovimentosFilhos.Any()).ToList();
            if (!movimentoEstorno.Any()) return;

            foreach (var movimento in movimentoEstorno)
            {
                if(movimento.TituloMovimentoIDPai.HasValue || movimento.Valor == 0) continue;

                var tituloMovimento = movimento.ClonarParaEstorno(usuarioID);
                tituloMovimento.EstadoValidoEstorno();

                if (tituloMovimento.EhValido)
                {
                    guia.Movimentos.Add(tituloMovimento);
                    guia.Titulo.AdicionarSaldo(movimento.Valor, usuarioID);
                    continue;
                }

                AdicionarQuebrasDeRegra(tituloMovimento.ObterMensagens());
            }
        }
        private void CriarMovimentoValorDescontoPorArquivoRetornoOuPorBoletoBancoBrasilDetalhe(BoletoBancoBrasilDetalhe boletoDetalhe, ArquivoRetornoCaixa arquivoRetorno, Guia guia, decimal valorDesconto, int usuarioID)
        {
            var tituloMovimento = boletoDetalhe != null ? new TituloMovimento(valorDesconto, ETipoBaixaTitulo.Desconto, boletoDetalhe, guia, usuarioID) : new TituloMovimento(valorDesconto, ETipoBaixaTitulo.Desconto, arquivoRetorno, guia, usuarioID);
            tituloMovimento.EstadoValidoBaixaDescontoPorRetornoBancario();
            if (tituloMovimento.EhValido)
            {
                guia.Movimentos.Add(tituloMovimento);
                return;
            }

            AdicionarQuebrasDeRegra(tituloMovimento.ObterMensagens());
        }
        private void CriarMovimentoValorResidualPorArquivoRetornoOuPorBoletoBancoBrasilDetalhe(BoletoBancoBrasilDetalhe boletoDetalhe, ArquivoRetornoCaixa arquivoRetorno, Guia guia, decimal valorResidual, int usuarioID)
        {
            var tituloMovimento = arquivoRetorno != null ? new TituloMovimento(valorResidual, ETipoBaixaTitulo.Residual, arquivoRetorno, guia, usuarioID) : new TituloMovimento(valorResidual, ETipoBaixaTitulo.Residual, boletoDetalhe, guia, usuarioID);
            tituloMovimento.EstadoValidoBaixaResidualPorRetornoBancario();
            if (tituloMovimento.EhValido)
            {
                guia.Movimentos.Add(tituloMovimento);
                return;
            }

            AdicionarQuebrasDeRegra(tituloMovimento.ObterMensagens());
        }
        private void AtribuirSituacaoAposBaixaPorRetornoBancario(decimal valorPago, ESituacaoBoleto situacaoBoleto, int usuarioID)
        {
            if (Valor > valorPago)
            {
                if (SituacaoValorID == ESituacaoBoleto.PENDENTE) return;

                AtribuirSituacao(ESituacaoBoleto.PENDENTE, usuarioID);
                return;
            }

            AtribuirSituacao(situacaoBoleto, usuarioID);
        }
        private void AtualizarSaldoTituloAposBaixaPorRetornoBancario(decimal valorPago, DateTime dataCredito, int usuarioID)
        {
            Guias.First().Titulo.SubtrairSaldo(valorPago, usuarioID);

            if (!Guias.Any(g => g.PossuiMovimentoComTipoBaixaDataCredito(dataCredito, ETipoBaixaTitulo.Desconto))) return;

            var valorDesconto = Guias.Sum(g => g.ObterValorDescontoPorDataCredito(dataCredito));
            Guias.First().Titulo.SubtrairSaldo(valorDesconto, usuarioID);
        }
    }
}