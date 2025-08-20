namespace Test.Logic.Builders.DividaAtiva.Executiva.Acompanhamento
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    public class ExecucaoFiscalAcompanhamentoTipoBuilder
    {
        private int execucaoFiscalAcompanhamentoTipoID;
        private ETipoMetadado tipoMetadadoValorID;
        private ETipoAcompanhamentoAcaoExecucaoFiscal tipoAcompanhamentoValorID;
        private bool ehObrigatorio;
        private bool entraNaGeracaoDaMemoriaCalculo;
        private ESituacaoExecucaoFiscalAcompanhamento situacaoValorID;

        internal static ExecucaoFiscalAcompanhamentoTipoBuilder CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
        {
            return new ExecucaoFiscalAcompanhamentoTipoBuilder();
        }

        internal ExecucaoFiscalAcompanhamentoTipoBuilder ComExecucaoFiscalAcompanhamentoTipoID(int execucaoFiscalAcompanhamentoTipoID)
        {
            this.execucaoFiscalAcompanhamentoTipoID = execucaoFiscalAcompanhamentoTipoID;
            return this;
        }

        internal ExecucaoFiscalAcompanhamentoTipoBuilder ComTipoMetadadoValorID(ETipoMetadado tipoMetadadoValorID)
        {
            this.tipoMetadadoValorID = tipoMetadadoValorID;
            return this;
        }

        internal ExecucaoFiscalAcompanhamentoTipoBuilder ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal tipoAcompanhamentoValorID)
        {
            this.tipoAcompanhamentoValorID = tipoAcompanhamentoValorID;
            return this;
        }

        internal ExecucaoFiscalAcompanhamentoTipoBuilder Obrigatorio()
        {
            ehObrigatorio = true;
            return this;
        }

        internal ExecucaoFiscalAcompanhamentoTipoBuilder EntraNaGeracaoDaMemoriaCalculo()
        {
            entraNaGeracaoDaMemoriaCalculo = true;
            return this;
        }

        internal ExecucaoFiscalAcompanhamentoTipoBuilder ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ExecucaoFiscalAcompanhamentoTipo Criar()
        {
            return new ExecucaoFiscalAcompanhamentoTipo
            {
                ExecucaoFiscalAcompanhamentoTipoID = execucaoFiscalAcompanhamentoTipoID,
                TipoMetadadoValorID = tipoMetadadoValorID,
                TipoAcompanhamentoValorID = tipoAcompanhamentoValorID,
                EhObrigatorio =  ehObrigatorio,
                SituacaoValorID = situacaoValorID,
                EntraNaGeracaoDaMemoriaCalculo = entraNaGeracaoDaMemoriaCalculo
            };
        }
    }
}
