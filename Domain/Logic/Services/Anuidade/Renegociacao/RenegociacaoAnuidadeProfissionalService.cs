namespace Domain.Logic.Services.Anuidade.Renegociacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public partial class RenegociacaoAnuidadeService
    {
        private Titulo CancelarRenegociacaoProfissionalSistema(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            var anuidadesParaCancelar = titulo.AnuidadesProfissionalAtivas.ToList();
            foreach (var anuidade in anuidadesParaCancelar)
            {
                anuidade.Cancelar(usuarioLogado.UsuarioID);
                if (anuidade.EhValido) continue;

                titulo.AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                return titulo;
            }

            foreach (var tituloOrigem in titulo.TitulosOrigemAtivos)
            {
                if (tituloOrigem.AnuidadesProfissionalAtivas.Any()
                    || (titulo.Pessoa as ProfissionalSistema).PossuiAnuidadeCanceladaPorCobrancaDaDividaAtiva(tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo())) continue;

                var anuidadeProporcionalCancelada = anuidadesParaCancelar.FirstOrDefault(a => a.TipoAnuidadeValorID != ETipoAnuidade.Integral && a.Ano == tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo());
                if (anuidadeProporcionalCancelada != null)
                    anuidadeProfissionalService.MontarDividaProporcional(tituloOrigem, anuidadeProporcionalCancelada.TipoAnuidadeValorID, anuidadeProporcionalCancelada.Ano, (EMes)(anuidadeProporcionalCancelada.DataSolicitacao?.Month ?? 0), usuarioLogado);
                else
                    anuidadeProfissionalService.MontarDivida(tituloOrigem, tituloOrigem.ObterExercicioDaDataDeVencimentoDoTitulo(), usuarioLogado);

                if (tituloOrigem.EhValido) continue;

                titulo.AdicionarQuebrasDeRegra(tituloOrigem.ObterMensagens());
                return titulo;
            }

            return titulo;
        }
        private ProfissionalSistema PodeGerarRenegociacaoProfissionalSistema(ProfissionalSistema profissional, int exercicio, UsuarioLogado usuarioLogado)
        {
            if (profissional == null)
            {
                profissional = new ProfissionalSistema();
                profissional.AdicionarQuebraDeRegra("Informe o profissional!");
                return profissional;
            }

            if (usuarioLogado == null || !usuarioLogado.EhFuncionarioDoCrea) profissional.ProfissionalEsta(ESituacaoProfissionalSistema.ATIVO);

            profissional.VerificaSePodeGerarRenegociacao(exercicio);
            if (!profissional.EhValido)
                return profissional;

            // As anuidades geradas para situacao em Divida Ativa não devem impedir de gerar uma nova renegociação
            // O método ObterAnuidadesASeremRenegociadas já traz as anuidades que não estão na dívida ou situacao encaminhar para a dívida
            profissional.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios(profissional.ObterAnuidadesASeremRenegociadas(exercicio).Select(x=>x.Ano).ToList());

            //TFS 6258 remover este impedimento
            //profissional.VerificaSePossuiTermosDeConfissaoEmAtraso();
            
            if (!profissional.EhValido) return profissional;

            VerificaSeExisteCalendarioDeRecuperacaoDeCreditoParaExercicio(ref profissional, exercicio);
            if (!profissional.EhValido) return profissional;

            AjustarDataInicioOperacao(profissional.ObterAnuidadesASeremRenegociadas(exercicio).Select(a => a.Ano).ToList());

            var criterioCobrancaRenegociacao = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior, DataInicioOperacao.Year);

            if (criterioCobrancaRenegociacao == null)
            {
                profissional.AdicionarQuebraDeRegra($"Não é foi possível obter o critério cobrança de renegociação do exercício {DataInicioOperacao.Year}!");
                return profissional;
            }

            if (criterioCobrancaRenegociacao.ExisteMultaNoPeriodo(DataInicioOperacao) || profissional.QuantidadeDeExerciciosEmAberto() != 1) return profissional;

            var anuidadeEmAberto = profissional.AnuidadesProfissionalValidas.First(ap => !ap.QuitouTodasAsParcelas);
            if (anuidadeEmAberto.Ano < DataInicioOperacao.Year) return profissional;

            var acrescimo = criterioCobrancaRenegociacao.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            profissional.AdicionarQuebraDeRegra($"Não é permitido renegociar anuidade do exercício antes de {acrescimo.DataInicio.ToShortDateString()}!");
            return profissional;
        }
        private Titulo GerarRenegociacaoProfissionalSistema(RenegociarAnuidadePoco renegociarAnuidadePoco, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            if (!renegociarAnuidadePoco.EstadoValido())
            {
                titulo.AdicionarQuebrasDeRegra(renegociarAnuidadePoco.ObterMensagens());
                return titulo;
            }

            renegociarAnuidadePoco.ProfissionalSistema = PodeGerarRenegociacaoProfissionalSistema(renegociarAnuidadePoco.ProfissionalSistema, renegociarAnuidadePoco.Exercicio, usuarioLogado);
            if (!renegociarAnuidadePoco.ProfissionalSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(renegociarAnuidadePoco.ProfissionalSistema.ObterMensagens());
                return titulo;
            }

            var anuidadesASeremRenegociadas = new List<AnuidadeProfissional>(renegociarAnuidadePoco.ProfissionalSistema.ObterAnuidadesASeremRenegociadas(renegociarAnuidadePoco.Exercicio));
            titulo = GerarRenegociacaoProfissionalSistema(renegociarAnuidadePoco, titulo, usuarioLogado);
            if (!titulo.EhValido) return titulo;

            var anuidadeProfissional = new AnuidadeProfissional();
            anuidadeProfissional.VerificaSeTodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade.CANCELADA, titulo.TitulosOrigem.Select(to => to.AnuidadesProfissional.Last()));
            anuidadeProfissional.VerificaSeTodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(titulo.TitulosOrigem, anuidadesASeremRenegociadas);
            if (!anuidadeProfissional.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
                return titulo;
            }

            using (var transacao = new TransactionScope())
            {
                SalvarRenegociacao(titulo);

                if (titulo.EhValido) anuidadeProfissionalService.InserirPorTitulo(titulo, ETipoAnuidade.Integral, usuarioLogado);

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
        private void SalvarQuantidadeDeDuodecimosEDataSolicitacao(Titulo titulo, List<AnuidadeProfissional> anuidadesASeremRenegociadas)
        {
            if (!titulo.EhValido || !anuidadesASeremRenegociadas.Any(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral)) return;

            foreach (var anuidade in anuidadesASeremRenegociadas.Where(x => x.TipoAnuidadeValorID != ETipoAnuidade.Integral))
            {
                titulo.AnuidadesProfissionalAtivas.Last(x => x.Ano == anuidade.Ano).InformarQuantidadeDuodecimoEDataSolicitacao(anuidade.QuantidadeDuodecimo ?? anuidade.DiferencaDeMesesParaCalculoAnuidadeRegistro((EMes)anuidade.Titulo.DataCadastro.Month), anuidade.DataSolicitacao ?? anuidade.Titulo.DataCadastro);
            }

            titulo.EhValido = repository.Atualizar(titulo);
        }
        private void MontarDividasRenegociacaoProfissionalSistema(RenegociarAnuidadePoco renegociarAnuidadePoco)
        {
            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();

            foreach (var anuidade in renegociarAnuidadePoco.ProfissionalSistema.ObterAnuidadesASeremRenegociadas(renegociarAnuidadePoco.Exercicio))
            {
                var criterioCobrancaAtual = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(anuidade.ObtemTipoCriterioDeAcordoComTipoAnuidade(), DataInicioOperacao.Year);
                var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(anuidade.ObtemTipoCriterioDeAcordoComTipoAnuidade(), anuidade.Ano) ?? criterioCobrancaAtual;
                decimal valor = anuidade.TipoAnuidadeValorID == ETipoAnuidade.Integral ? criterioCobranca.Valor ?? 0 : CalcularValorAnuidadeProfissionalSistema(anuidade, criterioCobranca, DataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
                decimal valorCorrigido = CalcularValorAnuidadeProfissionalSistema(anuidade, criterioCobrancaAtual, criterioCobranca, DataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);

                var divida = new Divida(anuidade, valor, valorCorrigido);

                if (anuidade.Ano < DataInicioOperacao.Year || anuidade.TipoAnuidadeValorID == ETipoAnuidade.Integral && criterioCobranca.ExisteMultaNoPeriodo(DataInicioOperacao))
                    divida.ValorCorrigido += criterioCobrancaAtual.CalcularValorMultaIndependenteDoPeriodo(divida.ValorCorrigido);

                renegociarAnuidadePoco.Dividas.Add(divida);
            }
        }
        private decimal CalcularValorAnuidadeProfissionalSistema(AnuidadeProfissional anuidade, CriterioCobranca criterioCobranca, DateTime dataInicioOperacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            return CalcularValorAnuidadeProfissionalSistema(anuidade, criterioCobranca, null, dataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
        }
        private decimal CalcularValorAnuidadeProfissionalSistema(AnuidadeProfissional anuidade, CriterioCobranca criterioCobranca, CriterioCobranca criterioOriginal, DateTime dataInicioOperacao, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            DateTime dataSolicitacao = anuidade.DataSolicitacao ?? anuidade.Titulo.DataCadastro;

            switch (anuidade.TipoAnuidadeValorID)
            {
                case ETipoAnuidade.Primeira_Anuidade:
                    return criterioOriginal != null ? anuidade.CalculaValorAnuidadeRegistroRenegociacao(anuidade.ProfissionalSistema, criterioCobranca, criterioOriginal, dataSolicitacao, (EMes)dataSolicitacao.Month, exercicioLimiteDescontoEmpresarioIndividual) : anuidade.CalculaValorAnuidadeRegistro(anuidade.ProfissionalSistema, criterioCobranca, dataSolicitacao, (EMes)dataSolicitacao.Month, exercicioLimiteDescontoEmpresarioIndividual);
                case ETipoAnuidade.Proporcional_de_Reabilitação:
                case ETipoAnuidade.Complementar:
                    if(dataSolicitacao.Year != criterioCobranca.AnoReferencia)
                        dataSolicitacao = new DateTime(criterioCobranca.AnoReferencia,dataSolicitacao.Month,dataSolicitacao.Day);
                    return anuidade.CalcularValorAnuidadeDuodecimo(dataSolicitacao, anuidade.ProfissionalSistema, anuidade.Ano, criterioCobranca, exercicioLimiteDescontoEmpresarioIndividual);
                case ETipoAnuidade.Proporcional_de_Interrupção:
                    return anuidade.CalculaValorAtualizacaoAnuidadeInterrupcaoSemMulta(anuidade.ProfissionalSistema, criterioCobranca, dataInicioOperacao,anuidade.Ano,(EMes)dataSolicitacao.Month, exercicioLimiteDescontoEmpresarioIndividual);
                default:
                    return anuidade.CalculaValorAnuidadeIndividualSemMulta(dataInicioOperacao, anuidade.ProfissionalSistema, anuidade.Ano, criterioCobranca, exercicioLimiteDescontoEmpresarioIndividual);
            }
        }
        private Titulo GerarRenegociacaoProfissionalSistema(RenegociarAnuidadePoco renegociarAnuidadePoco, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            var renegociacao = MontarRenegociacao(renegociarAnuidadePoco.ProfissionalSistema, null, renegociarAnuidadePoco.Exercicio, false);
            var parcelas = renegociacao.Parcelas.First(p => p.Key == renegociacao.Exercicio).Value.Where(p => p.Key == renegociarAnuidadePoco.QuantidadeDeParcelas);
            var dataVencimento = parcelas.First().Value.OrderBy(p => p.DataVencimento).Last().DataVencimento;
            var valorAnuidade = renegociacao.Dividas.Sum(d => d.ValorCorrigido);
            var tipoCriterio = renegociacao.Dividas.First().TipoCriterioCobranca;
            var tipoCriterioCobrancaAnuidadeRenegociacao = tipoCriterio == ETipoCriterioCobranca.Anuidade_PF________Nível_Superior ? ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior : ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico;

            titulo = new Titulo(ETipoTitulo.À_Receber, tipoCriterioCobrancaAnuidadeRenegociacao, renegociarAnuidadePoco.ProfissionalSistema.PessoaID, valorAnuidade, dataVencimento, usuarioLogado.UsuarioID)
            {
                TotalParcelas = renegociarAnuidadePoco.QuantidadeDeParcelas ?? 0,
                Pessoa = renegociarAnuidadePoco.ProfissionalSistema
            };
            if (!titulo.EstadoValido(DataInicioOperacao)) return titulo;

            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();

            foreach (var divida in renegociacao.Dividas)
            {
                var criterioCobrancaOriginal = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(divida.AnuidadeProfissional.ObtemTipoCriterioDeAcordoComTipoAnuidade(), divida.AnuidadeProfissional.Ano);
                var criterioCobrancaAtual = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(divida.AnuidadeProfissional.ObtemTipoCriterioDeAcordoComTipoAnuidade(), DataInicioOperacao.Year);
                var criterioCobrancaRenegociacao = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(divida.AnuidadeProfissional.ObtemTipoCriterioRenegociacaoDeAcordoComTipoAnuidade(), DataInicioOperacao.Year);
                var criterioCobranca = divida.Exercicio == DataInicioOperacao.Year ? criterioCobrancaAtual : criterioCobrancaRenegociacao;

                divida.AnuidadeProfissional.Titulo.Substituir(usuarioLogado.UsuarioID);
                if (!divida.AnuidadeProfissional.Titulo.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(divida.AnuidadeProfissional.Titulo.ObterMensagens());
                    return titulo;
                }
                divida.AnuidadeProfissional.Cancelar(usuarioLogado.UsuarioID);
                titulo.TitulosOrigem.Add(divida.AnuidadeProfissional.Titulo);

                // cria as parcelas da renegociação
                var dataVencimentoPrimeiraParcela = DataInicioOperacao.LastDayOfMonth().Date;
                var dataVencimentoParcelaAnterior = dataVencimentoPrimeiraParcela;
                var valor = decimal.Round(CalcularValorAnuidadeProfissionalSistema(divida.AnuidadeProfissional, criterioCobranca, criterioCobrancaOriginal, DataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual) / renegociarAnuidadePoco.QuantidadeDeParcelas ?? 1, 2);
                var valorMulta = criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valor);

                for (var numeroParcela = 1; numeroParcela <= renegociarAnuidadePoco.QuantidadeDeParcelas; numeroParcela++)
                {
                    var dataVencimentoParcela = numeroParcela == 1 ? dataVencimentoPrimeiraParcela : dataVencimentoParcelaAnterior.NextMonth().LastDayOfMonth();
                    dataVencimentoParcelaAnterior = dataVencimentoParcela;

                    var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50Ou90PorCentoQuandoHouver(criterioCobranca, renegociarAnuidadePoco.ProfissionalSistema, divida.AnuidadeProfissional.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade, divida.Exercicio, valor, dataVencimentoParcela, numeroParcela, DataInicioOperacao, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
                    if (!titulo.AdicionarGuia(guia, DataInicioOperacao)) return titulo;

                    if (divida.Exercicio < DataInicioOperacao.Year || divida.TipoAnuidade == ETipoAnuidade.Integral && criterioCobranca.ExisteMultaNoPeriodo(DataInicioOperacao))
                    {
                        var acrescimoDecrescimo = criterioCobranca.AcrescimosDecrescimos.First(ac => ac.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa);
                        var guiaMulta = new Guia(usuarioLogado.UsuarioID, valorMulta, divida.Exercicio, criterioCobranca, acrescimoDecrescimo.NaturezaFinanceira, acrescimoDecrescimo, dataVencimentoParcela, numeroParcela, EFormaPagamento.Boleto_Bancário);
                        if (!titulo.AdicionarGuia(guiaMulta, DataInicioOperacao)) return titulo;
                    }
                    else if ((divida.TipoAnuidade == ETipoAnuidade.Integral || divida.AnuidadeProfissional.QuantidadeDuodecimo == 12) && renegociarAnuidadePoco.QuantidadeDeParcelas == 1 && divida.AnuidadeProfissional.PodeConcederDesconto10Ou5PorCento(renegociarAnuidadePoco.ProfissionalSistema, criterioCobranca, DataInicioOperacao, divida.Exercicio, exercicioLimiteDescontoEmpresarioIndividual))
                        guia.ValorDesconto = criterioCobranca.CalculaValorDeDesconto(valor, DataInicioOperacao);
                }
            }

            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(DataInicioOperacao);

            return titulo;
        }
        private void VerificaSeExisteCalendarioDeRecuperacaoDeCreditoParaExercicio(ref ProfissionalSistema profissionalSistema, int exercicio)
        {
            var calendario = recuperacaoCreditoCalendarioRepository.ObterCalendarioVigente();
            if (calendario == null) return;

            foreach (var exercicioAnuidade in profissionalSistema.ObterAnuidadesASeremRenegociadas(exercicio))
            {
                calendario.VerificaSeExigeRenegociacaoPeloProgramaDeRecuperacao(exercicioAnuidade.Ano);

                if (calendario.EhValido) continue;

                profissionalSistema.AdicionarQuebrasDeRegra(calendario.ObterMensagens());
                break;
            }
        }
        private int? ObterExercicioLimiteDescontoEmpresarioIndividual()
        {
            return configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro;
        }
    }
}