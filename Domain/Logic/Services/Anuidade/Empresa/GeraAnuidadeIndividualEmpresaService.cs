namespace Domain.Logic.Services.Anuidade.Empresa
{
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class GeraAnuidadeEmpresaService
    {
        public Titulo GerarAnuidadeIndividual(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeIndividual(empresaSistema, exercicioGerarAnuidade, true, usuarioLogado);
        }

        public Titulo GerarAnuidadeIndividualAutomatica(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            return GerarAnuidadeIndividual(empresaSistema, exercicioGerarAnuidade, false, usuarioLogado);
        }

        /// <summary>
        /// Método utilizado somente para testes
        /// </summary>
        /// <param name="empresaSistema"></param>
        /// <param name="exercicioGerarAnuidade"></param>
        /// <param name="dataInicioOperacao"></param>
        /// <param name="usuarioLogado"></param>
        /// <returns></returns>
        public Titulo GerarAnuidadeIndividual(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, DateTime dataInicioOperacao, UsuarioLogado usuarioLogado)
        {
            DataInicioOperacao = dataInicioOperacao;
            return GerarAnuidadeIndividual(empresaSistema, exercicioGerarAnuidade, usuarioLogado);
        }

        private Titulo GerarAnuidadeIndividual(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, bool deveInserirAnuidade, UsuarioLogado usuarioLogado)
        {
            if (exercicioGerarAnuidade > DataInicioOperacao.Year) DataInicioOperacao = new DateTime(exercicioGerarAnuidade, (int)EMes.JANEIRO, 1);

            var titulo = new Titulo();
            var anuidadeEmpresa = new AnuidadeEmpresa();
            if (empresaSistema == null)
            {
                titulo.AdicionarQuebraDeRegra("Obrigatório informar a Empresa!");
                return titulo;
            }

            if (exercicioGerarAnuidade < Today.Year)
            {
                titulo.AdicionarQuebraDeRegra($"Não é permitido gerar anuidade menor que o exercício {Today.Year} !");
                return titulo;
            }

            ValidarEmpresa(empresaSistema, titulo);
            ValidaRestricao(empresaSistema, titulo);
            ValidarAnuidadeIndividual(empresaSistema, anuidadeEmpresa, titulo, exercicioGerarAnuidade);
            if (!titulo.EhValido) return titulo;

            empresaSistema.CancelarAnuidadeDoExercicioGeradaAtivaSemBoletoQuandoHouver(exercicioGerarAnuidade, usuarioLogado.UsuarioID);
            if (!empresaSistema.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
                return titulo;
            }

            var deveGerarRenegociacao = empresaSistema.PossuiAnuidadeExercicioAnteriorNaoPagaQueNaoEstaNaDivida(DataInicioOperacao.Year);

            if (deveGerarRenegociacao)
            {
                anuidadeEmpresa.VerificaSePodeGerarRenegociacao(empresaSistema, exercicioGerarAnuidade);
                if (!empresaSistema.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
                    return titulo;
                }

                var anuidadesParaRenegociar = empresaSistema.ObterAnuidadesASeremRenegociadas(exercicioGerarAnuidade).ToList();
                var exercicioAnterior = exercicioGerarAnuidade - 1;
                if (anuidadesParaRenegociar.All(a => a.Ano != exercicioAnterior))
                {
                    titulo.AdicionarQuebraDeRegra($"Não é permitido renegociar anuidades de {anuidadesParaRenegociar.Min(a => a.Ano)} com {exercicioGerarAnuidade}!");
                    return titulo;
                }
            }

            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ, exercicioGerarAnuidade);
            var criterioCobrancaRenegociacao = deveGerarRenegociacao ? criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Renegociação_Anuidade_PJ, exercicioGerarAnuidade) : null;
            var tipoCriterioCobrancaID = deveGerarRenegociacao ? (ETipoCriterioCobranca)criterioCobrancaRenegociacao.TipoCriterioCobrancaID : (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID;

            if (!criterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
                return titulo;
            }

            if (criterioCobrancaRenegociacao != null && !criterioCobrancaRenegociacao.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobrancaRenegociacao.ObterMensagens());
                return titulo;
            }

            var mesVencimento = new[] { EMes.JANEIRO, EMes.FEVEREIRO }.Contains((EMes)DataInicioOperacao.Month) ? (int)EMes.MARÇO : DataInicioOperacao.Month;
            var dataVencimento = new DateTime(DataInicioOperacao.Year, mesVencimento, 1).LastDayOfMonth();
            var valorAnuidade = anuidadeEmpresa.CalculaValorAnuidade(empresaSistema, criterioCobranca, DataInicioOperacao);

            if (deveGerarRenegociacao)
                valorAnuidade += anuidadeEmpresa.CalcularValorAnuidadeRenegociacao(empresaSistema, criterioCobrancaRenegociacao, DataInicioOperacao.Year);

            titulo = new Titulo(ETipoTitulo.À_Receber, tipoCriterioCobrancaID, empresaSistema.PessoaID, valorAnuidade, dataVencimento, usuarioLogado.UsuarioID)
            {
                Pessoa = empresaSistema
            };
            if (!titulo.EstadoValido()) return titulo;

            var dataVencimentoGuia = ObterDataVencimentoGuiaAnuidadeIndividual(criterioCobranca, DataInicioOperacao);
            if (deveGerarRenegociacao)
            {
                GerarGuiasRenegociacaoAnuidadeIndividual(titulo, empresaSistema, criterioCobrancaRenegociacao, dataVencimentoGuia, anuidadeEmpresa, usuarioLogado.UsuarioID);
                AdicionarTituloOrigemAnuidadeIndividual(exercicioGerarAnuidade, criterioCobranca, anuidadeEmpresa, empresaSistema, titulo, usuarioLogado.UsuarioID);
            }

            var guia = GerarGuiaAnuidadeIndividual(criterioCobranca, empresaSistema, dataVencimentoGuia, anuidadeEmpresa, exercicioGerarAnuidade, usuarioLogado.UsuarioID);
            if (!titulo.AdicionarGuia(guia)) return titulo;

            if (criterioCobranca.ExisteMultaNoPeriodo(DataInicioOperacao))
            {
                var guiaMulta = GerarGuiaMultaAnuidadeEmpresa(criterioCobranca, dataVencimentoGuia, guia.Valor, exercicioGerarAnuidade, usuarioLogado.UsuarioID);
                if (!titulo.AdicionarGuia(guiaMulta)) return titulo;
            }

            titulo.AnuidadesEmpresa = anuidadeEmpresaService.MontarAnuidades(titulo, ETipoAnuidade.Integral, usuarioLogado);

            if (!deveInserirAnuidade || !titulo.EhValido) return titulo;

            if (!repository.Inserir(titulo))
                titulo.AdicionarQuebraDeRegra("Não foi possível gerar a anuidade!");
            else
                titulo.AdicionarMensagemDeSucesso("Anuidade gerada com sucesso!");

            return titulo;
        }
        private void GerarGuiasRenegociacaoAnuidadeIndividual(Titulo titulo, EmpresaSistema empresaSistema, CriterioCobranca criterioCobrancaRenegociacao, DateTime dataVencimento, AnuidadeEmpresa anuidadeEmpresa, int usuarioID)
        {
            var anuidadesEmAtraso = empresaSistema.AnuidadesEmpresaValidasQueNaoEstaoNaDivida.Where(ap => ap.AnuidadeEmAbertoSemPagamento && ap.Ano < DataInicioOperacao.Year);
            foreach (var anuidade in anuidadesEmAtraso)
            {
                if (anuidade.Titulo != null)
                {
                    var tituloSubstituir = anuidade.Titulo;
                    if (tituloSubstituir.EhRenegociacao) tituloSubstituir = tituloSubstituir.TitulosOrigem.First(to => to.DataVencimento?.Year == anuidade.Ano);

                    tituloSubstituir.Substituir(usuarioID);
                    if (!tituloSubstituir.EhValido)
                    {
                        titulo.AdicionarQuebrasDeRegra(tituloSubstituir.ObterMensagens());
                        return;
                    }

                    anuidade.Cancelar(usuarioID);
                    titulo.TitulosOrigem.Add(tituloSubstituir);
                }

                var valorFaixa = criterioCobrancaRenegociacao.ObterValorPelaFaixa(empresaSistema.CapitalSocialAnuidade);
                var naturezaFinanceira = criterioCobrancaRenegociacao.ObterFaixaPeloIntervalo(empresaSistema.CapitalSocialAnuidade).NaturezaFinanceira;
                var valor = anuidadeEmpresa.CalcularDesconto50PorCento(empresaSistema, valorFaixa);
                var guiaAnterior = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50PorCentoQuandoHouver(criterioCobrancaRenegociacao, naturezaFinanceira, empresaSistema, anuidade.Ano, valor, dataVencimento, ParcelaUnica, usuarioID);
                if (!titulo.AdicionarGuia(guiaAnterior)) return;

                var guiaMulta = GerarGuiaMultaAnuidadeEmpresa(criterioCobrancaRenegociacao, dataVencimento, valor, anuidade.Ano, usuarioID);
                if (!titulo.AdicionarGuia(guiaMulta)) return;
            }
        }
        private void ValidarAnuidadeIndividual(EmpresaSistema empresaSistema, AnuidadeEmpresa anuidadeEmpresa, Titulo titulo, int exercicioGerarAnuidade)
        {
            anuidadeEmpresa.VerificaSePossuiAnuidadeDiferenteDeIntegralEEstaQuite(empresaSistema);
            
            //DOIS OU MAIS EXERCICIOS EM ABERTO PODE GERAR
            //anuidadeEmpresa.VerificaSePossuiTresOuMaisExerciciosEmAberto(empresaSistema);
            //anuidadeEmpresa.VerificaSePossuiDoisOuMaisExerciciosEmAbertoDiferenteDoExercicio(empresaSistema, exercicioGerarAnuidade);
            
            empresaSistema.VerificaSePossuiRenegociacaoEmAberto();
            if (!empresaSistema.EhValido) anuidadeEmpresa.AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());

            //anuidadeEmpresa.VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto(empresaSistema);
            anuidadeEmpresa.VerificaSePossuiParcelamentoIniciadoEComParcelasEmDia(empresaSistema);
            anuidadeEmpresa.VerificaSePossuiAnuidadeAnteriorAoExercicio(empresaSistema, exercicioGerarAnuidade);
            anuidadeEmpresa.VerificaSePossuiAnuidadeDoExercicioGeradaAtivaComBoleto(empresaSistema, exercicioGerarAnuidade);
            if (anuidadeEmpresa.EhValido) return;

            titulo.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
        }
        private DateTime ObterDataVencimentoGuiaAnuidadeIndividual(CriterioCobranca criterioAtual, DateTime dataInicioOperacao)
        {
            if (criterioAtual.ExisteDescontoNoPeriodo(dataInicioOperacao))
                return criterioAtual.ObterDataFimDoDesconto(dataInicioOperacao);

            if (!criterioAtual.ExisteMultaNoPeriodo(dataInicioOperacao))
                return criterioAtual.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa).DataInicio.AddDays(-1);

            return feriadoRepository.ObterDiaUtilMaisProximo(dataInicioOperacao.LastDayOfMonth());
        }
        private void AdicionarTituloOrigemAnuidadeIndividual(int exercicioGerarAnuidade, CriterioCobranca criterioAtual, AnuidadeEmpresa anuidadeEmpresa, EmpresaSistema empresaSistema, Titulo titulo, int usuarioID)
        {
            var valorAnuidadeAtual = anuidadeEmpresa.CalculaValorAnuidade(empresaSistema, criterioAtual, DataInicioOperacao);
            var tituloOrigem = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioAtual.TipoCriterioCobrancaID, empresaSistema.PessoaID, valorAnuidadeAtual, new DateTime(exercicioGerarAnuidade, (int)EMes.MARÇO, 1), usuarioID)
            {
                SituacaoValorID = ESituacaoTitulo.SUBSTITUÍDO
            };

            titulo.TitulosOrigem.Add(tituloOrigem);
        }
        private Guia GerarGuiaAnuidadeIndividual(CriterioCobranca criterioCobranca, EmpresaSistema empresaSistema, DateTime dataVencimento, AnuidadeEmpresa anuidadeEmpresa, int exercicio, int usuarioID)
        {
            var naturezaFinanceira = criterioCobranca.ObterFaixaPeloIntervalo(empresaSistema.CapitalSocialAnuidade).NaturezaFinanceira;

            var valorAnuidade = anuidadeEmpresa.CalculaValorAnuidadeSemMulta(empresaSistema, criterioCobranca);
            var guia = new Guia().GerarGuiaAtribuindoAcrescimoDecrescimoDeDesconto50PorCentoQuandoHouver(criterioCobranca, naturezaFinanceira, empresaSistema, exercicio, valorAnuidade, dataVencimento, ParcelaUnica, usuarioID);
            AtribuirDescontoEmJaneiroOuFevereiroNaGuia(criterioCobranca, guia, DataInicioOperacao);
            return guia;
        }
    }
}