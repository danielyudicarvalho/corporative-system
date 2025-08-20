namespace Test.Logic.Builders.RecuperacaoCredito
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;

    public class RecuperacaoCreditoAnuidadeBuilder
    {
        private int _recuperacaoCreditoAnuidadeID;
        private int _recuperacaoCreditoID;
        private int? _anuidadeProfissionalID;
        private int? _anuidadeEmpresaID;
        private decimal? _valorDevido;
        private decimal? _valorMulta;
        private decimal? _valorPago;
        private decimal? _valorTotalDevido;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private ESituacaoRecuperacaoCreditoAnuidade _situacaoValorID;
        private RecuperacaoCredito _recuperacaoCredito;
        private AnuidadeProfissional _anuidadeProfissional;
        private AnuidadeEmpresa _anuidadeEmpresa;

        internal static RecuperacaoCreditoAnuidadeBuilder CriarUmaNovaRecuperacaoCreditoAnuidade()
        {
            return new RecuperacaoCreditoAnuidadeBuilder();
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComRecuperacaoCreditoAnuidadeID(int recuperacaoCreditoAnuidadeID)
        {
            _recuperacaoCreditoAnuidadeID = recuperacaoCreditoAnuidadeID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComRecuperacaoCreditoID(int recuperacaoCreditoID)
        {
            _recuperacaoCreditoID = recuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComRecuperacaoCredito(RecuperacaoCredito recuperacaoCredito)
        {
            _recuperacaoCredito = recuperacaoCredito;
            _recuperacaoCreditoID = recuperacaoCredito.RecuperacaoCreditoID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComAnuidadeProfissionalID(int anuidadeProfissionalID)
        {
            _anuidadeProfissionalID = anuidadeProfissionalID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComAnuidadeProfissional(AnuidadeProfissional anuidadeProfissional)
        {
            _anuidadeProfissional = anuidadeProfissional;
            _anuidadeProfissionalID = anuidadeProfissional.AnuidadeProfissionalID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComAnuidadeEmpresaID(int anuidadeEmpresaID)
        {
            _anuidadeEmpresaID = anuidadeEmpresaID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComAnuidadeEmpresa(AnuidadeEmpresa anuidadeEmpresa)
        {
            _anuidadeEmpresa = anuidadeEmpresa;
            _anuidadeEmpresaID = anuidadeEmpresa.AnuidadeEmpresaID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComValorDevido(decimal valorDevido)
        {
            _valorDevido = valorDevido;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComValorMulta(decimal valorMulta)
        {
            _valorMulta = valorMulta;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComValorTotalDevido(decimal valorTotalDevido)
        {
            _valorTotalDevido = valorTotalDevido;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComSituacao(ESituacaoRecuperacaoCreditoAnuidade situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal RecuperacaoCreditoAnuidadeBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal RecuperacaoCreditoAnuidade Criar()
        {
            return new RecuperacaoCreditoAnuidade
            {
                AnuidadeEmpresa = _anuidadeEmpresa,
                AnuidadeEmpresaID = _anuidadeEmpresaID,
                AnuidadeProfissional = _anuidadeProfissional,
                AnuidadeProfissionalID = _anuidadeProfissionalID,
                RecuperacaoCredito = _recuperacaoCredito,
                RecuperacaoCreditoAnuidadeID = _recuperacaoCreditoAnuidadeID,
                RecuperacaoCreditoID = _recuperacaoCreditoID,
                SituacaoValorID = _situacaoValorID,
                ValorDevido = _valorDevido,
                ValorMulta = _valorMulta,
                ValorPago = _valorPago,
                ValorTotalDevido = _valorTotalDevido,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro
            };
        }
    }
}