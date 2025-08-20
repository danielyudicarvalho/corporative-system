namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Anuidade;
    using Anuidade.Cobranca;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using FluentDateTime;
    using RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ProfissionalSistema
    {
        private int _exercicioAtual;
        private int _exercicioAnterior;

        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalEnviadas => AnuidadesProfissionalValidas.Where(ap => ap.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Enviada || ap.ParcelasValidas.Any(p => p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Enviada));
        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalValidas => AnuidadesProfissional.Where(ap => ap.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalValidasNaoRecebidasDoConfea => AnuidadesProfissionalValidas.Where(ap => ap.SituacaoEnvioRecebimentoValorID != ESituacaoEnvioRecebimento.Recebida);
        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalValidasQueNaoEstaoNaDivida => AnuidadesProfissionalValidas.Where(x => !x.DividasAtivaValidasNaoArquivadasOuPrescritas.Any());
        public IEnumerable<AnuidadeProfissional> AnuidadesComSituacao(ESituacaoAnuidade situacao) => AnuidadesProfissional.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<AnuidadeCobranca> AnuidadeCobrancasValidas => AnuidadeCobrancas.Where(ca => !new[] { ESituacaoAnuidadeCobranca.CANCELADA, ESituacaoAnuidadeCobranca.ARQUIVADA }.Contains(ca.SituacaoValorID));
        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalRecebidas => AnuidadesProfissionalValidas.Where(ap => new[] { ESituacaoEnvioRecebimento.Recebida, ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade }.Contains(ap.SituacaoEnvioRecebimentoValorID));
        public IEnumerable<RecuperacaoCredito> RecuperacoesCreditoAnuidadeAtivas => RecuperacoesCreditoAtivas.Where(x => x.TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade);
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaAnuidade => TipoFormacaoCriterio == ETipoFormacaoCriterio.GRADUAÇÃO ? ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior : TipoFormacaoCriterio == ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO ? ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Técnico : 0;
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaAnuidadeRegistro => TipoFormacaoCriterio == ETipoFormacaoCriterio.GRADUAÇÃO ? ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Superior : TipoFormacaoCriterio == ETipoFormacaoCriterio.TÉCNICO_DE_NÍVEL_MÉDIO ? ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Técnico : 0;
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaAnuidadeRenegociacao => TipoCriterioCobrancaAnuidade == ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior ? ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Superior : TipoCriterioCobrancaAnuidade == ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Técnico ? ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Técnico : 0;
        public bool ExisteAnuidadePendenteDeTransmissao => AnuidadesProfissionalValidas.Any(ap => ap.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente || ap.ParcelasValidas.Any(p => p.DataPagamento.HasValue && p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente));
        public IEnumerable<AnuidadeProfissional> AnuidadesProfissionalValidasParaGerarCobranca => AnuidadesProfissionalValidas.Where(a => a.ObterDataQuePermiteEnviarParaDivida() <= Today
            && a.ObterDataVencimento().CalcularPrazoPrescricional() >= Today
            && a.TotalParcelas != a.TotalParcelasPagas
            && !new[] { ESituacaoEnvioRecebimento.Recebida, ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade }.Contains(a.SituacaoEnvioRecebimentoValorID)
            && a.ParcelasValidas.Any(p => p.ParcelaEstaAtrasada)
            && (a.Titulo == null || a.Titulo.AnuidadesProfissionalAtivas.All(ex => ex.ObterDataQuePermiteEnviarParaDivida() <= Today))
            && !AnuidadeCobrancasValidas.Any(ac => ac.ExerciciosAtivos.Any(e => e.Exercicio == a.Ano)));

        internal bool PossuiAnuidadeEmAbertoPorTipo(ETipoAnuidade tipoAnuidade)
        {
            return AnuidadesProfissionalValidas.Any(x => x.TipoAnuidadeValorID == tipoAnuidade && x.NaoQuitouNenhumaParcela);
        }

        internal bool PossuiPrimeiraAnuidadeEmAberto()
        {
            return AnuidadesProfissionalValidas.Any(x => x.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade && x.NaoQuitouNenhumaParcela);
        }

        internal bool PossuiAnuidadeDiferenteDeIntegralEmAberto()
        {
            return AnuidadesProfissionalValidas.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && !x.EhParcelamento && !x.QuitouTodasAsParcelas);
        }

        internal bool PossuiAnuidadeProporcionalDeInterrupEmAberto(int? exercicio)
        {
            return AnuidadesProfissionalValidas.Any(x => (!exercicio.HasValue || x.Ano <= exercicio) && x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção && !x.EhParcelamento && !x.QuitouTodasAsParcelas);
        }

        internal bool AnuidadeDoExercicioEstaRenegociadaSemPagamento(int exercicio)
        {
            return AnuidadesProfissionalValidas.Any(x => x.Ano == exercicio && x.Titulo != null && x.Titulo.EhRenegociacao && x.NaoQuitouNenhumaParcela);
        }

        internal bool AnuidadeDoExercicioEstaRenegociadaComPagamento(int exercicio)
        {
            return AnuidadesProfissionalValidas.Any(x => x.Ano == exercicio && x.Titulo != null && x.Titulo.EhRenegociacao && !x.NaoQuitouNenhumaParcela);
        }

        internal bool AnuidadeDoExercicioEstaPagaENaoTemBaixaManual(int ano)
        {
            return AnuidadesProfissionalValidas.Any(x => x.Ano == ano && x.QuitouTodasAsParcelas && x.ParcelasValidas.All(p => !p.EhBaixaManualECrea));
        }

        internal int QuantidadeDeExerciciosEmAbertoDiferenteDoExercicio(int exercicio)
        {
            //return AnuidadesProfissionalValidas.Count(x => !x.QuitouTodasAsParcelas && x.Ano != exercicio);
            return AnuidadesProfissionalValidas.Count(x => (x.NaoQuitouNenhumaParcela || x.ExisteParcelamentoEmAtraso) && x.Ano != exercicio);
        }

        internal void VerificaSePossuiDoisOuMaisExerciciosEmAbertoDiferenteDoExercicio(int exercicio)
        {
            if (QuantidadeDeExerciciosEmAbertoDiferenteDoExercicio(exercicio) <= 1) return;

            AdicionarQuebraDeRegra("O profissional possui dois ou mais exercícios em aberto!");
        }

        internal bool PossuiAnuidadeExercicioAnteriorEmAbertoGeradaPeloCrea(int ano)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.SituacaoEnvioRecebimentoValorID != ESituacaoEnvioRecebimento.Recebida && ap.Ano < ano 
                                                        && (ap.NaoQuitouNenhumaParcela || ap.ExisteParcelamentoEmAtraso));
        }


        internal bool PossuiAnuidadeExercicioAnteriorEmAbertoGeradaPeloCreaQueNaoEstaNaDividaAtiva(int ano)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.SituacaoEnvioRecebimentoValorID != ESituacaoEnvioRecebimento.Recebida && ap.Ano < ano
                                                        && (ap.NaoQuitouNenhumaParcela || ap.ExisteParcelamentoEmAtraso) && !ap.DividasAtivaValidas.Any());
        }


        public int QuantidadeDeExerciciosEmAberto()
        {
            //return AnuidadesProfissionalValidas.Count(x => !x.QuitouTodasAsParcelas);
            return AnuidadesProfissionalValidas.Count(x => (x.NaoQuitouNenhumaParcela || x.ExisteParcelamentoEmAtraso));
        }

        public void EstaEmDiaComAnuidade()
        {
            EstaEmDiaComAnuidade(Today);
        }

        public void EstaEmDiaComAnuidade(DateTime dataAtual)
        {
            AtribuirDataPraVariaveisExercicioAtualEAnterior(dataAtual);

            if (PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)) return;

            VerificaSeEstaEmDiaComRecuperacaoCreditoPorTipo(ETipoDividaRecuperacaoCredito.Anuidade);
            if (!EhValido) return;

            if (!AnuidadesProfissional.Any() || !AnuidadesProfissionalValidas.Any())
            {
                AdicionarQuebraDeRegra($"O profissional {Nome} não possui anuidade gerada!");
                return;
            }

            VerificaSePossuiPrimeiraAnuidadeEmAberto();
            if (!EhValido) return;

            VerificaSePossuiAnuidadeDiferenteDeIntegralEmAberto();
            if (!EhValido) return;

            VerificaPossuiAnuidadesEmCobrancaNaDividaComPagamentoAtrasado(AnuidadesComSituacao(ESituacaoAnuidade.COBRANÇA_EM_DÍVIDA_ATIVA));

            foreach (var anuidadeProfissional in AnuidadesProfissionalValidas)
            {
                var estaEmDia = anuidadeProfissional.DividasAtivaValidasNaoArquivadasOuPrescritas.Any() ?
                    anuidadeProfissional.DividasAtivaValidasNaoArquivadasOuPrescritas.All(da => da.DividaAtiva.DividaAtivaCobrancaValida != null
                                                                                             && da.DividaAtiva.DividaAtivaCobrancaValida.PossuiPagamentoAtivo()
                                                                                             && !da.DividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.PossuiPagamentoEmAtraso()) :
                    !anuidadeProfissional.ParcelasValidas.Any(p => p.ParcelaEstaAtrasadaPorDataAtual(dataAtual));

                if (estaEmDia) continue;

                AdicionarQuebraDeRegra($"O profissional {Nome} está com a anuidade do exercício {anuidadeProfissional.Ano} em aberto!");
            }
            if (!EhValido) return;

            if (AnuidadesProfissionalValidas.Any(ap => ap.Titulo != null && ap.Titulo.EhRenegociacao && ap.ParcelasValidas.All(p => !p.ParcelaEstaPaga)))
            {
                var anos = AnuidadesProfissionalValidas.Where(ap => ap.Titulo != null && ap.Titulo.EhRenegociacao && ap.ParcelasValidas.All(p => !p.ParcelaEstaPaga)).Select(x => x.Ano);
                AdicionarQuebraDeRegra($"O profissional {Nome} renegociou a(s) anuidade(s) do(s) exercícios {string.Join(",", anos)} e ainda não consta pagamento de nenhuma parcela!");
            }

            if (dataAtual.Month > (int)EMes.MARÇO)
            {
                if (AnuidadesProfissionalValidas.All(x => x.Ano != _exercicioAtual))
                {
                    AdicionarQuebraDeRegra($"O profissional {Nome} não possui anuidade do exercício {_exercicioAtual} gerada!");
                    return;
                }

                if (AnuidadesProfissionalValidas.Any(x => (x.Ano == _exercicioAtual && x.NaoQuitouNenhumaParcela) 
                                                            || (x.Ano == _exercicioAtual && x.ParcelasValidas.Any(p => p.ParcelaEstaAtrasadaPorDataAtual(dataAtual)))))
                {
                    AdicionarQuebraDeRegra($"O profissional {Nome} está com a anuidade do exercício {_exercicioAtual} em aberto!");
                    return;
                }
            }

            if (dataAtual.Month < (int)EMes.ABRIL && !AnuidadeEstaParcelada(_exercicioAtual) && !PossuiAnuidadeExercicioAnteriorEmAberto(_exercicioAnterior)) return;
        }

        public DateTime ObterDataValidadeAnuidadeProfissional()
        {
            return ObterDataValidadeAnuidadeProfissional(Today);
        }

        public DateTime ObterDataValidadeAnuidadeProfissional(DateTime dataAtual)
        {
            AtribuirDataPraVariaveisExercicioAtualEAnterior(dataAtual);

            var dataValidade = new DateTime(_exercicioAnterior, (int)EMes.JANEIRO, 1);
            var dataUltimoDiaMarcoAnoSubsequente = new DateTime(dataAtual.Year + 1, (int)EMes.MARÇO, 1).LastDayOfMonth();

            if (PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)) return dataUltimoDiaMarcoAnoSubsequente;

            if (!AnuidadesProfissionalValidas.Any() || PossuiPrimeiraAnuidadeEmAberto()) return dataValidade;

            var datas = new List<DateTime> ();

            if (ExisteBaixaManualDeAnuidadeNoECrea())
                datas.Add(AnuidadesProfissionalValidas.OrderBy(_ => _.Ano).First(a => a.ParcelasValidas.Any(p => p.EhBaixaManualECrea)).ParcelasValidas.First(t => t.EhBaixaManualECrea).DataValidadePagamentoBaixaManual ?? dataValidade);

            //VERIFICA TODAS AS ANUIDADES
            if (AnuidadeDoExercicioEstaPaga(_exercicioAtual) && !PossuiAnuidadeExercicioAnteriorEmAberto(_exercicioAnterior))
                datas.Add(dataUltimoDiaMarcoAnoSubsequente);
            else
            {
                if (AnuidadeDoExercicioEstaPaga(_exercicioAnterior) && !PossuiAnuidadeDoExercicioGeradaAtiva(_exercicioAtual) 
                        && dataAtual.Month <= (int)EMes.MARÇO)
                    datas.Add(new DateTime(_exercicioAtual, (int)EMes.MARÇO, 1).LastDayOfMonth());
                
                var anuidadesEmAberto = AnuidadesProfissionalValidas.Where(a => a.Ano <= _exercicioAtual && a.AnuidadeEmAbertoSemPagamento);
                foreach (var a in anuidadesEmAberto)
                {
                    if(a.Ano == _exercicioAtual && !a.EhParcelamento && dataAtual.Month <= (int)EMes.MARÇO)
                        datas.Add(new DateTime(_exercicioAtual, (int)EMes.MARÇO, 1).LastDayOfMonth());
                    else
                        datas.Add(a?.ObterProximaDataVencimento() ?? dataValidade);
                }
            }          

            return datas.Count > 0 ? datas.Min() : dataValidade; 
        }

        internal void VerificaPossuiAnuidadesEmCobrancaNaDividaComPagamentoAtrasado(IEnumerable<AnuidadeProfissional> anuidades)
        {
            foreach (var anuidade in anuidades)
            {
                if (AnuidadeEstaEmCobrancaNaDividaComPagamentoAtrasado(anuidade))
                    AdicionarQuebraDeRegra($"O profissional {Nome} possui anuidade em DÍVIDA ATIVA {anuidade.Ano} em aberto!");
            }
        }

        internal bool AnuidadeEstaEmCobrancaNaDividaComPagamentoAtrasado(AnuidadeProfissional anuidadeProfissional)
        {
            return anuidadeProfissional.DividasAtivaValidasNaoArquivadasOuPrescritas.Any()
                    && anuidadeProfissional.DividasAtivaValidasNaoArquivadasOuPrescritas.Any(da => da.DividaAtiva.DividaAtivaCobrancaValida == null
                                                                                                || da.DividaAtiva.DividaAtivaCobrancaValida != null
                                                                                                       && da.DividaAtiva.DividaAtivaCobrancaValida.PossuiPagamentoAtivo()
                                                                                                       && da.DividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao.PossuiParcelaEmAtraso());
        }

        internal bool ExisteAnuidadesEmCobrancaNaDividaComPagamentoAtrasado(IEnumerable<AnuidadeProfissional> anuidades)
        {
            foreach (var anuidade in anuidades)
                if (AnuidadeEstaEmCobrancaNaDividaComPagamentoAtrasado(anuidade))
                    return true;
            return false;
        }

        internal DateTime ObterProximaDataVencimentoAnuidadesEmCobrancaNaDivida(IEnumerable<AnuidadeProfissional> anuidades, DateTime data)
        {
            var datas = new List<DateTime>();
            foreach (var anuidade in anuidades)
            {
                foreach (var da in anuidade.DividasAtivaValidasNaoArquivadasOuPrescritas)
                    datas.Add(da.DividaAtiva.DividaAtivaCobrancaValida?.ControlePagamentoValido?.Pagamento?.DividaAtivaTermoConfissao?.ObterProximaDataVencimento() ?? data);
            }
            return datas.Count > 0 ? datas.Min() : data;
        }

        internal bool QuitouAnuidade(int exercicio)
        {
            return AnuidadesProfissionalValidas.Any(a => a.Ano == exercicio) && AnuidadesProfissionalValidas.Where(ano => ano.Ano == exercicio).All(a => a.QuitouTodasAsParcelas);
        }


        internal AnuidadeProfissional ObterAnuidadeAtivaEmAbertoPorExercicio(int exercicio)
        {
            return AnuidadesProfissionalValidas.FirstOrDefault(a => a.Ano == exercicio && a.AnuidadeEmAbertoSemPagamento);
        }


        internal AnuidadeProfissional ObterAnuidadeAtivaPorExercicio(int exercicio)
        {
            return AnuidadesProfissionalValidas.FirstOrDefault(a => a.Ano == exercicio);
        }

        internal void VerificaSePossuiAnuidadeDiferenteDeIntegralEmAberto()
        {
            if (PossuiAnuidadeDiferenteDeIntegralEmAberto())
                AdicionarQuebraDeRegra($"O profissional {Nome} possui anuidade diferente de integral em aberto!");
        }

        internal void VerificaSePossuiPossuiAnuidadeProporcionalDeInterrupEmAberto(int? exercicio)
        {
            if (PossuiAnuidadeProporcionalDeInterrupEmAberto(exercicio))
                AdicionarQuebraDeRegra($"O profissional {Nome} possui anuidade {ETipoAnuidade.Proporcional_de_Interrupção.Descricao()} em aberto!");
        }

        internal void VerificaSePossuiPrimeiraAnuidadeEmAberto()
        {
            if (PossuiPrimeiraAnuidadeEmAberto())
                AdicionarQuebraDeRegra($"O profissional {Nome} possui primeira anuidade em aberto!");
        }

        internal void VerificaSePossuiAnuidadeEmAbertoPorTipo(ETipoAnuidade tipoAnuidade)
        {
            if (PossuiAnuidadeEmAbertoPorTipo(tipoAnuidade))
                AdicionarQuebraDeRegra($"O profissional {Nome} possui {tipoAnuidade.Descricao()} em aberto!");
        }

        internal void VerificaSePossuiAnuidadeAnteriorAoExercicio(int exercicioAnuidade)
        {
            if (EhVisto || AnuidadesProfissionalValidas.Any(ap => ap.Ano < exercicioAnuidade)) return;

            AdicionarQuebraDeRegra("O profissional não possui anuidade de exercícios anteriores!");
        }

        internal void VerificaSePossuiAnuidadeRecebidaDoConfeaEmAberto()
        {
            if (!AnuidadesProfissionalValidas.Any(ap =>
                ap.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida && (!ap.SituacaoPagamentoValorID.HasValue || new[] { ESituacaoPagamento.Aberto, ESituacaoPagamento.Débito }.Contains(ap.SituacaoPagamentoValorID.Value)))) return;

            AdicionarQuebraDeRegra("O profissional possui anuidade recebida do confea em aberto!");
        }

        public bool PossuiAnuidadeDoExercicioGeradaAtiva(int exercicioAnuidade)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.Ano == exercicioAnuidade);
        }

        internal bool PossuiAnuidadeDoExercicioGeradaAtiva(int exercicioAnuidade, ETipoAnuidade tipoAnuidade)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.Ano == exercicioAnuidade && ap.TipoAnuidadeValorID == tipoAnuidade);
        }

        internal bool PossuiAnuidadeDoExercicioGeradaAtiva(int exercicioAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobrancaID, ETipoAnuidade tipoAnuidade)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.Ano == exercicioAnuidade && ap.TipoCriterioCobrancaID == tipoCriterioCobrancaID && ap.TipoAnuidadeValorID == tipoAnuidade);
        }

        internal bool PossuiAnuidadeDoExercicioGeradaAtivaComBoleto(int exercicioAnuidade)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.Ano == exercicioAnuidade && ap.ParcelasValidas.Any() && ap.ParcelasValidas.All(p => p.Boleto != null));
        }

        internal void VerificaSePossuiAnuidadeDoExercicioGeradaAtivaComBoleto(int exercicioAnuidade)
        {
            if (!PossuiAnuidadeDoExercicioGeradaAtivaComBoleto(exercicioAnuidade)) return;

            AdicionarQuebraDeRegra("O profissional possui anuidade do exercício gerada!");
        }

        internal bool ExisteAnuidadeDoExercicioGeradaEAtivaParaTipoCriterioCobranca(int exercicioGerarAnuidade, ETipoCriterioCobrancaAnuidadeProfissional tipoCriterioCobranca)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.Ano == exercicioGerarAnuidade && ap.TipoCriterioCobrancaID == tipoCriterioCobranca);
        }

        public void VerificaSePodeGerarCobrancaDeAnuidade()
        {
            //const int quantidadePermitida = 2;

            //if (EhVisto)
            //    AdicionarQuebraDeRegra($"O profissional {Nome} não possui registro no CREA-MS!");

            //if (EhProvisorio)
            //    AdicionarQuebraDeRegra($"O profissional {Nome} não possui título definitivo!");

            //if (!PossuiPrimeiraAnuidadeEmAberto())
            //    VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);

            //if (!EhValido) return;

            //if (AnuidadeCobrancas.Any(a => a.NaoPermiteGerarNovaCobranca()))
            //    AdicionarQuebraDeRegra($"O profissional {Nome} possui cobrança de anuidade que não foi finalizada!");

            //if (QuantidadeDeExerciciosEmAberto() < quantidadePermitida)
            //    AdicionarQuebraDeRegra($"O profissional { Nome} possui apenas {QuantidadeDeExerciciosEmAberto()} anuidade(s) em aberto!");

            //var qtdExercicioEmAberto = AnuidadesProfissionalValidas.Count(x => !x.QuitouTodasAsParcelas && x.Ano < Today.Year);
            ////if (qtdExercicioEmAberto > quantidadePermitida)
            //if (qtdExercicioEmAberto < quantidadePermitida)
            //    AdicionarQuebraDeRegra($"O profissional { Nome} possui {qtdExercicioEmAberto} anuidades em aberto!");

            ////if (AnuidadesProfissionalValidas.Count(t => t.VerificaSePodeGerarCobranca()) != quantidadePermitida)
            //if (AnuidadesProfissionalValidas.Count(t => t.VerificaSePodeGerarCobranca()) < quantidadePermitida)
            //    AdicionarQuebraDeRegra($"O profissional { Nome} não possui duas anuidades validas em aberto para gerar cobrança!");
            //else if (AnuidadesProfissionalValidas.Where(x => x.VerificaSePodeGerarCobranca()).All(a => a.Ano == AnuidadesProfissionalValidas.First(f => f.VerificaSePodeGerarCobranca()).Ano))
            //    AdicionarQuebraDeRegra($"O profissional { Nome} não possui duas anuidades anteriores a vigente em aberto!");

            //VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);

            if (EhVisto)
                AdicionarQuebraDeRegra($"O profissional {Nome} não possui registro no CREA-MS!");

            if (!AnuidadesProfissionalValidasParaGerarCobranca.Any())
                AdicionarQuebraDeRegra($"O profissional {Nome} não possui anuidades que permitam a geração da cobrança!");

        }

        internal void VerificaSePossuiTresOuMaisExerciciosEmAberto()
        {
            if (QuantidadeDeExerciciosEmAberto() <= 2) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} possui três ou mais exercícios em aberto!");
        }

        internal void VerificaSePossuiAnuidadeEmAberto()
        {
            if(AnuidadesProfissionalValidas.Any(a=>a.NaoQuitouNenhumaParcela))
                AdicionarQuebraDeRegra($"Profissional {Nome} possui anuidade sem pagamento!");
        }

        internal void VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto()
        {
            if(AnuidadesProfissionalValidasQueNaoEstaoNaDivida.Any(a=> (a.NaoQuitouNenhumaParcela || a.ExisteParcelamentoEmAtraso ) && a.EhParcelamento))
                AdicionarQuebraDeRegra($"Profissional {Nome} possui parcelamento de anuidade em aberto!");
        }


        internal void VerificaSePossuiParcelamentoIniciadoEComParcelasEmAtrasoSemEstarNaDivida()
        {
            if (!AnuidadesProfissionalValidas.Any(x => !x.DividasAtivaValidas.Any() && x.ParcelasValidas.Any(p => p.ParcelaEstaPaga) && !x.QuitouTodasAsParcelas && x.ExisteParcelamentoEmAtraso)) return;

            AdicionarQuebraDeRegra($"Profissional {Nome} possui parcelamento de anuidade em aberto/atraso!");
        }

        internal void VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios(List<int> exercicios)
        {

            foreach (var exercicio in exercicios)
            {
                VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(exercicio);
                VerificaSePossuiDividaAtivaValidaParaExercicio(exercicio);
            }
        }

        internal void VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(int exercicio)
        {
            if (!AnuidadeCobrancasValidas.Any(ca => ca.SituacaoValorID == ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA && ca.ExerciciosAtivos.Any(e => e.Exercicio == exercicio))) return;

            AdicionarQuebraDeRegra($"A anuidade de {exercicio} está na cobrança de anuidade em atraso com a situação {ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao()}!");
        }

        internal void VerificaSePossuiDividaAtivaValidaParaExercicio(int exercicio)
        {
            if (AnuidadesProfissionalValidas.All(ae => ae.Ano != exercicio) || AnuidadesProfissionalValidas.Where(a => a.Ano == exercicio).All(a => !a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any())) return;

            AdicionarQuebraDeRegra($"A anuidade de {exercicio} está em Dívida Ativa!");
        }

        public void VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado()
        {
            if (AnuidadesProfissionalValidas.All(a => !a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any())
                || AnuidadesProfissionalValidas.Where(a => a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any()).All(a => a.DividasAtivaValidasNaoArquivadasOuPrescritas.All(da => da.DividaAtiva.DividaAtivaCobrancaValida.PossuiPagamentoAtivo() && !da.DividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.PossuiPagamentoEmAtraso()))) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} possui Dívida Ativa com pagamento em atraso!");
        }

        public void ValidarAnuidadeParaReabilitacaoDeRegistro() 
        {

            if (!AnuidadesProfissionalValidas.Any() && EhRegistroSistemaLegado()) return;


            if (QuantidadeDeExerciciosEmAberto() > 0 && !PossuiDividaAtivaParaExercicioEmAberto())
            {
                AdicionarQuebraDeRegra($"O profissional {Nome} possui anuidade(s) em aberto!");
                return;
            }

            VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado();
            
            if (EhValido) return;

            AdicionarQuebrasDeRegra(ObterMensagens());
        }


        internal void VerificaSePossuiAnuidadesASeremRenegociadas(int exercicio)
        {
            var anuidades = ObterAnuidadesASeremRenegociadas(exercicio).ToList();
            if (!anuidades.Any())
            {
                AdicionarQuebraDeRegra("O profissional não possui anuidade(s) a serem renegociada(s)!");
                return;
            }

            if (anuidades.GroupBy(x => x.TipoCriterioCobrancaID).Count() > 1)
            {
                AdicionarQuebraDeRegra("Não é permitido renegociar anuidades de níveis diferentes (Superior e Médio) ao mesmo tempo!");
                return;
            }

            if (anuidades.Any(x => x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção))
            {
                AdicionarQuebraDeRegra($"Não é permitido renegociar anuidades cujo o tipo seja {ETipoAnuidade.Proporcional_de_Interrupção.Descricao()}!");
                return;
            }

            if (anuidades.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && (!x.QuantidadeDuodecimo.HasValue || !x.DataSolicitacao.HasValue)))
            {
                AdicionarQuebraDeRegra($"Não é possível renegociar a anuidade {anuidades.First(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral && (!x.QuantidadeDuodecimo.HasValue || !x.DataSolicitacao.HasValue)).Ano} pois a mesma não possui a quantidade de duodécimos para realizar o cálculo da cobrança!");
                return;
            }
            //if (anuidades.Count > 2)
            //{
            //    AdicionarQuebraDeRegra("Não é permitido renegociar mais do que duas anuidades!");
            //    return;
            //}

            if (anuidades.Any(a => a.Titulo == null))
            {
                AdicionarQuebraDeRegra("Não é permitido renegociar anuidade sem título financeiro!");
            }

            //if (anuidades.Count == 1 || anuidades.Max(a => a.Ano) - anuidades.Min(a => a.Ano) <= 1) return;

            //AdicionarQuebraDeRegra("Só é permitido gerar renegociações com anuidades consecutivas!");
        }

        internal void VerificaSePodeGerarRenegociacao(int exercicio)
        {
            VerificaSePossuiTituloAtivo();
            VerificaSePossuiPossuiAnuidadeProporcionalDeInterrupEmAberto(exercicio);

            //Renegociacao em Aberto Não Impede de Gerar uma nova renegociação mas deve estar em dia
            //VerificaSePossuiRenegociacaoEmAberto();
            VerificaSePossuiRenegociacaoEmAtraso();

            if (!EhValido) return;

            //O parcelamento deve estar em atraso impede uma nova renegociaçao
            //VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto();
            VerificaSePossuiParcelamentoIniciadoEComParcelasEmAtrasoSemEstarNaDivida();
            if (!EhValido) return;

            VerificaSePossuiAnuidadesASeremRenegociadas(exercicio);
        }

        public bool PossuiDividaAtivaParaExercicioEmAberto()
        {
            return AnuidadesProfissionalValidas.Any(x => !x.QuitouTodasAsParcelas && x.DividasAtivaValidasNaoArquivadasOuPrescritas.Any());
        }

        public bool PossuiAnuidadeDoExercicioGeradaAtivaSemBoleto(int exercicioAnuidade)
        {
            return AnuidadesProfissionalValidas.Any(ap => !new[] { ESituacaoEnvioRecebimento.Recebida, ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade }.Contains(ap.SituacaoEnvioRecebimentoValorID) && ap.Ano == exercicioAnuidade && ap.ParcelasValidas.Any() && ap.ParcelasValidas.All(p => p.Boleto == null));
        }


        internal bool ExisteBaixaManualDeAnuidadeNoECrea()
        {
            return AnuidadesProfissionalValidas.Any(x => x.ParcelasValidas.Any(p => p.EhBaixaManualECrea));
        }

        internal bool AnuidadeEstaParcelada(int exercicio)
        {
            return AnuidadesProfissionalValidas.Any(p => p.Ano == exercicio && p.EhParcelamento);
        }

        internal bool PossuiAnuidadeExercicioAnteriorEmAberto(int ano)
        {
            return AnuidadesProfissionalValidas.Any(ap => ap.Ano <= ano && ap.AnuidadeEmAbertoSemPagamento);
        }

        public bool AnuidadeDoExercicioEstaPaga(int ano)
        {
            return AnuidadesProfissionalValidas.Any(x => x.Ano == ano) && AnuidadesProfissionalValidas.Where(a => a.Ano == ano).All(x => x.QuitouTodasAsParcelas);
        }

        public bool AnuidadesEstaoEmDia(int ano)
        {
            return AnuidadesProfissionalValidas.Any(x => x.Ano == ano) && AnuidadesProfissionalValidas.Where(a => a.Ano <= ano).All(x => x.QuitouTodasAsParcelas || (!x.ExisteParcelamentoEmAtraso && !x.NaoQuitouNenhumaParcela));
        }

        public bool PossuiRenegociacaoEmAberto()
        {
            return AnuidadesProfissionalValidasQueNaoEstaoNaDivida.Any(x => x.Titulo != null && x.Titulo.EhRenegociacao && (x.NaoQuitouNenhumaParcela || x.ExisteParcelamentoEmAtraso));
        }

        public bool PossuiRenegociacaoEmAtraso()
        {
            return AnuidadesProfissionalValidasQueNaoEstaoNaDivida.Any(x => x.Titulo != null && x.Titulo.EhRenegociacao && !x.QuitouTodasAsParcelas 
                                                                          && x.ExisteParcelamentoEmAtraso && !x.DividasAtivaValidas.Any());
        }

        internal void VerificaSeAnuidadeDoTipoIntegralDoExercicioNaoEstaPaga(int ano)
        {
            if (AnuidadesProfissionalValidas.Any(x => x.Ano == ano
                                                      && x.TipoCriterioCobrancaID == (ETipoCriterioCobrancaAnuidadeProfissional)TipoCriterioCobrancaAnuidade
                                                      && x.TipoAnuidadeValorID == ETipoAnuidade.Integral) && AnuidadesProfissionalValidas.Where(a => a.Ano == ano
                                                                                                                                                     && a.TipoCriterioCobrancaID == (ETipoCriterioCobrancaAnuidadeProfissional)TipoCriterioCobrancaAnuidade
                                                                                                                                                     && a.TipoAnuidadeValorID == ETipoAnuidade.Integral).All(x => x.QuitouTodasAsParcelas))
                AdicionarQuebraDeRegra($"O profissional {Nome} está quite com o exercício {ano}!");
        }

        public void VerificaSePossuiRenegociacaoEmAberto()
        {
            if (!PossuiRenegociacaoEmAberto()) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} possui renegociação em aberto!");
        }

        public void VerificaSePossuiRenegociacaoEmAtraso()
        {
            if (!PossuiRenegociacaoEmAtraso()) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} possui renegociação em aberto/atraso!");
        }


        internal void VerificaSeAnuidadePossuiParcelasBaixadasAutomaticasSemDataDePagamento()
        {
            if (AnuidadesProfissionalValidas.All(a => a.ParcelasValidas.All(p => !p.PodeSerBaixadaPorRetornoBancario)))
            {
                AdicionarMensagem("Profissional não possui anuidade(s) a ser(em) atualizada(s)!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesEmAbertoApartirDoExercicio(int exercicio)
        {
            return AnuidadesProfissionalValidas.Where(x => x.AnuidadeEmAbertoSemPagamento && x.Ano <= exercicio);
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesASeremRenegociadas(int? exercicio)
        {
            return AnuidadesProfissionalValidas.Where(ap => ap.TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção && ap.ParcelasValidas.Any() 
                                                            && !ap.DividasAtivaValidas.Any()
                                                            && ap.ParcelasValidas.All(p => !p.ParcelaEstaPaga) && (!exercicio.HasValue || ap.Ano <= exercicio));
        }

        public void CancelarAnuidadeProfissionalParaInterrupcaoRegistro(int exercicioInterrupcao, int usuarioID)
        {
            foreach (var anuidadeProfissional in AnuidadesProfissionalValidas.Where(a => a.Ano >= exercicioInterrupcao && a.NaoQuitouNenhumaParcela))
            {
                anuidadeProfissional.Cancelar(usuarioID);
                if (anuidadeProfissional.EhValido)
                {
                    CancelarTituloAnuidadeProfissional(anuidadeProfissional, usuarioID);
                    if (!EhValido) return;

                    continue;
                }

                AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
                return;
            }

            CancelarAnuidadeDoExercicioGeradaAtivaSemBoletoQuandoHouver(exercicioInterrupcao, usuarioID);
        }

        internal void CancelarAnuidadeDoExercicioGeradaAtivaSemBoletoQuandoHouver(int exercicio, int usuarioID)
        {
            if (!PossuiAnuidadeDoExercicioGeradaAtivaSemBoleto(exercicio)) return;

            var anuidadeProfissionalSemBoleto = AnuidadesProfissionalValidas.First(ap => ap.Ano == exercicio && ap.ParcelasValidas.All(p => p.Boleto == null));
            anuidadeProfissionalSemBoleto.Cancelar(usuarioID);
            if (anuidadeProfissionalSemBoleto.EhValido)
            {
                CancelarTituloAnuidadeProfissional(anuidadeProfissionalSemBoleto, usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(anuidadeProfissionalSemBoleto.ObterMensagens());
        }

        internal void VerificaSePodeGerarDividaAnuidade(int exercicioDivida)
        {
            if (ExisteAnuidadeDoExercicioGeradaEAtivaParaTipoCriterioCobranca(exercicioDivida, (ETipoCriterioCobrancaAnuidadeProfissional)TipoCriterioCobrancaAnuidade))
            {
                AdicionarQuebraDeRegra($"Já existe uma anuidade gerada do exercício {exercicioDivida} para {Nome}!");
                return;
            }

            if (DataRegistro.HasValue && DataRegistro.Value.Year > exercicioDivida)
            {
                AdicionarQuebraDeRegra($"O exercício {exercicioDivida} é menor que a data de registro {DataRegistro} do profissional {Nome}!");
                return;
            }

            if (MotivoSituacaoValorID == EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO && Titulos.Any(x => x.SituacaoValorID == ESituacaoProfissionalTitulo.FINALIZADO)) return;

            VerificaSePossuiTitulosValidoParaGerarAnuidade(exercicioDivida);
        }

        public void AdicionarTitulo(ProfissionalTitulo profissionalTitulo)
        {
            profissionalTitulo.EstadoValido();
            if (profissionalTitulo.EhValido)
            {
                Titulos.Add(profissionalTitulo);
                return;
            }

            AdicionarQuebrasDeRegra(profissionalTitulo.ObterMensagens());
        }

        internal void AdicionarAnuidade(AnuidadeProfissional anuidade)
        {
            if (anuidade.EstadoValido())
                AnuidadesProfissional.Add(anuidade);
            else
                AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
        }

        internal void VerificaSePossuiAnuidadeAnteriorAoExercicioEmAberto(int exercicio)
        {
            if (!AnuidadesProfissionalValidas.Any(ap => ap.Ano < exercicio && ap.AnuidadeEmAbertoSemPagamento)) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} possui anuidade de exercício anterior em aberto!");
        }

        internal void VerificaSePossuiAnuidadeAnteriorAoExercicioSemIniciarPagamentoOuEmAtraso(int exercicio)
        {
            if (!AnuidadesProfissionalValidas.Any(ap => ap.Ano < exercicio && (ap.NaoQuitouNenhumaParcela || ap.ExisteParcelamentoEmAtraso))) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} possui anuidade de exercício anterior em aberto sem pagamento!");
        }

        internal void VerificaSePossuiAnuidadeAnteriorAoExercicioSemIniciarPagamentoOuEmAtrasoQueNaoEstaNaDivida(int exercicio)
        {
            if (!AnuidadesProfissionalValidasQueNaoEstaoNaDivida.Any(ap => ap.Ano < exercicio && (ap.NaoQuitouNenhumaParcela || ap.ExisteParcelamentoEmAtraso))) return;

            AdicionarQuebraDeRegra($"O profissional {Nome} possui anuidade de exercício anterior em aberto sem pagamento!");
        }


        internal bool PossuiAnuidadeCanceladaPorCobrancaDaDividaAtiva(int ano)
        {
            return AnuidadesProfissional.Any(ap => ap.Ano == ano && ap.SituacaoValorID == ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA);
        }

        internal bool PossuiAnuidade(ESituacaoAnuidade situacao, int ano, ETipoAnuidade tipoAnuidadeValorID, int tituloID)
        {
            return AnuidadesProfissional.Any(a => a.SituacaoValorID == situacao && a.Ano == ano && a.TipoAnuidadeValorID == tipoAnuidadeValorID && a.TituloID == tituloID);
        }

        internal bool PossuiAnuidade(ESituacaoAnuidade situacao, int ano, ETipoAnuidade tipoAnuidadeValorID)
        {
            return AnuidadesProfissional.Any(a => a.SituacaoValorID == situacao && a.Ano == ano && a.TipoAnuidadeValorID == tipoAnuidadeValorID);
        }

        private void AtribuirDataPraVariaveisExercicioAtualEAnterior(DateTime dataAtual)
        {
            _exercicioAtual = dataAtual.Year;
            _exercicioAnterior = dataAtual.AddYears(-1).Year;
        }
        private void CancelarTituloAnuidadeProfissional(AnuidadeProfissional anuidadeProfissional, int usuarioID)
        {
            if (anuidadeProfissional.Titulo == null || !anuidadeProfissional.Titulo.EstaComASituacao(ESituacaoTitulo.ATIVO)) return;

            anuidadeProfissional.Titulo.Cancelar(usuarioID);
            if (anuidadeProfissional.Titulo.EhValido) return;

            AdicionarQuebrasDeRegra(anuidadeProfissional.Titulo.ObterMensagens());
        }
    }
}