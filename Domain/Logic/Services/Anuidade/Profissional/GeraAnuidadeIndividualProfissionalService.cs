namespace Domain.Logic.Services.Anuidade.Profissional
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class GeraAnuidadeProfissionalService
    {
        /// <summary>
        /// Método utilizado somente para testes
        /// </summary>
        /// <param name="profissionalSistema"></param>
        /// <param name="exercicioGerarAnuidade"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <param name="ehGeracaoAnuidadeAutomatica"></param>
        /// <param name="usuarioLogado"></param>
        /// <returns></returns>
        public Titulo GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, DateTime dataInicioOperacao, bool ehGeracaoAnuidadeAutomatica, UsuarioLogado usuarioLogado)
        {
            DataInicioOperacao = dataInicioOperacao;
            return GerarAnuidadeIndividual(profissionalSistema, exercicioGerarAnuidade, ehGeracaoAnuidadeAutomatica, usuarioLogado);
        }

        /// <summary>
        /// Método utilizado somente para testes
        /// </summary>
        /// <param name="profissionalSistema"></param>
        /// <param name="exercicioGerarAnuidade"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <param name="usuarioLogado"></param>
        /// <returns></returns>
        public Titulo GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, DateTime dataInicioOperacao, UsuarioLogado usuarioLogado)
        {
            DataInicioOperacao = dataInicioOperacao;
            return GerarAnuidadeIndividual(profissionalSistema, exercicioGerarAnuidade, false, usuarioLogado);
        }

        public Titulo GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeIndividual(profissionalSistema, exercicioGerarAnuidade, false, usuarioLogado);
        }

        public Titulo GerarAnuidadeIndividualAutomatica(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeIndividual(profissionalSistema, exercicioGerarAnuidade, true, usuarioLogado);
        }

        private Titulo GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, bool ehGeracaoAnuidadeAutomatica, UsuarioLogado usuarioLogado)
        {
            if (exercicioGerarAnuidade > DataInicioOperacao.Year) DataInicioOperacao = new DateTime(exercicioGerarAnuidade, (int)EMes.JANEIRO, 1);

            var titulo = new Titulo();
            if (profissionalSistema == null)
            {
                titulo.AdicionarQuebraDeRegra("Obrigatório informar o profissional!");
                return titulo;
            }

            if (exercicioGerarAnuidade < Today.Year)
            {
                titulo.AdicionarQuebraDeRegra($"Não é permitido gerar anuidade menor que o exercício {Today.Year} !");
                return titulo;
            }

            titulo = ValidarProfissionalSistemaAtivo(profissionalSistema, titulo, exercicioGerarAnuidade, ehGeracaoAnuidadeAutomatica);
            if (!titulo.EhValido) return titulo;

            var anuidadeProfissional = new AnuidadeProfissional();
            titulo = ValidarAnuidadeProfissional(profissionalSistema, titulo, exercicioGerarAnuidade);
            if (!titulo.EhValido) return titulo;

            profissionalSistema.CancelarAnuidadeDoExercicioGeradaAtivaSemBoletoQuandoHouver(exercicioGerarAnuidade, usuarioLogado.UsuarioID);
            if (!profissionalSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return titulo;
            }

            var deveGerarRenegociacao = profissionalSistema.PossuiAnuidadeExercicioAnteriorEmAbertoGeradaPeloCreaQueNaoEstaNaDividaAtiva(DataInicioOperacao.Year);
            if (deveGerarRenegociacao)
            {
                profissionalSistema.VerificaSePodeGerarRenegociacao(exercicioGerarAnuidade);
                if (!profissionalSistema.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                    return titulo;
                }

                var anuidadesParaRenegociar = profissionalSistema.ObterAnuidadesASeremRenegociadas(exercicioGerarAnuidade).ToList();
                if (anuidadesParaRenegociar.Any(a => a.TipoCriterioCobrancaID != (ETipoCriterioCobrancaAnuidadeProfissional)profissionalSistema.TipoCriterioCobrancaAnuidade))
                {
                    titulo.AdicionarQuebraDeRegra("Não é permitido renegociar anuidades de níveis diferentes(Superior e Médio) ao mesmo tempo!");
                    return titulo;
                }

                var exercicioAnterior = exercicioGerarAnuidade - 1;
                if (anuidadesParaRenegociar.All(a => a.Ano != exercicioAnterior))
                {
                    titulo.AdicionarQuebraDeRegra($"Não é permitido renegociar anuidades de {anuidadesParaRenegociar.Min(a => a.Ano)} com {exercicioGerarAnuidade}!");
                    return titulo;
                }
            }

            var tipoCriterioCobrancaID = deveGerarRenegociacao ? profissionalSistema.TipoCriterioCobrancaAnuidadeRenegociacao : profissionalSistema.TipoCriterioCobrancaAnuidade;
            var criterioAtual = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade, exercicioGerarAnuidade);
            criterioAtual.CriterioValidoParaGerarAnuidadeProfissionalSistema();
            if (!criterioAtual.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioAtual.ObterMensagens());
                return titulo;
            }

            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)tipoCriterioCobrancaID, exercicioGerarAnuidade);
            criterioCobranca.CriterioValidoParaGerarAnuidadeProfissionalSistema();
            if (!criterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
                return titulo;
            }

            titulo = ValidarCriterios(profissionalSistema, exercicioGerarAnuidade, criterioAtual, titulo, criterioCobranca, tipoCriterioCobrancaID);
            if (!titulo.EhValido) return titulo;

            var mesVencimento = new[] { EMes.JANEIRO, EMes.FEVEREIRO }.Contains((EMes)DataInicioOperacao.Month) ? (int)EMes.MARÇO : DataInicioOperacao.Month;
            var dataVencimento = new DateTime(DataInicioOperacao.Year, mesVencimento, 1).LastDayOfMonth();
            var exercicioLimiteDescontoEmpresarioIndividual = ObterExercicioLimiteDescontoEmpresarioIndividual();
            var valorAnuidade = anuidadeProfissional.CalculaValorAnuidade(DataInicioOperacao, profissionalSistema, exercicioGerarAnuidade, criterioCobranca, exercicioLimiteDescontoEmpresarioIndividual);

            titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)tipoCriterioCobrancaID, profissionalSistema.PessoaID, valorAnuidade, dataVencimento, usuarioLogado.UsuarioID)
            {
                Pessoa = profissionalSistema
            };
            if (!titulo.EstadoValido()) return titulo;

            var dataVencimentoGuia = ObterDataVencimentoGuia(criterioAtual, DataInicioOperacao);
            var guia = GerarGuiaDoExercicio(criterioAtual, profissionalSistema, exercicioGerarAnuidade, anuidadeProfissional, dataVencimentoGuia, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
            if (!titulo.EhValido || !titulo.AdicionarGuia(guia)) return titulo;

            if (criterioCobranca.ExisteMultaNoPeriodo(DataInicioOperacao))
            {
                var guiaMulta = GerarGuiaMultaAnuidadeProfissional(criterioCobranca, dataVencimento, guia.Valor, exercicioGerarAnuidade, usuarioLogado.UsuarioID);
                if (!titulo.AdicionarGuia(guiaMulta)) return titulo;
            }

            if (deveGerarRenegociacao)
            {
                titulo = GerarGuiasRenegociacaoAnuidadeIndividualEAssociarTitulosOrigem(titulo, profissionalSistema, criterioCobranca, dataVencimentoGuia, anuidadeProfissional, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
                if (!titulo.EhValido) return titulo;

                titulo = AdicionarAnuidadeCorrenteNaRenegociacao(titulo, profissionalSistema, criterioAtual, exercicioGerarAnuidade, anuidadeProfissional, usuarioLogado.UsuarioID, exercicioLimiteDescontoEmpresarioIndividual);
                if (!titulo.EhValido) return titulo;

                titulo.VerificaSeTituloDeRenegociacaoPossuiTitulosDeOrigem();
                titulo.VerificaSeTodosOsTitulosDeOrigemEstaoComASituacao(ESituacaoTitulo.SUBSTITUÍDO);
                titulo.VerificaSeTodasAsGuiasDosTitulosDeOrigemEstaoComASituacaoDiferenteAtiva();
                anuidadeProfissional.VerificaSeTodasAsAnuidadesDeOrigemEstaoComASituacao(ESituacaoAnuidade.CANCELADA, titulo.TitulosOrigem.Where(to => to.Guias.Any()).Select(to => to.AnuidadesProfissional.Last()));
                if (!titulo.EhValido) return titulo;
            }


            VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas(titulo);

            if (!titulo.EhValido) return titulo;

            titulo.AnuidadesProfissional = _anuidadeProfissionalService.MontarAnuidades(titulo, ETipoAnuidade.Integral, usuarioLogado);
            if (!titulo.EhValido) return titulo;

            if (ehGeracaoAnuidadeAutomatica) return titulo;

            titulo.EhValido = _repository.Inserir(titulo);
            if (titulo.EhValido)
                titulo.AdicionarMensagemDeSucesso("Anuidade gerada com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");

            return titulo;
        }
        private DateTime ObterDataVencimentoGuia(CriterioCobranca criterioAtual, DateTime dataInicioOperacao)
        {
            if (criterioAtual.ExisteDescontoNoPeriodo(dataInicioOperacao))
                return criterioAtual.ObterDataFimDoDesconto(dataInicioOperacao);

            if (dataInicioOperacao.Year == criterioAtual.AnoReferencia && !criterioAtual.ExisteMultaNoPeriodo(dataInicioOperacao))
                return criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa).DataInicio.AddDays(-1);

            return _feriadoRepository.ObterDiaUtilMaisProximo(dataInicioOperacao.LastDayOfMonth());
        }
        private Titulo ValidarAnuidadeProfissional(ProfissionalSistema profissionalSistema, Titulo titulo, int exercicioGerarAnuidade)
        {
            //DOIS OU MAIX EXERCICIOS EM ABERTO PODE GERAR
            //profissionalSistema.VerificaSePossuiTresOuMaisExerciciosEmAberto();
            //profissionalSistema.VerificaSePossuiDoisOuMaisExerciciosEmAbertoDiferenteDoExercicio(exercicioGerarAnuidade);

            profissionalSistema.VerificaSePossuiAnuidadeDiferenteDeIntegralEmAberto();
            profissionalSistema.VerificaSePossuiRenegociacaoEmAberto();
            profissionalSistema.VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto();
            profissionalSistema.VerificaSePossuiAnuidadeAnteriorAoExercicio(exercicioGerarAnuidade);
            profissionalSistema.VerificaSePossuiAnuidadeRecebidaDoConfeaEmAberto();
            profissionalSistema.VerificaSePossuiAnuidadeDoExercicioGeradaAtivaComBoleto(exercicioGerarAnuidade);

            if (!profissionalSistema.EhValido)
                titulo.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());

            return titulo;
        }
        private Titulo ValidarCriterios(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, CriterioCobranca criterioAtual, Titulo titulo, CriterioCobranca criterioCobranca, ETipoCriterioCobrancaAnuidade tipoCriterioCobrancaID)
        {
            if (criterioAtual == null)
            {
                titulo.AdicionarQuebraDeRegra($"Não foi possível localizar o critério de {profissionalSistema.TipoCriterioCobrancaAnuidade.Descricao()} para o ano de {exercicioGerarAnuidade}<!strong>!");
                return titulo;
            }

            criterioAtual.CriterioValidoParaGerarAnuidadeProfissionalSistema();
            if (!criterioAtual.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioAtual.ObterMensagens());
                return titulo;
            }

            if (criterioCobranca == null)
            {
                titulo.AdicionarQuebraDeRegra($"Não foi possível localizar o critério de {tipoCriterioCobrancaID.Descricao()} para o ano de {exercicioGerarAnuidade}<!strong>!");
                return titulo;
            }

            criterioCobranca.CriterioValidoParaGerarAnuidadeProfissionalSistema();
            if (criterioCobranca.EhValido) return titulo;

            titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
            return titulo;
        }
        private Titulo GerarGuiasRenegociacaoAnuidadeIndividualEAssociarTitulosOrigem(Titulo titulo, ProfissionalSistema profissionalSistema, CriterioCobranca criterioCobranca, DateTime dataVencimento, AnuidadeProfissional anuidadeProfissional, int usuarioID, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var anuidadesEmAtraso = profissionalSistema.AnuidadesProfissionalValidas.Where(ap => !ap.DividasAtivaValidas.Any() && ap.AnuidadeEmAbertoSemPagamento && ap.Ano < DataInicioOperacao.Year);
            foreach (var anuidade in anuidadesEmAtraso)
            {
                var tituloSubstituir = anuidade.Titulo;
                if (tituloSubstituir.EhRenegociacao) tituloSubstituir = tituloSubstituir.TitulosOrigem.First(to => (to.DataVencimento ?? MinValue).Year == anuidade.Ano);

                tituloSubstituir.Substituir(usuarioID);
                if (!tituloSubstituir.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(tituloSubstituir.ObterMensagens());
                    return titulo;
                }

                anuidade.Cancelar(usuarioID);
                titulo.TitulosOrigem.Add(tituloSubstituir);

                var valor = anuidadeProfissional.CalcularValorAnuidade10PorCento(criterioCobranca, profissionalSistema, criterioCobranca.Valor ?? 0, anuidade.Ano, DataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
                var valorMulta = criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(valor);

                var guiaSemMulta = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto90PorCentoQuandoHouver(criterioCobranca, profissionalSistema, anuidade.Ano, valor, dataVencimento, ParcelaUnica, DataInicioOperacao, usuarioID, exercicioLimiteDescontoEmpresarioIndividual);
                if (!titulo.AdicionarGuia(guiaSemMulta)) return titulo;

                var acrescimoDecrescimoMulta = criterioCobranca.AcrescimosDecrescimos.Last(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa);
                var guiaComMulta = new Guia(usuarioID, valorMulta, anuidade.Ano, criterioCobranca, acrescimoDecrescimoMulta.NaturezaFinanceira, acrescimoDecrescimoMulta, dataVencimento, ParcelaUnica, EFormaPagamento.Boleto_Bancário);
                if (!titulo.AdicionarGuia(guiaComMulta)) return titulo;
            }

            return titulo;
        }
        private Titulo AdicionarAnuidadeCorrenteNaRenegociacao(Titulo titulo, ProfissionalSistema profissionalSistema, CriterioCobranca criterioAtual, int exercicioGerarAnuidade, AnuidadeProfissional anuidadeProfissional, int usuarioID, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            var valorAnuidade = anuidadeProfissional.CalculaValorAnuidadeIndividualComMulta(DataInicioOperacao, profissionalSistema, exercicioGerarAnuidade, criterioAtual, exercicioLimiteDescontoEmpresarioIndividual);
            var tituloOrigem = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioAtual.TipoCriterioCobrancaID, profissionalSistema.PessoaID, valorAnuidade, new DateTime(exercicioGerarAnuidade, (int)EMes.MARÇO, 1).LastDayOfMonth(), usuarioID)
            {
                SituacaoValorID = ESituacaoTitulo.SUBSTITUÍDO
            };

            titulo.TitulosOrigem.Add(tituloOrigem);
            return titulo;
        }
        private Guia GerarGuiaDoExercicio(CriterioCobranca criterioAtual, ProfissionalSistema profissionalSistema, int exercicio, AnuidadeProfissional anuidadeProfissional, DateTime dataVencimento, int usuarioID, int? exercicioLimiteDescontoEmpresarioIndividual)
        {
            //recalcular valor para guia unica do exercicio
            var valorAnuidade = anuidadeProfissional.CalculaValorAnuidadeIndividualSemMulta(DataInicioOperacao, profissionalSistema, exercicio, criterioAtual, exercicioLimiteDescontoEmpresarioIndividual);
            var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto90PorCentoQuandoHouver(criterioAtual, profissionalSistema, exercicio, valorAnuidade, dataVencimento, ParcelaUnica, DataInicioOperacao, usuarioID, exercicioLimiteDescontoEmpresarioIndividual);
            AtribuirDescontoEmJaneiroOuFevereiroNaGuia(profissionalSistema, exercicio, criterioAtual, guia, DataInicioOperacao, exercicioLimiteDescontoEmpresarioIndividual);
            return guia;
        }
    }
}