namespace Test.Logic.Builders.DividaAtiva.Executiva.Acompanhamento
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    public class DividaAtivaExecucaoFiscalAcompanhamentoBuilder
    {
        private int dividaAtivaExecucaoFiscalAcompanhamentoID;
        private int dividaAtivaCobrancaExecucaoFiscalID;
        private ETipoAcompanhamentoAcaoExecucaoFiscal tipoAcompanhamentoValorID;
        private ESituacaoExecucaoFiscalAcompanhamento situacaoValorID;
        private string justificativa;
        private int usuarioCadastroID;
        private DateTime dataCadastro;

        private readonly List<DividaAtivaExecucaoFiscalAcompanhamentoItem> itens = new List<DividaAtivaExecucaoFiscalAcompanhamentoItem>();


        internal static DividaAtivaExecucaoFiscalAcompanhamentoBuilder CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
        {
            return new DividaAtivaExecucaoFiscalAcompanhamentoBuilder();
        }


        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder ComDividaAtivaExecucaoFiscalAcompanhamentoID(int dividaAtivaExecucaoFiscalAcompanhamentoID)
        {
            this.dividaAtivaExecucaoFiscalAcompanhamentoID = dividaAtivaExecucaoFiscalAcompanhamentoID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder ComDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            this.dividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder ComJustificativa(string justificativa)
        {
            this.justificativa = justificativa;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal tipoAcompanhamentoValorID)
        {
            this.tipoAcompanhamentoValorID = tipoAcompanhamentoValorID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoBuilder AdicionarItem(DividaAtivaExecucaoFiscalAcompanhamentoItem item)
        {
            itens.Add(item);
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamento Criar()
        {
            return new DividaAtivaExecucaoFiscalAcompanhamento
            {
                DividaAtivaExecucaoFiscalAcompanhamentoID = dividaAtivaExecucaoFiscalAcompanhamentoID,
                DividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscalID,
                TipoAcompanhamentoValorID = tipoAcompanhamentoValorID,
                SituacaoValorID = situacaoValorID,
                Justificativa = justificativa,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                Itens = itens
            };
        }
    }
}
