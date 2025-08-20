namespace Domain.Logic.Services.Anuidade.Renegociacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public partial class RenegociacaoAnuidadeService
    {
        private Titulo CancelarRenegociacaoEmpresaSistema(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            var empresaSistema = titulo.Pessoa as EmpresaSistema;

            var anuidadesParaCancelar = titulo.AnuidadesEmpresaAtivas.ToList();
            foreach (var anuidade in anuidadesParaCancelar)
            {
                anuidade.Cancelar(usuarioLogado.UsuarioID);
                if (anuidade.EhValido) continue;

                titulo.AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                return titulo;
            }

            foreach (var tituloOrigem in titulo.TitulosOrigemAtivos)
            {
                if (tituloOrigem.AnuidadesEmpresaAtivas.Any()
                    || empresaSistema.PossuiAnuidadeCanceladaPorCobrancaDaDividaAtiva(tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo())) continue;

                var anuidadeProporcionalCancelada = anuidadesParaCancelar.FirstOrDefault(a => a.TipoAnuidadeValorID != ETipoAnuidade.Integral && a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo());
                if (anuidadeProporcionalCancelada != null)
                    anuidadeEmpresaService.MontarDividaProporcional(tituloOrigem, anuidadeProporcionalCancelada.TipoAnuidadeValorID, anuidadeProporcionalCancelada.Ano, (EMes)(anuidadeProporcionalCancelada.DataSolicitacao?.Month ?? 0), usuarioLogado);
                else
                    anuidadeEmpresaService.MontarDivida(tituloOrigem, tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo(), usuarioLogado);

                if (tituloOrigem.EhValido) continue;

                titulo.AdicionarQuebrasDeRegra(tituloOrigem.ObterMensagens());
                return titulo;
            }

            return titulo;
        }
        private EmpresaSistema PodeGerarRenegociacaoSistema(EmpresaSistema empresaSistema, int? exercicio, UsuarioLogado usuarioLogado)
        {
            if (empresaSistema == null)
            {
                empresaSistema = new EmpresaSistema();
                empresaSistema.AdicionarQuebraDeRegra("Informe a empresa!");
                return empresaSistema;
            }

            if (usuarioLogado == null || !usuarioLogado.EhFuncionarioDoCrea) empresaSistema.EmpresaEstaAtiva();

            //empresaSistema.EmpresaEstaAtiva();
            var anuidadeEmpresa = new AnuidadeEmpresa();
            anuidadeEmpresa.VerificaSePossuiAnuidadeProporcionalDeInterrupcaoENaoEstaQuite(empresaSistema, exercicio);
            //empresaSistema.VerificaSePossuiRenegociacaoEmAberto();
            empresaSistema.VerificaSePossuiRenegociacaoEmAtraso();
            //anuidadeEmpresa.VerificaSePossuiTresOuMaisExerciciosEmAberto(empresaSistema);
            //anuidadeEmpresa.VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto(empresaSistema);
            anuidadeEmpresa.VerificaSePossuiParcelamentoIniciadoEComParcelasEmAtrasoSemEstarNaDivida(empresaSistema);
            anuidadeEmpresa.VerificaSePossuiAnuidadesASeremRenegociadas(empresaSistema, exercicio);
            if (!anuidadeEmpresa.EhValido)
            {
                empresaSistema.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
                return empresaSistema;
            }

            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicio(ref empresaSistema, exercicio);
            
            //TFS 6258 remover este impedimento
            //empresaSistema.VerificaSePossuiTermosDeConfissaoEmAtraso();
            
            if (!empresaSistema.EhValido) return empresaSistema;

            VerificaSeExisteCalendarioDeRecuperacaoDeCreditoParaExercicio(ref empresaSistema, exercicio);
            if (!empresaSistema.EhValido) return empresaSistema;

            AjustarDataInicioOperacao(empresaSistema.ObterAnuidadesASeremRenegociadas(exercicio).Select(a => a.Ano).ToList());

            var criterioCobrancaRenegociacao = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Renegociação_Anuidade_PJ, DataInicioOperacao.Year);

            if (criterioCobrancaRenegociacao.ExisteMultaNoPeriodo(DataInicioOperacao) || empresaSistema.QuantidadeDeExerciciosEmAberto() != 1) return empresaSistema;

            var anuidadeEmAberto = empresaSistema.AnuidadesEmpresa.First(ap => !ap.QuitouTodasAsParcelas);
            if (anuidadeEmAberto.Ano < DataInicioOperacao.Year) return empresaSistema;

            var acrescimo = criterioCobrancaRenegociacao.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            empresaSistema.AdicionarQuebraDeRegra($"Não é permitido renegociar anuidade do exercício antes de {acrescimo.DataInicio.ToShortDateString()}!");
            return empresaSistema;
        }
        private Titulo GerarRenegociacaoEmpresaSistema(RenegociarAnuidadePoco renegociarAnuidadePoco, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            if (!renegociarAnuidadePoco.EstadoValido())
            {
                titulo.AdicionarQuebrasDeRegra(renegociarAnuidadePoco.ObterMensagens());
                return titulo;
            }

            PodeGerarRenegociacaoSistema(renegociarAnuidadePoco.EmpresaSistema, renegociarAnuidadePoco.Exercicio, usuarioLogado);
            if (!renegociarAnuidadePoco.EmpresaSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(renegociarAnuidadePoco.EmpresaSistema.ObterMensagens());
                return titulo;
            }

            var anuidadesASeremRenegociadas = new List<AnuidadeEmpresa>(renegociarAnuidadePoco.EmpresaSistema.ObterAnuidadesASeremRenegociadas(renegociarAnuidadePoco.Exercicio));
            titulo = GerarRenegociacaoEmpresaSistema(renegociarAnuidadePoco.EmpresaSistema, renegociarAnuidadePoco, titulo, usuarioLogado);
            if (!titulo.EhValido) return titulo;

            var anuidadeEmpresa = new AnuidadeEmpresa();
            anuidadeEmpresa.VerificaSeTodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade.CANCELADA, titulo.TitulosOrigem.Select(to => to.AnuidadesEmpresa.Last()));
            anuidadeEmpresa.VerificaSeTodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(titulo.TitulosOrigem, anuidadesASeremRenegociadas);
            if (!anuidadeEmpresa.EhValido) titulo.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());

            using (var transacao = new TransactionScope())
            {
                SalvarRenegociacao(titulo);
                if (titulo.EhValido) anuidadeEmpresaService.InserirPorTitulo(titulo, ETipoAnuidade.Integral, usuarioLogado);

                SalvarQuantidadeDeDuodecimosEDataSolicitacao(titulo, anuidadesASeremRenegociadas);
                titulo.ValidarParcelamento();

                ConfiguraDataVencimentoGuiaParaDiaUtil(titulo);

                if (titulo.EhValido)
                {
                    titulo.AdicionarMensagem("Renegociação gerada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    titulo.LimparMensagem(ETipoMensagem.SUCESSO);
                    transacao.Dispose();
                }
            }

            return titulo;
        }
        private void SalvarQuantidadeDeDuodecimosEDataSolicitacao(Titulo titulo, List<AnuidadeEmpresa> anuidadesASeremRenegociadas)
        {
            if (!titulo.EhValido || !anuidadesASeremRenegociadas.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral)) return;

            foreach (var anuidade in anuidadesASeremRenegociadas.Where(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral))
            {
                titulo.AnuidadesEmpresaAtivas.Last(x => x.Ano == anuidade.Ano).InformarQuantidadeDuodecimoEDataSolicitacao(anuidade.QuantidadeDuodecimo ?? anuidade.DiferencaDeMesesParaCalculoAnuidadeRegistro((EMes)anuidade.Titulo.DataCadastro.Month), anuidade.DataSolicitacao ?? anuidade.Titulo.DataCadastro);
            }

            titulo.EhValido = repository.Atualizar(titulo);
        }
        private void MontarDividasRenegociacaoEmpresaSistema(RenegociarAnuidadePoco renegociarAnuidadePoco)
        {
            var criterioCobrancaAtual = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Renegociação_Anuidade_PJ, DataInicioOperacao.Year);

            foreach (var anuidade in renegociarAnuidadePoco.EmpresaSistema.ObterAnuidadesASeremRenegociadas(renegociarAnuidadePoco.Exercicio))
            {
                var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ, anuidade.Ano);
                var divida = new Divida(anuidade, criterioCobranca.ObterValorPelaFaixa(renegociarAnuidadePoco.EmpresaSistema.CapitalSocialAnuidade), anuidade.ReCalcularValorAnuidadeEmpresaSistema(criterioCobrancaAtual));

                if (anuidade.Ano < DataInicioOperacao.Year || (anuidade.TipoAnuidadeValorID == ETipoAnuidade.Integral || anuidade.QuantidadeDuodecimo == 12) && criterioCobranca.ExisteMultaNoPeriodo(DataInicioOperacao))
                    divida.ValorCorrigido += criterioCobrancaAtual.CalcularValorMultaIndependenteDoPeriodo(divida.ValorCorrigido);

                renegociarAnuidadePoco.Dividas.Add(divida);
            }
        }
        private Titulo GerarRenegociacaoEmpresaSistema(EmpresaSistema empresaSistema, RenegociarAnuidadePoco renegociarAnuidadePoco, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            var renegociacao = MontarRenegociacao(null, empresaSistema, renegociarAnuidadePoco.Exercicio, false);
            var parcelas = renegociacao.Parcelas.First(p => p.Key == renegociacao.Exercicio).Value.Where(p => p.Key == renegociarAnuidadePoco.QuantidadeDeParcelas);
            var dataVencimento = parcelas.First().Value.OrderBy(p => p.DataVencimento).Last().DataVencimento;
            var valorAnuidade = renegociacao.Dividas.Sum(d => d.ValorCorrigido);

            titulo = new Titulo(ETipoTitulo.À_Receber, ETipoCriterioCobranca.Renegociação_Anuidade_PJ, empresaSistema.PessoaID, valorAnuidade, dataVencimento, usuarioLogado.UsuarioID)
            {
                TotalParcelas = renegociarAnuidadePoco.QuantidadeDeParcelas.Value,
                Pessoa = empresaSistema
            };
            if (!titulo.EstadoValido(DataInicioOperacao)) return titulo;

            foreach (var divida in renegociacao.Dividas)
            {
                var criterioCobrancaAtual = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(divida.AnuidadeEmpresa.ObtemTipoCriterioDeAcordoComTipoAnuidade(), DataInicioOperacao.Year);
                var criterioCobrancaRenegociacao = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(divida.AnuidadeEmpresa.ObtemTipoCriterioRenegociacaoDeAcordoComTipoAnuidade(), DataInicioOperacao.Year);
                var criterioCobranca = divida.Exercicio == DataInicioOperacao.Year ? criterioCobrancaAtual : criterioCobrancaRenegociacao;

                divida.AnuidadeEmpresa.Titulo.Substituir(usuarioLogado.UsuarioID);
                if (!divida.AnuidadeEmpresa.Titulo.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(divida.AnuidadeEmpresa.Titulo.ObterMensagens());
                    return titulo;
                }

                divida.AnuidadeEmpresa.Cancelar(usuarioLogado.UsuarioID);
                titulo.TitulosOrigem.Add(divida.AnuidadeEmpresa.Titulo);

                // cria as parcelas da renegociação
                var dataVencimentoPrimeiraParcela = DataInicioOperacao.LastDayOfMonth().Date;
                var dataVencimentoParcelaAnterior = dataVencimentoPrimeiraParcela;
                var valor = decimal.Round(divida.AnuidadeEmpresa.ReCalcularValorAnuidadeEmpresaSistema( criterioCobranca) / renegociarAnuidadePoco.QuantidadeDeParcelas.Value, 2);

                for (var numeroParcela = 1; numeroParcela <= renegociarAnuidadePoco.QuantidadeDeParcelas; numeroParcela++)
                {
                    var dataVencimentoParcela = numeroParcela == 1 ? dataVencimentoPrimeiraParcela : dataVencimentoParcelaAnterior.NextMonth().LastDayOfMonth();
                    dataVencimentoParcelaAnterior = dataVencimentoParcela;

                    var naturezaFinanceira = criterioCobranca.ObterFaixaPeloIntervalo(empresaSistema.CapitalSocialAnuidade).NaturezaFinanceira;

                    var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50PorCentoQuandoHouver(criterioCobranca, naturezaFinanceira, empresaSistema, divida.Exercicio, valor, dataVencimentoParcela, numeroParcela, usuarioLogado.UsuarioID);
                    if (!titulo.AdicionarGuia(guia, DataInicioOperacao)) return titulo;

                    if (divida.Exercicio < DataInicioOperacao.Year || divida.TipoAnuidade == ETipoAnuidade.Integral && criterioCobranca.ExisteMultaNoPeriodo(DataInicioOperacao))
                    {
                        var valorMulta = criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valor);
                        var acrescimoDecrescimo = criterioCobranca.AcrescimosDecrescimos.First(ac => ac.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa);
                        var guiaMulta = new Guia(usuarioLogado.UsuarioID, valorMulta, divida.Exercicio, criterioCobranca, acrescimoDecrescimo.NaturezaFinanceira, acrescimoDecrescimo, dataVencimentoParcela, numeroParcela, EFormaPagamento.Boleto_Bancário);
                        if (!titulo.AdicionarGuia(guiaMulta, DataInicioOperacao)) return titulo;
                    }
                    else if ((divida.TipoAnuidade == ETipoAnuidade.Integral || divida.AnuidadeEmpresa.QuantidadeDuodecimo == 12) && renegociarAnuidadePoco.QuantidadeDeParcelas == 1)
                        guia.ValorDesconto = criterioCobranca.CalculaValorDeDesconto(valor, DataInicioOperacao);
                }
            }

            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(DataInicioOperacao);
            //if (!titulo.EhValido) return titulo;

            //foreach (var guias in titulo.Guias.GroupBy(g => g.NumeroParcela))
            //{
            //    var mensagem = $"{titulo.EnumTipoCriterioCobrancaID.Descricao()}, referente ao(s) exercício(s) {string.Join(",", renegociacao.Dividas.Select(x => x.AnuidadeEmpresa.Ano))}, Parcela {guias.Key}/{renegociarAnuidadePoco.QuantidadeDeParcelas}";
            //    var boleto = boletoService.GerarBoleto(guias, empresaSistema, mensagem, string.Empty, usuarioLogado);
            //    if (boleto.EhValido) continue;

            //    titulo.AdicionarQuebrasDeRegra(boleto.ObterMensagens());
            //    return titulo;
            //}

            return titulo;
        }
        private void VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicio(ref EmpresaSistema empresaSistema, int? exercicio)
        {
            // O método ObterAnuidadesASeremRenegociadas já traz as anuidades que não estão na dívida ou situacao encaminhar para a dívida
            foreach (var exercicioAnuidade in empresaSistema.ObterAnuidadesASeremRenegociadas(exercicio))
            {
                empresaSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(exercicioAnuidade.Ano);
                empresaSistema.VerificaSePossuiDividaAtivaValidaParaExercicio(exercicioAnuidade.Ano);
            }
        }
        private void VerificaSeExisteCalendarioDeRecuperacaoDeCreditoParaExercicio(ref EmpresaSistema empresaSistema, int? exercicio)
        {
            var calendario = recuperacaoCreditoCalendarioRepository.ObterCalendarioVigente();
            if (calendario == null) return;

            foreach (var exercicioAnuidade in empresaSistema.ObterAnuidadesASeremRenegociadas(exercicio))
            {
                if (exercicioAnuidade.Ano > calendario.DataLimiteDebito.Year) continue;

                empresaSistema.AdicionarQuebraDeRegra($"A anuidade do exercício {exercicioAnuidade.Ano} deve ser renegociada pelo programa de Recuperação de Crédito - {calendario.Exercicio}!");
            }
        }
        
    }
}