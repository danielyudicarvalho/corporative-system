namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System;

    public class DividaAtivaParcelaRescindidaBuilder
    {
        private int _dividaAtivaParcelaRescindidaID;
        private int? _recuperacaoCreditoParcelaID;
        private int? _anuidadeProfissionalParcelaID;
        private int? _anuidadeEmpresaParcelaID;
        private decimal _valor;
        private int _numeroParcela;
        private DateTime _dataVencimento;
        private ESituacaoDividaAtivaParcelaRescindida _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private RecuperacaoCreditoParcela _recuperacaoCreditoParcela;
        private AnuidadeProfissionalParcela _anuidadeProfissionalParcela;
        private AnuidadeEmpresaParcela _anuidadeEmpresaParcela;

        public static DividaAtivaParcelaRescindidaBuilder CriarUmaNovaDividaAtivaTcRescindidoParcela()
        {
            return new DividaAtivaParcelaRescindidaBuilder();
        }

        public DividaAtivaParcelaRescindidaBuilder ComDividaAtivaParcelaRescindidaID(int dividaAtivaParcelaRescindidaID)
        {
            _dividaAtivaParcelaRescindidaID = dividaAtivaParcelaRescindidaID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComRecuperacaoCreditoParcelaID(int recuperacaoCreditoParcelaID)
        {
            _recuperacaoCreditoParcelaID = recuperacaoCreditoParcelaID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComRecuperacaoCreditoParcela(RecuperacaoCreditoParcela recuperacaoCreditoParcela)
        {
            _recuperacaoCreditoParcela = recuperacaoCreditoParcela;
            _recuperacaoCreditoParcelaID = recuperacaoCreditoParcela.RecuperacaoCreditoParcelaID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComAnuidadeProfissionalParcelaID(int anuidadeProfissionalParcelaID)
        {
            _anuidadeProfissionalParcelaID = anuidadeProfissionalParcelaID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComAnuidadeProfissionalParcela(AnuidadeProfissionalParcela anuidadeProfissionalParcela)
        {
            _anuidadeProfissionalParcela = anuidadeProfissionalParcela;
            _anuidadeProfissionalParcelaID = anuidadeProfissionalParcela.AnuidadeProfissionalParcelaID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComAnuidadeEmpresaParcelaID(int anuidadeEmpresaParcelaID)
        {
            _anuidadeEmpresaParcelaID = anuidadeEmpresaParcelaID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComAnuidadeEmpresaParcela(AnuidadeEmpresaParcela anuidadeEmpresaParcela)
        {
            _anuidadeEmpresaParcela = anuidadeEmpresaParcela;
            _anuidadeEmpresaParcelaID = anuidadeEmpresaParcela.AnuidadeEmpresaParcelaID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComNumeroParcela(int numeroParcela)
        {
            _numeroParcela = numeroParcela;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComSituacaoValorID(ESituacaoDividaAtivaParcelaRescindida situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public DividaAtivaParcelaRescindidaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        public DividaAtivaParcelaRescindida Criar()
        {
            return new DividaAtivaParcelaRescindida
            {
                RecuperacaoCreditoParcelaID = _recuperacaoCreditoParcelaID,
                RecuperacaoCreditoParcela = _recuperacaoCreditoParcela,
                DividaAtivaParcelaRescindidaID = _dividaAtivaParcelaRescindidaID,
                AnuidadeProfissionalParcelaID = _anuidadeProfissionalParcelaID,
                Valor = _valor,
                AnuidadeEmpresaParcelaID = _anuidadeEmpresaParcelaID,
                AnuidadeEmpresaParcela = _anuidadeEmpresaParcela,
                AnuidadeProfissionalParcela = _anuidadeProfissionalParcela,
                DataCadastro = _dataCadastro,
                DataVencimento = _dataVencimento,
                NumeroParcela = _numeroParcela,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}