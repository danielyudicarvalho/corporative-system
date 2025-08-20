namespace Test.Logic.Builders.DividaAtiva.Executiva
{
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Entities.Processo;

    internal class DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder
    {
        private int _dividaAtivaCobrancaExecFiscMemoriaPagItemID;
        private int _dividaAtivaCobrancaExecFiscMemoriaPagID;
        private ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem _tipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID;
        private int? _dividaAtivaExecucaoFiscalAcompanhamentoItemID;
        private int? _memoriaCalculoAcompanhamentoID;
        private decimal? _valorDesconto;
        private string _justificativa;
        private int? _processoMotivoID;
        private DividaAtivaCobrancaExecFiscMemoriaPag _execucaoFiscalMemoriaPagamento;
        private DividaAtivaExecucaoFiscalAcompanhamentoItem _acompanhamento;
        private DividaAtivaMemoriaCalculo _memoriaCalculoAcompanhamento;
        private ProcessoMotivo _motivo;

        internal static DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPagItem()
        {
            return new DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder();
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComDividaAtivaCobrancaExecFiscMemoriaPagItemID(int dividaAtivaCobrancaExecFiscMemoriaPagItemID)
        {
            _dividaAtivaCobrancaExecFiscMemoriaPagItemID = dividaAtivaCobrancaExecFiscMemoriaPagItemID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComDividaAtivaCobrancaExecFiscMemoriaPagID(int dividaAtivaCobrancaExecFiscMemoriaPagID)
        {
            _dividaAtivaCobrancaExecFiscMemoriaPagID = dividaAtivaCobrancaExecFiscMemoriaPagID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComTipoDividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem tipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID)
        {
            _tipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID = tipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComDividaAtivaExecucaoFiscalAcompanhamentoItemID(int dividaAtivaExecucaoFiscalAcompanhamentoItemID)
        {
            _dividaAtivaExecucaoFiscalAcompanhamentoItemID = dividaAtivaExecucaoFiscalAcompanhamentoItemID;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComMemoriaCalculoAcompanhamentoID(int memoriaCalculoAcompanhamentoID)
        {
            _memoriaCalculoAcompanhamentoID = memoriaCalculoAcompanhamentoID;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComValorDesconto(decimal valorDesconto)
        {
            _valorDesconto = valorDesconto;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComExecucaoFiscalMemoriaPagamento(DividaAtivaCobrancaExecFiscMemoriaPag execucaoFiscalMemoriaPagamento)
        {
            _execucaoFiscalMemoriaPagamento = execucaoFiscalMemoriaPagamento;
            _dividaAtivaCobrancaExecFiscMemoriaPagID = execucaoFiscalMemoriaPagamento.DividaAtivaCobrancaExecFiscMemoriaPagID;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComAcompanhamento(DividaAtivaExecucaoFiscalAcompanhamentoItem acompanhamento)
        {
            _acompanhamento = acompanhamento;
            _dividaAtivaExecucaoFiscalAcompanhamentoItemID = acompanhamento.DividaAtivaExecucaoFiscalAcompanhamentoItemID;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComMemoriaCalculoAcompanhamento(DividaAtivaMemoriaCalculo memoriaCalculoAcompanhamento)
        {
            _memoriaCalculoAcompanhamento = memoriaCalculoAcompanhamento;
            _memoriaCalculoAcompanhamentoID = memoriaCalculoAcompanhamento.DividaAtivaMemoriaCalculoID;
            return this;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItemBuilder ComMotivo(ProcessoMotivo motivo)
        {
            _motivo = motivo;
            _processoMotivoID = motivo.ProcessoMotivoID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagItem Criar()
        {
            return new DividaAtivaCobrancaExecFiscMemoriaPagItem
            {
                Acompanhamento = _acompanhamento,
                DividaAtivaCobrancaExecFiscMemoriaPagID = _dividaAtivaCobrancaExecFiscMemoriaPagID,
                DividaAtivaCobrancaExecFiscMemoriaPagItemID = _dividaAtivaCobrancaExecFiscMemoriaPagItemID,
                DividaAtivaExecucaoFiscalAcompanhamentoItemID = _dividaAtivaExecucaoFiscalAcompanhamentoItemID,
                ExecucaoFiscalMemoriaPagamento = _execucaoFiscalMemoriaPagamento,
                Justificativa = _justificativa,
                MemoriaCalculoAcompanhamento = _memoriaCalculoAcompanhamento,
                MemoriaCalculoAcompanhamentoID = _memoriaCalculoAcompanhamentoID,
                Motivo = _motivo,
                ProcessoMotivoID = _processoMotivoID,
                TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID = _tipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID,
                ValorDesconto = _valorDesconto
            };
        }
    }
}