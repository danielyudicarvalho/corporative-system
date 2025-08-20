namespace Test.Logic.Builders.RecuperacaoCredito
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;

    internal class RecuperacaoCreditoDividaAtivaBuilder
    {
        private int _recuperacaoCreditoDividaAtivaID;
        private int _recuperacaoCreditoID;
        private int _ano;
        private ETipoProcessoDividaAtiva _tipoProcessoValorID;
        private EFaseDividaAtiva _faseValorID;
        private ETipoCobrancaDividaAtivaRecuperacaoCredito? _tipoCobrancaValorID;
        private string _numeroCDA;
        private DateTime? _dataEmissaoCDA;
        private string _numeroProcesso;
        private decimal _valorInicialDevido;
        private decimal _valorAtualizado;
        private decimal _valorJurosMora;
        private decimal _valorTotalDevido;
        private string _observacao;
        private string _numeroAcaoExecucaoFiscal;
        private int? _primeiraAnuidade;
        private int? _segundaAnuidade;
        private ESituacaoRecuperacaoCreditoDividaAtiva _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private RecuperacaoCredito _recuperacaoCredito;

        internal static RecuperacaoCreditoDividaAtivaBuilder CriarUmaNovaRecuperacaoCreditoDividaAtiva()
        {
            return new RecuperacaoCreditoDividaAtivaBuilder();
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComRecuperacaoCreditoDividaAtivaID(int recuperacaoCreditoDividaAtivaID)
        {
            _recuperacaoCreditoDividaAtivaID = recuperacaoCreditoDividaAtivaID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComAno(int ano)
        {
            _ano = ano;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComRecuperacaoCreditoID(int recuperacaoCreditoID)
        {
            _recuperacaoCreditoID = recuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito)
        {
            _recuperacaoCredito = recuperacaoCredito;
            _recuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva tipoProcessoValorID)
        {
            _tipoProcessoValorID = tipoProcessoValorID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComFaseDividaAtiva(EFaseDividaAtiva faseValorID)
        {
            _faseValorID = faseValorID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito tipoCobrancaValorID)
        {
            _tipoCobrancaValorID = tipoCobrancaValorID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComNumeroCDA(string numeroCDA)
        {
            _numeroCDA = numeroCDA;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComDataEmissaoCDA(DateTime dataEmissaoCDA)
        {
            _dataEmissaoCDA = dataEmissaoCDA;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComNumeroProcesso(string numeroProcesso)
        {
            _numeroProcesso = numeroProcesso;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComValorInicialDevido(decimal valorInicialDevido)
        {
            _valorInicialDevido = valorInicialDevido;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComValorAtualizado(decimal valorAtualizado)
        {
            _valorAtualizado = valorAtualizado;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComValorJurosMora(decimal valorJurosMora)
        {
            _valorJurosMora = valorJurosMora;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComValorTotalDevido(decimal valorTotalDevido)
        {
            _valorTotalDevido = valorTotalDevido;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComNumeroAcaoExecucaoFiscal(string numeroAcaoExecucaoFiscal)
        {
            _numeroAcaoExecucaoFiscal = numeroAcaoExecucaoFiscal;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComPrimeiraAnuidade(int primeiraAnuidade)
        {
            _primeiraAnuidade = primeiraAnuidade;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComSegundaAnuidade(int segundaAnuidade)
        {
            _segundaAnuidade = segundaAnuidade;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal RecuperacaoCreditoDividaAtivaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal RecuperacaoCreditoDividaAtiva Criar()
        {
            return new RecuperacaoCreditoDividaAtiva
            {
                Ano = _ano,
                DataEmissaoCDA = _dataEmissaoCDA,
                FaseValorID = _faseValorID,
                NumeroCDA = _numeroCDA,
                NumeroProcesso = _numeroProcesso,
                Observacao = _observacao,
                RecuperacaoCredito = _recuperacaoCredito,
                RecuperacaoCreditoDividaAtivaID = _recuperacaoCreditoDividaAtivaID,
                RecuperacaoCreditoID = _recuperacaoCreditoID,
                SituacaoValorID = _situacaoValorID,
                TipoCobrancaValorID = _tipoCobrancaValorID,
                TipoProcessoValorID = _tipoProcessoValorID,
                ValorInicialDevido = _valorInicialDevido,
                ValorAtualizado = _valorAtualizado,
                ValorJurosMora = _valorJurosMora,
                ValorTotalDevido = _valorTotalDevido,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                NumeroAcaoExecucaoFiscal = _numeroAcaoExecucaoFiscal,
                SegundaAnuidade = _segundaAnuidade,
                PrimeiraAnuidade = _primeiraAnuidade
            };
        }
    }
}