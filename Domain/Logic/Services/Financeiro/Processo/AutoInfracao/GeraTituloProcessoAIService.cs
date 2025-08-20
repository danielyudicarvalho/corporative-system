namespace Domain.Logic.Services.Financeiro.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro.Processo.AutoInfracao;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class GeraTituloProcessoAIService : BaseService<Titulo>, IGeraTituloProcessoAIService
    {
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IINPCService _inpcService;
        private readonly IFeriadoRepository _feriadoRepository;
        private new readonly ITituloFinanceiroRepository _repository;

        protected struct ValorDoParcelamento
        {
            public CriterioCobranca CriterioCobranca { get; set; }
            public AcrescimoDecrescimo AcrescimoMonetario { get; set; }
            public AcrescimoDecrescimo AcrescimoMulta { get; set; }
            public AcrescimoDecrescimo AcrescimoJuros { get; set; }
            public decimal ValorAtualizacaoMonetaria { get; set; }
            public decimal ValorTotal { get; set; }
            public decimal ValorMulta { get; set; }
            public decimal ValorCriterioPorParcela { get; set; }
            public decimal ValorMultaPorParcela { get; set; }
            public decimal ValorAtualizacaoMonetariaPorParcela { get; set; }
            public DateTime DataVencimento { get; set; }
        }

        public GeraTituloProcessoAIService(ITituloFinanceiroRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IINPCService inpcService, IFeriadoRepository feriadoRepository) : base(repository)
        {
            _repository = repository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _inpcService = inpcService;
            _feriadoRepository = feriadoRepository;
        }

        public Titulo Gerar(ProcessoAutoInfracao processoAutoInfracao, UsuarioLogado usuarioLogado)
        {
            var criterioCobranca = ObterEValidarCriterioCobranca(processoAutoInfracao.ProcessoAIJulgamentoValido, processoAutoInfracao.ObterAutuado().TipoPessoa);

            var titulo = new Titulo();
            if (!criterioCobranca.EhValido)
            {
                titulo = new Titulo { EhValido = false };
                titulo.AdicionarMensagens(criterioCobranca.ObterMensagens());
                return titulo;
            }

            var valorAtualizacaoMonetaria = _inpcService.CalcularINPC(processoAutoInfracao.DataAutuacao, processoAutoInfracao.ProcessoAIJulgamentoValido.DataDecisaoInstancia.Value, criterioCobranca.Valor.Value);
            var valorTotal = valorAtualizacaoMonetaria > 0 ? criterioCobranca.Valor.Value + valorAtualizacaoMonetaria : criterioCobranca.Valor.Value;
            var dataVencimento = _feriadoRepository.ObterDiaUtilMaisProximo(Today.AddDays(criterioCobranca.QuantidadeDiasAVencer));
            var quantidadeDeParcelas = 1;

            titulo = MontarTitulo((ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, processoAutoInfracao.ObterAutuado().PessoaID ?? 0, valorTotal, dataVencimento, quantidadeDeParcelas, processoAutoInfracao.ProcessoAdministrativo.NumeroProtocolo, usuarioLogado.UsuarioID);
            titulo = ConfigurarGuiasCotaUnica(titulo, criterioCobranca, valorAtualizacaoMonetaria, usuarioLogado);
            return titulo;
        }

        public Titulo GerarParcelamento(ProcessoAutoInfracao processoAutoInfracao, int quantidadeDeParcelas, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();
            if (!ValidarQuantidadeDeParcelas(titulo, quantidadeDeParcelas)) return titulo;

            var criterioCobranca = ObterEValidarCriterioCobranca(processoAutoInfracao.ProcessoAIJulgamentoValido, processoAutoInfracao.ObterAutuado().TipoPessoa);
            if (!criterioCobranca.EhValido)
            {
                titulo.EhValido = false;
                titulo.AdicionarMensagens(criterioCobranca.ObterMensagens());
                return titulo;
            }

            var valor = ConfigurarValoresParaParcelamento(criterioCobranca, processoAutoInfracao, quantidadeDeParcelas);
            titulo = MontarTitulo((ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, processoAutoInfracao.ObterAutuado().PessoaID ?? 0, valor.ValorTotal, valor.DataVencimento, quantidadeDeParcelas, processoAutoInfracao.ProcessoAdministrativo.NumeroProtocolo, usuarioLogado.UsuarioID);
            ConfigurarGuiasParcelamento(quantidadeDeParcelas, usuarioLogado, valor, criterioCobranca, titulo);

            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(criterioCobranca.Valor.Value, criterioCobranca);
            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(valor.ValorAtualizacaoMonetaria, valor.AcrescimoMonetario.Criterio);
            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo(valor.ValorMulta, valor.AcrescimoMulta.Criterio);

            ConfigurarGuiasDeJurosParcelamento(processoAutoInfracao, quantidadeDeParcelas, usuarioLogado, valor, criterioCobranca, titulo);

            titulo.ConfigurarSaldoEValorDoTitulo();
            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
            titulo.EstadoValido();

            return titulo;
        }

        private void ConfigurarGuiasDeJurosParcelamento(ProcessoAutoInfracao processoAutoInfracao, int quantidadeDeParcelas, UsuarioLogado usuarioLogado, ValorDoParcelamento valor, CriterioCobranca criterioCobranca, Titulo titulo)
        {
            // Guia de juros a partir da 2ª parcela
            for (var i = 2; i <= quantidadeDeParcelas; i++)
            {
                var dataVecimentoAnterior = titulo.ObterGuiasAtivasPorParcela(i - 1).First().DataVencimento;
                var dataVencimentoGuia = _feriadoRepository.ObterDiaUtilMaisProximo(dataVecimentoAnterior.AddMonths(1));
                var valorJurosNaParcela = criterioCobranca.CalcularValorJuros(titulo.Guias.Where(x => x.NumeroParcela == i).Sum(g => g.Valor), processoAutoInfracao.DataAutuacao);
                var guiaJuros = new Guia(usuarioLogado.UsuarioID, valorJurosNaParcela, criterioCobranca.AnoReferencia, valor.AcrescimoJuros.Criterio, valor.AcrescimoJuros.NaturezaFinanceira, dataVencimentoGuia, i, EFormaPagamento.Boleto_Bancário);

                titulo.AdicionarGuia(guiaJuros);
                guiaJuros.Titulo = titulo;
            }
        }
        private void ConfigurarGuiasParcelamento(int quantidadeDeParcelas, UsuarioLogado usuarioLogado, ValorDoParcelamento valor, CriterioCobranca criterioCobranca, Titulo titulo)
        {
            for (var i = 1; i <= quantidadeDeParcelas; i++)
            {
                var dataVencimentoGuia = valor.DataVencimento;
                if (i != 1)
                {
                    var dataVecimentoAnterior = titulo.ObterGuiasAtivasPorParcela(i - 1).First().DataVencimento;
                    dataVencimentoGuia = _feriadoRepository.ObterDiaUtilMaisProximo(dataVecimentoAnterior.AddMonths(1));
                }

                // Guia do critério
                var guiaValorCriterio = new Guia(usuarioLogado.UsuarioID, valor.ValorCriterioPorParcela, criterioCobranca.AnoReferencia, criterioCobranca, criterioCobranca.NaturezaFinanceira, dataVencimentoGuia, i, EFormaPagamento.Boleto_Bancário);
                titulo.AdicionarGuia(guiaValorCriterio);
                guiaValorCriterio.Titulo = titulo;

                //Guia de atualização monetária
                if (valor.ValorAtualizacaoMonetariaPorParcela > 0)
                {
                    var guiaAtualizacaoMonetaria = new Guia(usuarioLogado.UsuarioID, valor.ValorAtualizacaoMonetariaPorParcela, criterioCobranca.AnoReferencia, valor.AcrescimoMonetario.Criterio, valor.AcrescimoMonetario.NaturezaFinanceira, dataVencimentoGuia, i, EFormaPagamento.Boleto_Bancário);
                    titulo.AdicionarGuia(guiaAtualizacaoMonetaria);
                    guiaAtualizacaoMonetaria.Titulo = titulo;
                }

                //Guia de multa
                var guiaMulta = new Guia(usuarioLogado.UsuarioID, valor.ValorMultaPorParcela, criterioCobranca.AnoReferencia, valor.AcrescimoMulta.Criterio, valor.AcrescimoMulta.NaturezaFinanceira, dataVencimentoGuia, i, EFormaPagamento.Boleto_Bancário);
                titulo.AdicionarGuia(guiaMulta);
                guiaMulta.Titulo = titulo;
            }
        }
        private ValorDoParcelamento ConfigurarValoresParaParcelamento(CriterioCobranca criterioCobranca, ProcessoAutoInfracao processoAutoInfracao, int quantidadeDeParcelas)
        {
            var calculo = new ValorDoParcelamento
            {
                AcrescimoMonetario = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária),
                AcrescimoMulta = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa),
                AcrescimoJuros = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros),
                ValorAtualizacaoMonetaria = _inpcService.CalcularINPC(processoAutoInfracao.DataAutuacao, processoAutoInfracao.ProcessoAIJulgamentoValido.DataDecisaoInstancia.Value, criterioCobranca.Valor.Value)
            };

            calculo.ValorTotal = calculo.ValorAtualizacaoMonetaria > 0 ? criterioCobranca.Valor.Value + calculo.ValorAtualizacaoMonetaria : criterioCobranca.Valor.Value;
            calculo.ValorMulta = criterioCobranca.CalcularValorMulta(calculo.ValorTotal, processoAutoInfracao.DataAutuacao);
            //Tarefa nº 50988 fixou parcelamento em 30 dias e a vista 60 //criterioCobranca.QuantidadeDiasAVencer
            calculo.DataVencimento = _feriadoRepository.ObterDiaUtilMaisProximo(Today.AddDays(30));
            calculo.ValorCriterioPorParcela = decimal.Round(criterioCobranca.Valor.Value / quantidadeDeParcelas, 2);
            calculo.ValorMultaPorParcela = decimal.Round(calculo.ValorMulta / quantidadeDeParcelas, 2);
            calculo.ValorAtualizacaoMonetariaPorParcela = decimal.Round(calculo.ValorAtualizacaoMonetaria / quantidadeDeParcelas, 2);

            return calculo;
        }
        private bool ValidarQuantidadeDeParcelas(Titulo titulo, int quantidadeDeParcelas)
        {
            if (quantidadeDeParcelas < (int)ELimiteParcelaConfissaoDivida.Mínimo)
                titulo.AdicionarQuebraDeRegra($"Não é permitido gerar parcelamento com nº de parcelas inferior a {(int)ELimiteParcelaConfissaoDivida.Mínimo}!");


            if (quantidadeDeParcelas > (int)ELimiteParcelaConfissaoDivida.Máximo)
                titulo.AdicionarQuebraDeRegra($"Não é permitido gerar parcelamento com nº de parcelas superior a {(int)ELimiteParcelaConfissaoDivida.Máximo}!");

            return titulo.EhValido;
        }
        private CriterioCobranca ObterEValidarCriterioCobranca(ProcessoAIJulgamento processoAIJulgamento, ETipoPessoa tipoPessoa)
        {
            var criterioCobranca = new CriterioCobranca();
            var tipoCriterioCobrancaAutoInfracao = processoAIJulgamento.ProcessoAutoInfracao.IrregularidadeFiscalizada.Penalidade.ObterTipoCriterioCobrancaProcessoAutoInfracao(processoAIJulgamento.SituacaoPenalidadeValorID ?? 0, tipoPessoa);
            if (!tipoCriterioCobrancaAutoInfracao.HasValue)
            {
                criterioCobranca.AdicionarQuebraDeRegra("Não foi possível obter o tipo de critério de cobrança!");
                return criterioCobranca;
            }

            criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)tipoCriterioCobrancaAutoInfracao, processoAIJulgamento.ProcessoAutoInfracao.DataAutuacao.Year);
            if (criterioCobranca == null)
            {
                criterioCobranca = new CriterioCobranca { EhValido = false };
                criterioCobranca.AdicionarQuebraDeRegra($"Não foi possível obter o critério de cobrança do tipo {tipoCriterioCobrancaAutoInfracao.Descricao()} para o exercício {processoAIJulgamento.ProcessoAutoInfracao.DataAutuacao.Year}!");
                return criterioCobranca;
            }

            criterioCobranca = EstadoValidoCriterio(criterioCobranca);
            return criterioCobranca;
        }
        private CriterioCobranca EstadoValidoCriterio(CriterioCobranca criterioCobranca)
        {
            criterioCobranca.VerificaSePossuiValor();
            if (!criterioCobranca.EhValido) return criterioCobranca;

            criterioCobranca.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);
            criterioCobranca.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            criterioCobranca.VerificaSePossuiEValidaAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros);

            return criterioCobranca;
        }
        private Titulo ConfigurarGuiasCotaUnica(Titulo titulo, CriterioCobranca criterioCobranca, decimal valorAtualizacaoMonetaria, UsuarioLogado usuarioLogado)
        {
            var guia = new Guia(usuarioLogado.UsuarioID, criterioCobranca.Valor.Value, criterioCobranca.AnoReferencia, criterioCobranca, criterioCobranca.NaturezaFinanceira, titulo.DataVencimento.Value, 1, EFormaPagamento.Boleto_Bancário);
            titulo.AdicionarGuia(guia);
            if (!titulo.EhValido) return titulo;

            if (valorAtualizacaoMonetaria <= 0) return titulo;

            var acrescimoDecrescimo = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária);
            var guiaAtualizacaoMonetaria = new Guia(usuarioLogado.UsuarioID, valorAtualizacaoMonetaria, criterioCobranca.AnoReferencia, acrescimoDecrescimo.Criterio, acrescimoDecrescimo.NaturezaFinanceira, titulo.DataVencimento.Value, 1, EFormaPagamento.Boleto_Bancário);
            titulo.AdicionarGuia(guiaAtualizacaoMonetaria);
            return titulo;
        }
        private Titulo MontarTitulo(ETipoCriterioCobranca tipoCriterioCobranca, int pessoaID, decimal valorTotal, DateTime dataVencimento, int numeroParcelas, string numeroProtocolo, int usuarioID)
        {
            return new Titulo(ETipoTitulo.À_Receber, tipoCriterioCobranca, pessoaID, valorTotal, dataVencimento, usuarioID, null, numeroParcelas)
            {
                MensagemBoleto = $"Protocolo {numeroProtocolo}"
            };
        }
    }
}