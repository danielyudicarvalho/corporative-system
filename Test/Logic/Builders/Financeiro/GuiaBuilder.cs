namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;

    internal class GuiaBuilder
    {
        private int _guiaID;
        private int _criterioCobrancaID;
        private int _tituloID;
        private decimal _valor;
        private decimal? _valorDesconto;
        private decimal? _valorMulta;
        private decimal? _valorJuros;
        private int _numeroParcela;
        private EFormaPagamento _formaPagamentoValorID;
        private DateTime _dataVencimento;
        private ESituacaoGuia _situacaoValorID;
        private DateTime _dataCadastro;
        private int _naturezaFinanceiraID;
        private int _creditoPlanoContasContabilID;
        private int _debitoPlanoContasContabilID;
        private int? _boletoID;
        private int? _boletoSubstitutoID;
        private int? _guiaSubstituidaID;
        private int? _acrescimoDecrescimoID;
        private int _exercicio;
        private Domain.Logic.Entities.Financeiro.Boleto.Boleto _boleto;
        private Titulo _titulo;
        private CriterioCobranca _criterioCobranca;
        private Guia _guiaSubstituida;
        private NaturezaFinanceira _naturezaFinanceira;
        private PlanoContasContabil _creditoPlanoContasContabil;
        private PlanoContasContabil _debitoPlanoContasContabil;
        private AcrescimoDecrescimo _acrescimoDecrescimo;
        private readonly List<TituloMovimento> _tituloMovimentos = new List<TituloMovimento>();

        internal static GuiaBuilder CriarUmaGuia()
        {
            return new GuiaBuilder();
        }

        internal GuiaBuilder ComCriterioCobranca(CriterioCobranca criterioCobranca)
        {
            _criterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            _criterioCobranca = criterioCobranca;
            return this;
        }

        internal GuiaBuilder ComCriterioCobrancaID(int criterioCobrancaID)
        {
            _criterioCobrancaID = criterioCobrancaID;
            return this;
        }

        internal GuiaBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal GuiaBuilder ComTitulo(Titulo titulo)
        {
            _titulo = titulo;
            _tituloID = titulo.TituloID;
            return this;
        }

        internal GuiaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal GuiaBuilder ComValorDeDesconto(decimal valorDesconto)
        {
            _valorDesconto = valorDesconto;
            return this;
        }

        internal GuiaBuilder ComValorDeMulta(decimal valorMulta)
        {
            _valorMulta = valorMulta;
            return this;
        }

        internal GuiaBuilder ComValorDeJuros(decimal valorJuros)
        {
            _valorJuros = valorJuros;
            return this;
        }

        internal GuiaBuilder ComNumeroDeParcela(int numeroParcela)
        {
            _numeroParcela = numeroParcela;
            return this;
        }

        internal GuiaBuilder ComFormaPagamento(EFormaPagamento formaPagamentoValorID)
        {
            _formaPagamentoValorID = formaPagamentoValorID;
            return this;
        }

        internal GuiaBuilder ComPagamento(decimal valorPago)
        {
            _tituloMovimentos.Add(new TituloMovimento { Valor = valorPago, SituacaoValorID = ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO, DataPagamento = DateTime.Today });
            return this;
        }

        internal GuiaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal GuiaBuilder ComSituacao(ESituacaoGuia situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal GuiaBuilder ComDataDeCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal GuiaBuilder ComNaturezaFinanceiraID(int naturezaFinanceiraID)
        {
            _naturezaFinanceiraID = naturezaFinanceiraID;
            return this;
        }

        internal GuiaBuilder ComNaturezaFinanceira(NaturezaFinanceira naturezaFinanceira)
        {
            _naturezaFinanceira = naturezaFinanceira;
            _naturezaFinanceiraID = naturezaFinanceira.NaturezaFinanceiraID;
            return this;
        }

        internal GuiaBuilder ComCreditoPlanoContasContabilID(int creditoPlanoContasContabilID)
        {
            _creditoPlanoContasContabilID = creditoPlanoContasContabilID;
            return this;
        }

        internal GuiaBuilder ComCreditoPlanoContasContabilID(PlanoContasContabil creditoPlanoContasContabil)
        {
            _creditoPlanoContasContabil = creditoPlanoContasContabil;
            _creditoPlanoContasContabilID = creditoPlanoContasContabil.PlanoContasContabilID;
            return this;
        }

        internal GuiaBuilder ComDebitoPlanoContasContabilID(int debitoPlanoContasContabilID)
        {
            _debitoPlanoContasContabilID = debitoPlanoContasContabilID;
            return this;
        }

        internal GuiaBuilder ComDebitoPlanoContasContabilID(PlanoContasContabil debitoPlanoContasContabil)
        {
            _debitoPlanoContasContabil = debitoPlanoContasContabil;
            _debitoPlanoContasContabilID = debitoPlanoContasContabil.PlanoContasContabilID;
            return this;
        }

        internal GuiaBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal GuiaBuilder ComBoletoSubstitutoID(int boletoSubstitutoID)
        {
            _boletoSubstitutoID = boletoSubstitutoID;
            return this;
        }

        internal GuiaBuilder ComBoleto(Domain.Logic.Entities.Financeiro.Boleto.Boleto boleto)
        {
            _boletoID = boleto.BoletoID;
            _boleto = boleto;
            return this;
        }

        internal GuiaBuilder ComGuiaID(int guiaID)
        {
            _guiaID = guiaID;
            return this;
        }

        internal GuiaBuilder AdicionarMovimento(TituloMovimento tituloMovimento)
        {
            _tituloMovimentos.Add(tituloMovimento);
            return this;
        }

        internal GuiaBuilder ComGuiaSubstituidaID(int guiaSubstituidaID)
        {
            _guiaSubstituidaID = guiaSubstituidaID;
            return this;
        }

        internal GuiaBuilder ComGuiaSubstituida(Guia guiaSubstituida)
        {
            _guiaSubstituida = guiaSubstituida;
            _guiaSubstituidaID = guiaSubstituida.GuiaID;
            return this;
        }

        internal GuiaBuilder ComExercicio(int exercicio)
        {
            _exercicio = exercicio;
            return this;
        }

        internal GuiaBuilder ComAcrescimoDecrescimo(AcrescimoDecrescimo acrescimoDecrescimo)
        {
            _acrescimoDecrescimo = acrescimoDecrescimo;
            _acrescimoDecrescimoID = acrescimoDecrescimo.AcrescimoDecrescimoID;
            return this;
        }

        internal Guia Criar()
        {
            var guia = new Guia
            {
                GuiaID = _guiaID,
                CriterioCobrancaID = _criterioCobrancaID,
                TituloID = _tituloID,
                Titulo = _titulo,
                Valor = _valor,
                ValorDesconto = _valorDesconto,
                ValorMulta = _valorMulta,
                ValorJuros = _valorJuros,
                NumeroParcela = _numeroParcela,
                FormaPagamentoValorID = _formaPagamentoValorID,
                DataVencimento = _dataVencimento,
                SituacaoValorID = _situacaoValorID,
                DataCadastro = _dataCadastro,
                NaturezaFinanceiraID = _naturezaFinanceiraID,
                NaturezaFinanceira = _naturezaFinanceira,
                CreditoPlanoContasContabilID = _creditoPlanoContasContabilID,
                CreditoPlanoContasContabil = _creditoPlanoContasContabil,
                DebitoPlanoContasContabilID = _debitoPlanoContasContabilID,
                DebitoPlanoContasContabil = _debitoPlanoContasContabil,
                BoletoID = _boletoID,
                Boleto = _boleto,
                BoletoSubstitutoID = _boletoSubstitutoID,
                Movimentos = _tituloMovimentos,
                CriterioCobranca = _criterioCobranca,
                GuiaSubstituida = _guiaSubstituida,
                GuiaSubstituidaID = _guiaSubstituidaID,
                Exercicio = _exercicio,
                AcrescimoDecrescimo = _acrescimoDecrescimo,
                AcrescimoDecrescimoID = _acrescimoDecrescimoID
            };

            return guia;
        }
    }
}