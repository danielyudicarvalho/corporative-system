namespace Domain.Logic.Services.Financeiro.Boleto
{
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class BoletoService
    {
        /// <summary>
        /// Se a 2ª via for gerada com sucesso o retorno será o novo boleto, caso contrário será o mesmo boleto informado
        /// </summary>
        /// <param name="boletoID"></param>
        /// <param name="usuarioLogado"></param>
        /// <returns></returns>
        public Boleto GerarSegundaVia(int boletoID, UsuarioLogado usuarioLogado)
        {
            return GerarSegundaVia(boletoID, usuarioLogado, null);
        }

        /// <summary>
        /// Se a 2ª via for gerada com sucesso o retorno será o novo boleto, caso contrário será o mesmo boleto informado
        /// </summary>
        /// <param name="boletoID"></param>
        /// <param name="usuarioLogado"></param>
        /// <param name="dataVencimento"></param>
        /// <returns></returns>
        public Boleto GerarSegundaVia(DateTime dataVencimento, int boletoID, UsuarioLogado usuarioLogado)
        {
            return GerarSegundaVia(boletoID, usuarioLogado, dataVencimento);
        }

        private Boleto GerarSegundaVia(int boletoID, UsuarioLogado usuarioLogado, DateTime? dataVencimento)
        {
            var boletoAtual = ObterPorID(boletoID);
            if (!boletoAtual.EhValido) return boletoAtual;

            boletoAtual.VerificaSeUsuarioPodeImprimirOuGerarSegundaViaBoleto(usuarioLogado);
            if (!boletoAtual.EhValido) return boletoAtual;

            if (dataVencimento.HasValue)
                boletoAtual.VerificaSePodeGerarSegundaVia(dataVencimento.Value);
            else
                boletoAtual.VerificaSePodeGerarSegundaVia();

            if (boletoAtual.EhValido && boletoAtual.FoiGeradoPeloAutoDeInfracao())
                VerificaSePodeGerarSegundaViaDoBoletoDeAutoDeInfracao(boletoAtual, usuarioLogado);

            if (!boletoAtual.EhValido) return boletoAtual;

            var novasGuias = boletoAtual.CopiarGuiasParaGerar2Via(usuarioLogado.UsuarioID);

            CalcularNovoValorCasoCriterioSejaExercicioAnterior(novasGuias, boletoAtual);
            if (!boletoAtual.EhValido) return boletoAtual;

            var guiaInpc = GerarNovaGuiaInpc(usuarioLogado.UsuarioID, novasGuias, boletoAtual);
            if (!guiaInpc.EhValido)
            {
                boletoAtual.AdicionarQuebrasDeRegra(guiaInpc.ObterMensagens());
                return boletoAtual;
            }

            if (guiaInpc.Valor > 0) novasGuias.Add(guiaInpc);

            var novoBoleto = NovoBoletoSegundaVia(boletoAtual, novasGuias, ObtemDataVencimento(boletoAtual.Guias.First(g => g.EhGuiaPrincipal).CriterioCobranca, dataVencimento), usuarioLogado.UsuarioID);
            if (!novoBoleto.EhValido)
            {
                boletoAtual.AdicionarQuebrasDeRegra(novoBoleto.ObterMensagens());
                return boletoAtual;
            }

            boletoAtual.Guias.First().Titulo.AdicionarGuiasESubstituirAsAnterioresParaBoletoDeSegundaVia(novoBoleto, usuarioLogado.UsuarioID);
            boletoAtual.Guias.First().Titulo.VerificaSeValoresDasGuiasOriginaisEstaoPresentesNasNovasGuias(novasGuias.First().NumeroParcela);
            if (!boletoAtual.Guias.First().Titulo.EhValido)
            {
                boletoAtual.AdicionarQuebrasDeRegra(boletoAtual.Guias.First().Titulo.ObterMensagens());
                return boletoAtual;
            }

            novoBoleto.CopiarCamposBoletoSubstituido(boletoAtual);

            if (repository.Inserir(novoBoleto))
                novoBoleto.AdicionarMensagemDeSucesso($"2ª via do boleto {boletoAtual.NossoNumero} gerada com sucesso!");
            else
                novoBoleto.AdicionarQuebraDeRegra("Não foi possível gerar a 2ª via do boleto {boletoAtual.NossoNumero}!");

            return novoBoleto;
        }
        private void CalcularNovoValorCasoCriterioSejaExercicioAnterior(List<Guia> novasGuias, Boleto boletoAtual)
        {
            if (novasGuias.All(x => x.CriterioCobranca.AnoReferencia >= Today.Year)
                || novasGuias.Any(guia => TipoCriterioDasNovasGuiasSaoDeProcessoDeAutoDeInfracao(guia.CriterioCobranca.ETipoCriterioCobranca))) return;

            foreach (var guia in novasGuias.Where(x => x.Valor > 0 && x.Valor == x.CriterioCobranca.Valor && x.CriterioCobranca.AnoReferencia < Today.Year))
            {
                CalcularEValidarNovoValorParaCriterioDeExercicioAnterior(guia);
                if (guia.EhValido) continue;

                boletoAtual.AdicionarQuebrasDeRegra(guia.ObterMensagens());
            }
        }
        private void CalcularEValidarNovoValorParaCriterioDeExercicioAnterior(Guia guia)
        {
            var criterio = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)guia.CriterioCobranca.TipoCriterioCobrancaID, Today.Year);
            if (criterio == null)
            {
                guia.AdicionarQuebraDeRegra($"Critério {guia.CriterioCobranca?.TipoCriterioCobranca?.Descricao} não foi configurado para o exercício {Today.Year}!");
                return;
            }

            if (criterio.Valor == null)
            {
                guia.AdicionarQuebraDeRegra($"Critério {guia.CriterioCobranca?.TipoCriterioCobranca?.Descricao} não possui valor configurado!");
                return;
            }

            if (guia.Valor > criterio.Valor)
            {
                guia.AdicionarQuebraDeRegra($"O valor ({criterio.Valor:C}) do critério não pode ser menor que o valor ({guia.Valor:C}) da guia!");
                return;
            }

            guia.Valor = criterio.Valor.Value;
            guia.CriterioCobranca = criterio;
            guia.CriterioCobrancaID = criterio.CriterioCobrancaID;
        }
        private void GerarNovaGuiaINPCNovoBoleto(ref List<Guia> guias, ref Boleto boleto, int usuarioID)
        {
            var guiaInpc = GerarNovaGuiaInpc(usuarioID, guias, null);
            if (!guiaInpc.EhValido)
            {
                boleto.AdicionarQuebrasDeRegra(guiaInpc.ObterMensagens());
                return;
            }

            if (guiaInpc.Valor <= 0) return;

            guiaInpc.Titulo.Saldo += guiaInpc.Valor;
            guias.Add(guiaInpc);
        }
        private Boleto NovoBoletoSegundaVia(Boleto boletoAtual, ICollection<Guia> novasGuias, DateTime dataVencimento, int usuarioID)
        {
            return GerarBoletoAtribuindoGuias(boletoAtual.BloqueiaImpressaoManutencao, boletoAtual.BloqueiaSegundaViaManutencao, boletoAtual.PagadorPessoa, novasGuias.ToList(), dataVencimento, boletoAtual.Mensagem, boletoAtual.ObterMensagemCriterioParaGerar2Via(), usuarioID);
        }
        private Guia GerarNovaGuiaInpc(int usuarioID, List<Guia> novasGuias, Boleto boletoAtual)
        {
            var guiaINPC = new Guia();

            //TFS 4108 - Remover inpc da geração da 2ª de boleto de processo de auto de infração
            if (novasGuias.Any(guia => TipoCriterioDasNovasGuiasSaoDeProcessoDeAutoDeInfracao(guia.CriterioCobranca.ETipoCriterioCobranca))) return guiaINPC;

            var acrescimoDecrescimo = novasGuias.FirstOrDefault(g => g.CriterioCobranca.AcrescimosDecrescimos.Any(ac => ac.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Recalculo_INPC))
                ?.CriterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ac => ac.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Recalculo_INPC);

            if (acrescimoDecrescimo == null) return guiaINPC;

            acrescimoDecrescimo.VerificaSePossuiCriterioENaturezaFinanceira();
            if (!acrescimoDecrescimo.EhValido)
            {
                guiaINPC.AdicionarQuebrasDeRegra(acrescimoDecrescimo.ObterMensagens());
                return guiaINPC;
            }

            var somaGuias = novasGuias.Sum(x => x.Valor - (x.ValorDesconto ?? 0) + (x.ValorMulta ?? 0) + (x.ValorJuros ?? 0));
            var valorInpc = _inpcService.CalcularINPC(novasGuias.First().DataVencimento, Today, somaGuias);

            if (valorInpc == 0 && boletoAtual?.GuiasComSituacao(ESituacaoGuia.ATIVO)?.FirstOrDefault(g => g.EhINPC) != null)
                valorInpc = boletoAtual.GuiasComSituacao(ESituacaoGuia.ATIVO).FirstOrDefault(g => g.EhINPC)?.Valor ?? 0;

            if (valorInpc > 0)
            {
                guiaINPC = new Guia(usuarioID, valorInpc, acrescimoDecrescimo.Criterio.AnoReferencia, acrescimoDecrescimo.Criterio, acrescimoDecrescimo.NaturezaFinanceira, novasGuias.First().DataVencimento, novasGuias.First().NumeroParcela, EFormaPagamento.Boleto_Bancário)
                {
                    TituloID = novasGuias.First().Titulo.TituloID,
                    Titulo = novasGuias.First().Titulo
                };
            }

            return guiaINPC;
        }
        private void VerificaSePodeGerarSegundaViaDoBoletoDeAutoDeInfracao(Boleto boleto, UsuarioLogado usuarioLogado)
        {
            if (!boleto.FoiGeradoPeloAutoDeInfracao()) return;

            var autoInfracao = boleto.Guias.First().Titulo.AutosInfracao.First();
            autoInfracao.ValidaSituacaoEPrazoParaGerarBoleto(usuarioLogado);
            if (autoInfracao.EhValido) return;

            boleto.AdicionarQuebrasDeRegra(autoInfracao.ObterMensagens());
        }
        private bool TipoCriterioDasNovasGuiasSaoDeProcessoDeAutoDeInfracao(ETipoCriterioCobranca tipoCriterioCobranca)
        {
            return new[]
            {
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_B________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_B________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_C________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_C________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_D________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_D________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_E________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_E________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_A________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_A________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_B________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_B________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_C________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_C________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_D________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_D________Grau_Máximo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_E________Grau_Mínimo,
                ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_E________Grau_Máximo
            }.Contains((ETipoCriterioCobrancaProcessoAutoInfracao)tipoCriterioCobranca);
        }
    }
}