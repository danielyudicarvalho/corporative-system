namespace Domain.Logic.Entities.Cadastro.PJ.Empresa
{
    using Anuidade;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class EmpresaSistema
    {
        private int _exercicioAtual;
        private int _exercicioAnterior;

        public decimal CapitalSocialAnuidade => !EhMatriz && CapitalSocialInformadoNaMatriz ? Matriz?.CapitalSocial ?? 0 : CapitalSocial ?? 0;
        public bool EhFilialComCapitalSocialInformadoNaMatriz => !EhMatriz && CapitalSocialInformadoNaMatriz;
        public bool EhMatrizComJuntaComercialForaDoEstadoDeMS => EhMatriz && UnidadeFederativaCartorioJuntaID.HasValue && UnidadeFederativaCartorioJuntaID != EUF.MS;
        public bool TemDesconto50PorCento => EhFilialComCapitalSocialInformadoNaMatriz || EhMatrizComJuntaComercialForaDoEstadoDeMS;
        public ETipoDescontoAnuidade TipoDesconto50PorCento => !TemDesconto50PorCento ? 0 : EhFilialComCapitalSocialInformadoNaMatriz ? ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz : ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS;
        public IQueryable<Titulo> Anuidades => TitulosFinanceiro.Where(t => new[] { (int)ETipoCriterioCobranca.Anuidade_PJ, (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro, (int)ETipoCriterioCobranca.Renegociação_Anuidade_PJ }.Contains(t.TipoCriterioCobrancaID)).AsQueryable();
        public IEnumerable<AnuidadeEmpresa> AnuidadesEmpresaValidas => AnuidadesEmpresa.Where(ae => ae.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        public IEnumerable<AnuidadeEmpresa> AnuidadesEmpresaValidasQueNaoEstaoNaDivida => AnuidadesEmpresaValidas.Where(x => !x.DividasAtivaValidasNaoArquivadasOuPrescritas.Any());
        public IEnumerable<AnuidadeEmpresa> AnuidadesComSiutacao(ESituacaoAnuidade situacao) => AnuidadesEmpresa.Where(x => x.SituacaoValorID == situacao);

        public IEnumerable<AnuidadeEmpresa> AnuidadesEmpresaValidasParaGerarCobranca => AnuidadesEmpresaValidas.Where(a => a.ObterDataQuePermiteEnviarParaDivida() <= Today
            && a.ObterDataVencimento().CalcularPrazoPrescricional() >= Today
            && a.TotalParcelas != a.TotalParcelasPagas
            && a.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada)
            && a.Titulo.AnuidadesEmpresaAtivas.All(ex => ex.ObterDataQuePermiteEnviarParaDivida() <= Today)
            && !AnuidadeCobrancasValidas.Any(ac => ac.ExerciciosAtivos.Any(e => e.Exercicio == a.Ano)));



        public string ObterDescricaoSituacaoAnuidade()
        {
            if (!TipoEmpresaPermiteGerarAnuidade()) return null;

            if (QuantidadeDeExerciciosEmAberto() <= 0) return "Quite";

            if(AnuidadesEmpresaValidas.Any(c=>c.EhParcelamento))
                return AnuidadesEmpresaValidas.Any(x => x.ExisteParcelamentoEmAtraso) ? "Parcelamento em atraso" : "Parcelamento em dia";

            return AnuidadesEmpresaValidas.Any(x => x.ExisteParcelamentoEmAtraso) ? "Em atraso" : "Em dia";
        }


        public int QuantidadeDeExerciciosEmAberto()
        {
            //return AnuidadesEmpresaValidas.Count(x => !x.QuitouTodasAsParcelas);
            return AnuidadesEmpresaValidas.Count(x => x.NaoQuitouNenhumaParcela || x.ExisteParcelamentoEmAtraso);
        }

        public int QuantidadeDeExerciciosEmAbertoComParcelaVencidaNaoPaga()
        {
            return AnuidadesEmpresaValidas.Count(x => !x.QuitouTodasAsParcelas && x.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasada));
        }

        internal int QuantidadeDeExerciciosVencidosEmAberto()
        {
            return AnuidadesEmpresaValidas.Where(a => a.ParcelasAtivas.All(p => p.DataVencimento < Today)).Count(x => !x.QuitouTodasAsParcelas);
        }

        internal bool TipoEmpresaPermiteGerarAnuidade()
        {
            return new[] { ETipoEmpresaSistema.REGISTRO_NORMAL, ETipoEmpresaSistema.REGISTRO_ESPECIAL }.Contains(TipoEmpresaSistemaValorID);
        }

        internal void ValidarTipoEmpresaSistemaParaGerarAnuidade()
        {
            if (!TipoEmpresaPermiteGerarAnuidade())
                AdicionarQuebraDeRegra($"Para Empresa do tipo: {TipoEmpresaSistemaValorID.Descricao()}, não é cobrada anuidade!");
        }

        internal bool QuitouAnuidade(int exercicio)
        {
            return AnuidadesEmpresaValidas.Any(x => x.Ano == exercicio) && AnuidadesEmpresaValidas.Where(x => x.Ano == exercicio).All(a => a.QuitouTodasAsParcelas);
        }

        internal AnuidadeEmpresa ObterAnuidadeAtivaPorExercicio(int exercicio)
        {
            return AnuidadesEmpresaValidas.FirstOrDefault(a => a.Ano == exercicio);
        }

        internal AnuidadeEmpresa ObterAnuidadeAtivaPorExercicioEmAberto(int exercicio)
        {
            return AnuidadesEmpresaValidas.FirstOrDefault(a => a.Ano == exercicio && a.AnuidadeEmAbertoSemPagamento);
        }

        public void VerificaSePodeGerarCobrancaDeAnuidade()
        {
            //const int quantidadePermitida = 2;

            //ValidarTipoEmpresaJuridicaParaGerarAnuidade();
            //ValidarTipoEmpresaSistemaParaGerarAnuidade();
            //EmpresaEstaAtiva();
            //if (!EhValido) return;

            //if (AnuidadeCobrancas.Any(a => a.NaoPermiteGerarNovaCobranca()))
            //    AdicionarQuebraDeRegra($"A Empresa {RazaoSocial ?? Nome} possui cobrança de anuidade que não foi finalizada!");

            //if (QuantidadeDeExerciciosEmAberto() < quantidadePermitida)
            //    AdicionarQuebraDeRegra($"A Empresa {RazaoSocial ?? Nome} possui apenas {QuantidadeDeExerciciosEmAberto()} anuidade(s) em aberto!");

            //var qtdExercicioEmAberto = AnuidadesEmpresaValidas.Count(x => !x.QuitouTodasAsParcelas && x.Ano < Today.Year);
            //// if (qtdExercicioEmAberto > quantidadePermitida)
            //if (qtdExercicioEmAberto < quantidadePermitida)
            //    AdicionarQuebraDeRegra($"A Empresa {RazaoSocial ?? Nome} possui {qtdExercicioEmAberto} anuidades em aberto!");

            ////if (AnuidadesEmpresaValidas.Count(t => t.VerificaSePodeGerarCobranca()) != quantidadePermitida)
            //if (AnuidadesEmpresaValidas.Count(t => t.VerificaSePodeGerarCobranca()) < quantidadePermitida)
            //    AdicionarQuebraDeRegra($"A Empresa { RazaoSocial ?? Nome} não possui duas anuidades em aberto para gerar cobrança!");
            //else if (AnuidadesEmpresaValidas.Where(x => x.VerificaSePodeGerarCobranca()).All(a => a.Ano == AnuidadesEmpresaValidas.First(f => f.VerificaSePodeGerarCobranca()).Ano))
            //    AdicionarQuebraDeRegra($"A Empresa { RazaoSocial ?? Nome} não possui duas anuidades anteriores a vigente em aberto!");

            //VerificaSeEstaComSituacao(ESituacaoEmpresaSistema.ATIVA);

            if (EhVisto)
                AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} não possui registro no CREA-MS!");

            if (!AnuidadesEmpresaValidasParaGerarCobranca.Any())
                AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} não possui anuidades que permitam a geração da cobrança!");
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
            if (AnuidadesEmpresaValidas.All(ae => ae.Ano != exercicio) || AnuidadesEmpresaValidas.Where(a => a.Ano == exercicio).All(a => !a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any())) return;

            AdicionarQuebraDeRegra($"A anuidade de {exercicio} está em Dívida Ativa!");
        }

        public void VerificaSePossuiDividaAtivaDeAnuidadeComPagamentoAtrasado()
        {
            if (AnuidadesEmpresaValidas.All(a => !a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any())
                || AnuidadesEmpresaValidas.Where(a => a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any()).All(a => a.DividasAtivaValidasNaoArquivadasOuPrescritas.All(da => da.DividaAtiva.DividaAtivaCobrancaValida.PossuiPagamentoAtivo() && !da.DividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.PossuiPagamentoEmAtraso()))) return;

            AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} possui Dívida Ativa com pagamento em atraso!");
        }

        public void VerificaSePossuiTresOuMaisExerciciosEmAberto()
        {
            if (QuantidadeDeExerciciosEmAberto() <= 2) return;

            AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} possui três ou mais exercícios em aberto!");
        }

        internal void VerificaSeAnuidadePossuiParcelasBaixadasAutomaticasSemDataDePagamento()
        {
            if (!AnuidadesEmpresaValidas.All(a => a.ParcelasAtivas.All(p => !p.PodeSerBaixadaPorRetornoBancario))) return;

            AdicionarMensagem("Empresa não possui anuidade(s) a ser(em) atualizada(s)!", ETipoMensagem.INFORMATIVO);
            EhValido = false;
        }

        internal void VerificaSeAnuidadeDoTipoIntegralDoExercicioNaoEstaPaga(int ano)
        {
            if (AnuidadesEmpresaValidas.Any(x => x.Ano == ano
                                                 && x.TipoAnuidadeValorID == ETipoAnuidade.Integral) && AnuidadesEmpresaValidas.Where(a => a.Ano == ano && a.TipoAnuidadeValorID == ETipoAnuidade.Integral).All(x => x.QuitouTodasAsParcelas))
                AdicionarQuebraDeRegra($"A Empresa {Nome} está quite com o exercício {ano}!");
        }

        internal void VerificaSePossuiAnuidadeAnteriorAoExercicioEmAberto(int exercicio)
        {
            if (!AnuidadesEmpresaValidas.Any(ap => ap.Ano < exercicio && ap.AnuidadeEmAbertoSemPagamento)) return;

            AdicionarQuebraDeRegra($"A empresa {Nome} possui anuidade de exercício anterior em aberto!");
        }

        /// <summary>
        /// O ano a ser informado deve ser o exercício -1
        /// </summary>
        /// <param name="ano"></param>
        /// <returns></returns>
        internal bool PossuiAnuidadeExercicioAnteriorEmAberto(int ano)
        {
            return AnuidadesEmpresaValidas.Any(ap => ap.Ano <= ano && ap.AnuidadeEmAbertoSemPagamento);
        }
        
        internal bool PossuiAnuidadeExercicioAnteriorNaoPagaQueNaoEstaNaDivida(int ano)
        {
            return AnuidadesEmpresaValidas.Any(a => a.Ano < ano && a.NaoQuitouNenhumaParcela  && !a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any());
        }

        public bool PossuiDividaAtivaParaExercicioEmAberto()
        {
            return AnuidadesEmpresaValidas.Any(x => !x.QuitouTodasAsParcelas && x.DividasAtivaValidasNaoArquivadasOuPrescritas.Any());
        }

        public bool AnuidadeDoExercicioEstaPaga()
        {
            return AnuidadesEmpresaValidas.Any(x => x.Ano == Today.Year) && AnuidadesEmpresaValidas.Where(x => x.Ano == Today.Year).All(a => a.QuitouTodasAsParcelas);
        }

        internal bool AnuidadeDoExercicioEstaPaga(int ano)
        {
            return AnuidadesEmpresaValidas.Any(x => x.Ano == ano) && AnuidadesEmpresaValidas.Where(x => x.Ano == ano).All(a => a.QuitouTodasAsParcelas);
        }

        internal bool AnuidadeDoExercicioEstaPagaENaoTemBaixaManual(int ano)
        {
            return AnuidadesEmpresaValidas.Any(x => x.Ano == ano && x.QuitouTodasAsParcelas && x.ParcelasAtivas.All(p => !p.EhBaixaManualECrea));
        }

        internal bool AnuidadeDoExercicioEstaRenegociadaComPagamento(int exercicio)
        {
            return AnuidadesEmpresaValidas.Any(x => x.Ano == exercicio && x.Titulo != null && x.Titulo.EhRenegociacao && !x.NaoQuitouNenhumaParcela);
        }

        internal bool AnuidadeDoExercicioEstaRenegociadaSemPagamento(int exercicio)
        {
            return AnuidadesEmpresaValidas.Any(x => x.Ano == exercicio && x.Titulo != null && x.Titulo.EhRenegociacao && x.NaoQuitouNenhumaParcela);
        }

        internal bool PossuiPrimeiraAnuidadeEmAberto()
        {
            return AnuidadesEmpresaValidas.Any(x => x.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade && x.NaoQuitouNenhumaParcela);
        }

        internal void VerificaSePossuiPrimeiraAnuidadeEmAberto()
        {
            if (PossuiPrimeiraAnuidadeEmAberto())
                AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} possui primeira anuidade em aberto!");
        }

        internal bool PossuiAnuidadeProporcionalDeReabilitacaoEmAberto()
        {
            return AnuidadesEmpresaValidas.Any(x => x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação && x.NaoQuitouNenhumaParcela);
        }

        internal void VerificaSePossuiAnuidadeProporcionalDeReabilitacaoEmAberto()
        {
            if (PossuiAnuidadeProporcionalDeReabilitacaoEmAberto())
                AdicionarQuebraDeRegra($"A Empresa {Nome} possui anuidade proporcional de reabilitação em aberto!");
        }

        internal bool ExisteBaixaManualECrea()
        {
            return AnuidadesEmpresaValidas.Any(x => x.ParcelasAtivas.Any(p => p.EhBaixaManualECrea));
        }

        internal bool AnuidadeEstaParcelada(int exercicio)
        {
            return AnuidadesEmpresaValidas.Any(p => p.Ano == exercicio && p.EhParcelamento);
        }

        public bool PossuiRenegociacaoEmAberto()
        {
            return AnuidadesEmpresaValidasQueNaoEstaoNaDivida.Any(x => x.Titulo != null && x.Titulo.EhRenegociacao && (x.NaoQuitouNenhumaParcela || x.ExisteParcelamentoEmAtraso));
        }

        public bool PossuiRenegociacaoEmAtraso()
        {
            return AnuidadesEmpresaValidasQueNaoEstaoNaDivida.Any(x => x.Titulo != null && x.Titulo.EhRenegociacao && !x.QuitouTodasAsParcelas 
                                                                     && x.ExisteParcelamentoEmAtraso && !x.DividasAtivaValidas.Any());
        }

        public bool PossuiRenegociacaoEmDia()
        {
            return AnuidadesEmpresaValidas.Any(x => x.Titulo != null && x.Titulo.EhRenegociacao && !x.QuitouTodasAsParcelas
                                                                     && !x.ExisteParcelamentoEmAtraso);
        }

        internal void VerificaSePossuiRenegociacaoEmDia()
        {
            if (!PossuiRenegociacaoEmAberto() || PossuiRenegociacaoEmDia()) return;

            AdicionarQuebraDeRegra($"Empresa {RazaoSocial ?? Nome} possui uma renegociação em aberto!");

        }

        internal void VerificaSePossuiRenegociacaoEmAberto()
        {
            if (!PossuiRenegociacaoEmAberto()) return;

            AdicionarQuebraDeRegra($"Empresa {RazaoSocial ?? Nome} possui uma renegociação em aberto!");
        }
        internal void VerificaSePossuiRenegociacaoEmAtraso()
        {
            if (!PossuiRenegociacaoEmAtraso()) return;

            AdicionarQuebraDeRegra($"Empresa {RazaoSocial ?? Nome} possui uma renegociação em aberto!");
        }

        internal void VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto()
        {
            if (AnuidadesEmpresaValidas.Any(a => (a.NaoQuitouNenhumaParcela || a.ExisteParcelamentoEmAtraso) && a.EhParcelamento))
                AdicionarQuebraDeRegra($"Empresa {RazaoSocial ?? Nome} possui parcelamento de anuidade em aberto!");
        }

        internal void VerificaSePossuiParcelamentoIniciadoEComParcelasEmAbertoQueNaoEstaNaDivida()
        {
            if (AnuidadesEmpresaValidas.Any(a => (a.NaoQuitouNenhumaParcela || a.ExisteParcelamentoEmAtraso) && a.EhParcelamento && !a.DividasAtivaValidasNaoArquivadasOuPrescritas.Any()))
                AdicionarQuebraDeRegra($"Empresa {RazaoSocial ?? Nome} possui parcelamento de anuidade em aberto!");
        }

        public bool PossuiAnuidadeDoExercicioGeradaAtiva(int exercicioAnuidade)
        {
            return AnuidadesEmpresaValidas.Any(ap => ap.Ano == exercicioAnuidade);
        }

        internal bool PossuiAnuidadeIntegralDoExercicioGeradaAtiva(int exercicioAnuidade)
        {
            return AnuidadesEmpresaValidas.Any(ap => ap.Ano == exercicioAnuidade && ap.TipoAnuidadeValorID == ETipoAnuidade.Integral && ap.ParcelasAtivas.Any());
        }

        public IEnumerable<AnuidadeEmpresa> ObterAnuidadesEmAbertoApartirDoExercicio(int exercicio)
        {
            return AnuidadesEmpresaValidas.Where(x => x.AnuidadeEmAbertoSemPagamento && x.Ano <= exercicio);
        }

        public IEnumerable<AnuidadeEmpresa> ObterAnuidadesASeremRenegociadas(int? exercicio)
        {
            // nao devem ser incluidas as anuidades que estiverem em Divida Ativa
            return AnuidadesEmpresaValidas.Where(ae => ae.TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção && ae.ParcelasAtivas.Any() && ae.ParcelasAtivas.All(p => !p.ParcelaEstaPaga) 
                                                        && !ae.DividasAtivaValidas.Any()
                                                        && (!exercicio.HasValue || ae.Ano <= exercicio));
        }

        public void CancelarAnuidadeEmpresaParaCancelamentoRegistro(int exercicioInterrupcao, int usuarioID)
        {
            //foreach (var anuidadeEmpresa in AnuidadesEmpresaValidas.Where(a => a.Ano >= exercicioInterrupcao && a.AnuidadeEmAbertoSemPagamento && a.Titulo.EhRenegociacao))
            //{
            //    anuidadeEmpresa.Cancelar(usuarioID);
            //    if (anuidadeEmpresa.EhValido)
            //    {
            //        CancelarTituloAnuidadeProfissional(anuidadeEmpresa, usuarioID);
            //        if (!EhValido) return;

            //        continue;
            //    }

            //    AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
            //    return;
            //}

            foreach (var anuidadeEmpresa in AnuidadesEmpresaValidas.Where(a => a.Ano >= exercicioInterrupcao && a.NaoQuitouNenhumaParcela))
            {
                anuidadeEmpresa.Cancelar(usuarioID);
                if (anuidadeEmpresa.EhValido)
                {
                    CancelarTituloAnuidadeProfissional(anuidadeEmpresa, usuarioID);
                    if (!EhValido) return;

                    continue;
                }

                AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
                return;
            }

            CancelarAnuidadeDoExercicioGeradaAtivaSemBoletoQuandoHouver(exercicioInterrupcao, usuarioID);
        }

        internal void CancelarAnuidadeDoExercicioGeradaAtivaSemBoletoQuandoHouver(int exercicio, int usuarioID)
        {
            if (!new AnuidadeEmpresa().PossuiAnuidadeDoExercicioGeradaAtivaSemBoleto(this, exercicio)) return;

            var anuidadeProfissionalSemBoleto = AnuidadesEmpresaValidas.First(ap => ap.Ano == exercicio && ap.ParcelasAtivas.All(p => p.Boleto == null));
            anuidadeProfissionalSemBoleto.Cancelar(usuarioID);
            if (anuidadeProfissionalSemBoleto.EhValido)
            {
                CancelarTituloAnuidadeProfissional(anuidadeProfissionalSemBoleto, usuarioID);
                return;
            }

            AdicionarQuebrasDeRegra(anuidadeProfissionalSemBoleto.ObterMensagens());
        }

        public void EstaEmDiaComAnuidade()
        {
            EstaEmDiaComAnuidade(Today);
        }

        public void EstaEmDiaComAnuidade(DateTime dataAtual)
        {
            AtribuirDataPraVariaveisExercicioAtualEAnterior(dataAtual);

            if (!TipoEmpresaPermiteGerarAnuidade() || !TipoEmpresaJuridicaPermiteGerarAnuidade()) return;

            if (PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade)) return;

            VerificaSeEstaEmDiaComRecuperacaoCreditoPorTipo(ETipoDividaRecuperacaoCredito.Anuidade);
            if (!EhValido) return;

            if (!AnuidadesEmpresa.Any() || !AnuidadesEmpresaValidas.Any())
            {
                AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} não possui anuidade gerada!");
                return;
            }

            VerificaSePossuiPrimeiraAnuidadeEmAberto();
            if (!EhValido) return;

            VerificaSePossuiAnuidadeProporcionalDeReabilitacaoEmAberto();
            if (!EhValido) return;

            VerificaPossuiAnuidadesEmCobrancaNaDividaComPagamentoAtrasado(AnuidadesComSiutacao(ESituacaoAnuidade.COBRANÇA_EM_DÍVIDA_ATIVA));

            foreach (var anuidadeEmpresa in AnuidadesEmpresaValidas)
            {
                var estaEmDia = anuidadeEmpresa.DividasAtivaValidasNaoArquivadasOuPrescritas.Any() ?
                    anuidadeEmpresa.DividasAtivaValidasNaoArquivadasOuPrescritas.All(da => da.DividaAtiva.DividaAtivaCobrancaValida != null 
                                                                                        && da.DividaAtiva.DividaAtivaCobrancaValida.PossuiPagamentoAtivo() 
                                                                                        && !da.DividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.PossuiPagamentoEmAtraso()) :
                    !anuidadeEmpresa.ParcelasAtivas.Any(p => p.ParcelaEstaAtrasadaPorDataAtual(dataAtual));

                if (estaEmDia) continue;

                AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} está com a anuidade do exercício {anuidadeEmpresa.Ano} em aberto!");
            }
            if (!EhValido) return;

            if (AnuidadesEmpresaValidas.Any(x => x.Titulo != null && x.Titulo.EhRenegociacao && x.ParcelasAtivas.All(p => !p.ParcelaEstaPaga)))
            {
                var anos = AnuidadesEmpresaValidas.Where(ap => ap.Titulo != null && ap.Titulo.EhRenegociacao && ap.ParcelasAtivas.All(p => !p.ParcelaEstaPaga)).Select(x => x.Ano);
                AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} renegociou a(s) anuidade(s) do(s) exercícios {string.Join(",", anos)} e ainda não consta pagamento de nenhuma parcela!");
            }

            if (dataAtual.Month > (int)EMes.MARÇO)
            {
                if (AnuidadesEmpresaValidas.All(x => x.Ano != dataAtual.Year))
                {
                    AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} não possui anuidade do exercício {dataAtual.Year} gerada!");
                    return;
                }

                if (AnuidadesEmpresaValidas.Any(x => x.Ano == dataAtual.Year && x.NaoQuitouNenhumaParcela))
                {
                    AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} está com a anuidade do exercício {dataAtual.Year} em aberto!");
                    return;
                }
            }

            if (dataAtual.Month < (int)EMes.ABRIL && !AnuidadeEstaParcelada(_exercicioAtual) && !PossuiAnuidadeExercicioAnteriorEmAberto(_exercicioAnterior)) return;
        }

        internal DateTime? ObterDataValidadeParaCertidao()
        {
            return ObterDataValidadeParaCertidao(Today);
        }

        public DateTime? ObterDataValidadeParaCertidao(DateTime dataAtual)
        {
            if (EhVisto) return DataValidadeVisto ?? MinValue;

            AtribuirDataPraVariaveisExercicioAtualEAnterior(dataAtual);

            var dataUltimoDiaMarcoAnoSubsequente = new DateTime(dataAtual.Year + 1, (int)EMes.MARÇO, 1).LastDayOfMonth();
            var dataValidade = new DateTime(_exercicioAnterior, (int)EMes.JANEIRO, 1);

            if (!TipoEmpresaPermiteGerarAnuidade() || !TipoEmpresaJuridicaPermiteGerarAnuidade() || PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade))
                return dataUltimoDiaMarcoAnoSubsequente;

            if (!AnuidadesEmpresaValidas.Any() || PossuiPrimeiraAnuidadeEmAberto()) return dataValidade;

            var datas = new List<DateTime> ();

            if (ExisteBaixaManualECrea())
                datas.Add(AnuidadesEmpresaValidas.OrderBy(_ => _.Ano).First(a => a.ParcelasAtivas.Any(p => p.EhBaixaManualECrea)).ParcelasAtivas.First(t => t.EhBaixaManualECrea).DataValidadePagamentoBaixaManual ?? dataValidade);

            //VERIFICA TODAS AS ANUIDADES
            if (AnuidadeDoExercicioEstaPaga(_exercicioAtual) && !PossuiAnuidadeExercicioAnteriorEmAberto(_exercicioAnterior))
                datas.Add(dataUltimoDiaMarcoAnoSubsequente);
            else
            {
                if (AnuidadeDoExercicioEstaPaga(_exercicioAnterior) && !PossuiAnuidadeDoExercicioGeradaAtiva(_exercicioAtual)
                        && dataAtual.Month <= (int)EMes.MARÇO)
                    datas.Add(new DateTime(_exercicioAtual, (int)EMes.MARÇO, 1).LastDayOfMonth());

                var anuidadesEmAberto = AnuidadesEmpresaValidas.Where(a => a.Ano <= _exercicioAtual && a.AnuidadeEmAbertoSemPagamento);
                foreach (var a in anuidadesEmAberto)
                {
                    if (a.Ano == _exercicioAtual && !a.EhParcelamento && dataAtual.Month <= (int)EMes.MARÇO)
                        datas.Add(new DateTime(_exercicioAtual, (int)EMes.MARÇO, 1).LastDayOfMonth());
                    else
                        datas.Add(a?.ObterProximaDataVencimento() ?? dataValidade);
                }
            }          

            return datas.Count > 0 ? datas.Min() : dataValidade;
        }

        internal void VerificaPossuiAnuidadesEmCobrancaNaDividaComPagamentoAtrasado(IEnumerable<AnuidadeEmpresa> anuidades)
        {
            foreach (var anuidade in anuidades)
            {
                if (AnuidadeEstaEmCobrancaNaDividaComPagamentoAtrasado(anuidade))
                    AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} possui anuidade em DÍVIDA ATIVA {anuidade.Ano} em aberto!");
            }
        }

        internal bool AnuidadeEstaEmCobrancaNaDividaComPagamentoAtrasado(AnuidadeEmpresa anuidadeEmpresa)
        {
            return anuidadeEmpresa.DividasAtivaValidasNaoArquivadasOuPrescritas.Any()
                    && anuidadeEmpresa.DividasAtivaValidasNaoArquivadasOuPrescritas.Any(da => da.DividaAtiva.DividaAtivaCobrancaValida == null
                                                                                                || da.DividaAtiva.DividaAtivaCobrancaValida != null
                                                                                                       && da.DividaAtiva.DividaAtivaCobrancaValida.PossuiPagamentoAtivo()
                                                                                                       && da.DividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.DividaAtivaTermoConfissao.PossuiParcelaEmAtraso());
        }

        internal bool ExisteAnuidadesEmCobrancaNaDividaComPagamentoAtrasado(IEnumerable<AnuidadeEmpresa> anuidades)
        {
            foreach (var anuidade in anuidades)
                if (AnuidadeEstaEmCobrancaNaDividaComPagamentoAtrasado(anuidade))
                    return true;
            return false;
        }

        internal DateTime ObterProximaDataVencimentoAnuidadesEmCobrancaNaDivida(IEnumerable<AnuidadeEmpresa> anuidades, DateTime data)
        {
            var datas = new List<DateTime>();
            foreach (var anuidade in anuidades)
            {
                foreach (var da in anuidade.DividasAtivaValidasNaoArquivadasOuPrescritas)
                    datas.Add(da.DividaAtiva.DividaAtivaCobrancaValida?.ControlePagamentoValido?.Pagamento?.DividaAtivaTermoConfissao?.ObterProximaDataVencimento() ?? data);
            }
            return datas.Count > 0 ? datas.Min() : data;
        }

        internal void AdicionarAnuidade(AnuidadeEmpresa anuidade)
        {
            if (anuidade.EstadoValido())
                AnuidadesEmpresa.Add(anuidade);
            else
                AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
        }

        internal void VerificaSePossuiAnuidadeAnteriorAoExercicioSemIniciarPagamentoOuEmAtrasoQueNaoEstaNaDivida(int exercicio)
        {
            if (!AnuidadesEmpresaValidasQueNaoEstaoNaDivida.Any(ap => ap.Ano < exercicio && (ap.NaoQuitouNenhumaParcela || ap.ExisteParcelamentoEmAtraso))) return;

            AdicionarQuebraDeRegra($"A empresa {RazaoSocial} possui anuidade de exercício anterior em aberto!");
        }

        internal void VerificaSePodeGerarDividaAnuidade(int exercicioDivida)
        {
            if (new AnuidadeEmpresa().PossuiAnuidadeDoExercicioGeradaAtiva(this, exercicioDivida))
            {
                AdicionarQuebraDeRegra($"Já existe uma anuidade gerada do exercício {exercicioDivida} para {RazaoSocial ?? Nome}!");
                return;
            }

            if (!DataRegistro.HasValue || DataRegistro.Value.Year <= exercicioDivida) return;

            AdicionarQuebraDeRegra($"O exercício {exercicioDivida} é menor que a data de registro {DataRegistro} da empresa {RazaoSocial ?? Nome}!");
        }

        internal bool PossuiAnuidadeCanceladaPorCobrancaDaDividaAtiva(int ano)
        {
            return AnuidadesEmpresa.Any(ae => ae.Ano == ano && ae.SituacaoValorID == ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA);
        }

        internal bool PossuiAnuidade(ESituacaoAnuidade situacao, int ano, ETipoAnuidade tipoAnuidadeValorID, int tituloID)
        {
            return AnuidadesEmpresa.Any(a => a.SituacaoValorID == situacao && a.Ano == ano && a.TipoAnuidadeValorID == tipoAnuidadeValorID && a.TituloID == tituloID);
        }

        internal bool PossuiAnuidade(ESituacaoAnuidade situacao, int ano, ETipoAnuidade tipoAnuidadeValorID)
        {
            return AnuidadesEmpresa.Any(a => a.SituacaoValorID == situacao && a.Ano == ano && a.TipoAnuidadeValorID == tipoAnuidadeValorID);
        }

        private void AtribuirDataPraVariaveisExercicioAtualEAnterior(DateTime dataAtual)
        {
            _exercicioAtual = dataAtual.Year;
            _exercicioAnterior = dataAtual.AddYears(-1).Year;
        }
        private void CancelarTituloAnuidadeProfissional(AnuidadeEmpresa anuidadeEmpresa, int usuarioID)
        {
            if (anuidadeEmpresa.Titulo == null || !anuidadeEmpresa.Titulo.EstaComASituacao(ESituacaoTitulo.ATIVO)) return;

            anuidadeEmpresa.Titulo.Cancelar(usuarioID);
            if (anuidadeEmpresa.Titulo.EhValido) return;

            AdicionarQuebrasDeRegra(anuidadeEmpresa.Titulo.ObterMensagens());
        }
    }
}