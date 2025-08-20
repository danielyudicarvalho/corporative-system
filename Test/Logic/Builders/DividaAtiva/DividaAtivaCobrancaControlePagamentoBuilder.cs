namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using System;

    public class DividaAtivaCobrancaControlePagamentoBuilder
    {
        private int _dividaAtivaControlePagamentoCobrancaID;
        private int _dividaAtivaCobrancaID;
        private int? _dividaAtivaMemoriaCalculoID;
        private int? _dividaAtivaCobrancaExecFiscMemoriaPagID;
        private int _dividaAtivaCobrancaPagamentoID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private ESituacaoDividaAtivaCobrancaControlePagamento _situacaoValorID;
        private DividaAtivaCobranca _cobranca;
        private DividaAtivaMemoriaCalculo _memoriaCalculo;
        private DividaAtivaCobrancaExecFiscMemoriaPag _memoriaPagamentoExecucaoFiscal;
        private DividaAtivaCobrancaPagamento _pagamento;

        internal static DividaAtivaCobrancaControlePagamentoBuilder CriarUmaNovaDividaAtivaCobrancaControlePagamento()
        {
            return new DividaAtivaCobrancaControlePagamentoBuilder();
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComDividaAtivaCobrancaControlePagamentoID(int dividaAtivaControlePagamentoCobrancaID)
        {
            _dividaAtivaControlePagamentoCobrancaID = dividaAtivaControlePagamentoCobrancaID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComDividaAtivaCobrancaID(int dividaAtivaCobrancaID)
        {
            _dividaAtivaCobrancaID = dividaAtivaCobrancaID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComCobranca(DividaAtivaCobranca dividaAtivaCobranca)
        {
            _cobranca = dividaAtivaCobranca;
            _dividaAtivaCobrancaID = dividaAtivaCobranca.DividaAtivaCobrancaID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComDividaAtivaMemoriaCalculoID(int dividaAtivaMemoriaCalculoID)
        {
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComMemoriaCalculo(DividaAtivaMemoriaCalculo dividaAtivaMemoriaCalculo)
        {
            _memoriaCalculo = dividaAtivaMemoriaCalculo;
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculo.DividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComDividaAtivaCobrancaExecFiscMemoriaPagID(int dividaAtivaCobrancaExecFiscMemoriaPagID)
        {
            _dividaAtivaCobrancaExecFiscMemoriaPagID = dividaAtivaCobrancaExecFiscMemoriaPagID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComMemoriaPagamentoExecucaoFiscal(DividaAtivaCobrancaExecFiscMemoriaPag memoriaPagamentoExecucaoFiscal)
        {
            _memoriaPagamentoExecucaoFiscal = memoriaPagamentoExecucaoFiscal;
            _dividaAtivaCobrancaExecFiscMemoriaPagID = memoriaPagamentoExecucaoFiscal.DividaAtivaCobrancaExecFiscMemoriaPagID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComDividaAtivaCobrancaPagamentoID(int dividaAtivaCobrancaPagamentoID)
        {
            _dividaAtivaCobrancaPagamentoID = dividaAtivaCobrancaPagamentoID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComPagamento(DividaAtivaCobrancaPagamento dividaAtivaCobrancaPagamento)
        {
            _pagamento = dividaAtivaCobrancaPagamento;
            _dividaAtivaCobrancaPagamentoID = dividaAtivaCobrancaPagamento.DividaAtivaCobrancaPagamentoID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComUsuarioCadastro(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaCobrancaControlePagamento Criar()
        {
            return new DividaAtivaCobrancaControlePagamento
            {
                Cobranca = _cobranca,
                DividaAtivaCobrancaID = _dividaAtivaCobrancaID,
                DividaAtivaCobrancaPagamentoID = _dividaAtivaCobrancaPagamentoID,
                DividaAtivaCobrancaControlePagamentoID = _dividaAtivaControlePagamentoCobrancaID,
                DividaAtivaMemoriaCalculoID = _dividaAtivaMemoriaCalculoID,
                MemoriaCalculo = _memoriaCalculo,
                DividaAtivaCobrancaExecFiscMemoriaPagID = _dividaAtivaCobrancaExecFiscMemoriaPagID,
                MemoriaPagamentoExecucaoFiscal = _memoriaPagamentoExecucaoFiscal,
                Pagamento = _pagamento,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro
            };
        }
    }
}