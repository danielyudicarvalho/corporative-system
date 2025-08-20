namespace Test.Logic.Builders.RecuperacaoCredito
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;

    internal class RecuperacaoCreditoParcelaTermoBuilder
    {
        private int _recuperacaoCreditoParcelaTermoID;
        private int _recuperacaoCreditoID;
        private DateTime _dataVencimento;
        private int _numero;
        private decimal _valorAtualDevido;
        private decimal _valorJurosMora;
        private decimal _valorINPC;
        private ESituacaoRecuperacaoCreditoParcelaTermo _situacaoValorID;
        private RecuperacaoCredito _recuperacaoCredito;

        internal static RecuperacaoCreditoParcelaTermoBuilder CriarUmaNovaRecuperacaoCreditoParcelaTermo()
        {
            return new RecuperacaoCreditoParcelaTermoBuilder();
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComRecuperacaoCreditoParcelaTermoID(int recuperacaoCreditoParcelaTermoID)
        {
            _recuperacaoCreditoParcelaTermoID = recuperacaoCreditoParcelaTermoID;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComRecuperacaoCreditoID(int recuperacaoCreditoID)
        {
            _recuperacaoCreditoID = recuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComNumero(int numero)
        {
            _numero = numero;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComValorAtualDevido(decimal valorAtualDevido)
        {
            _valorAtualDevido = valorAtualDevido;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComValorJurosMora(decimal valorJurosMora)
        {
            _valorJurosMora = valorJurosMora;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComValorINPC(decimal valorINPC)
        {
            _valorINPC = valorINPC;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComSituacao(ESituacaoRecuperacaoCreditoParcelaTermo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermoBuilder ComRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito)
        {
            _recuperacaoCredito = recuperacaoCredito;
            _recuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoParcelaTermo Criar()
        {
            return new RecuperacaoCreditoParcelaTermo
            {
                Numero = _numero,
                RecuperacaoCredito = _recuperacaoCredito,
                DataVencimento = _dataVencimento,
                RecuperacaoCreditoID = _recuperacaoCreditoID,
                RecuperacaoCreditoParcelaTermoID = _recuperacaoCreditoParcelaTermoID,
                SituacaoValorID = _situacaoValorID,
                ValorAtualDevido = _valorAtualDevido,
                ValorINPC = _valorINPC,
                ValorJurosMora = _valorJurosMora
            };
        }
    }
}