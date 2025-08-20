namespace Test.Logic.Builders.DividaAtiva.Executiva.Acompanhamento
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    public class DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
    {
        private int dividaAtivaExecucaoFiscalAcompanhamentoItemID;
        private int dividaAtivaExecucaoFiscalAcompanhamentoID;
        private int execucaoFiscalAcompanhamentoTipoID;
        private string texto;
        private DateTime? data;
        private decimal? valor;
        private ESituacaoExecucaoFiscalAcompanhamento situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private ExecucaoFiscalAcompanhamentoTipo tipo;

        private readonly IList<DividaAtivaCobrancaExecFiscMemoriaPagItem> itensMemoriaPagamento  = new List<DividaAtivaCobrancaExecFiscMemoriaPagItem>();

        internal static DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
        {
            return new DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder();
        }
        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComDividaAtivaExecucaoFiscalAcompanhamentoItemID(int dividaAtivaExecucaoFiscalAcompanhamentoItemID)
        {
            this.dividaAtivaExecucaoFiscalAcompanhamentoItemID = dividaAtivaExecucaoFiscalAcompanhamentoItemID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComDividaAtivaExecucaoFiscalAcompanhamentoID(int dividaAtivaExecucaoFiscalAcompanhamentoID)
        {
            this.dividaAtivaExecucaoFiscalAcompanhamentoID = dividaAtivaExecucaoFiscalAcompanhamentoID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComExecucaoFiscalAcompanhamentoTipoID(int execucaoFiscalAcompanhamentoTipoID)
        {
            this.execucaoFiscalAcompanhamentoTipoID = execucaoFiscalAcompanhamentoTipoID;
            return this;
        }
        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComTexto(string texto)
        {
            this.texto = texto;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComData(DateTime data)
        {
            this.data = data;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComValor(decimal valor)
        {
            this.valor = valor;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder ComTipo(ExecucaoFiscalAcompanhamentoTipo tipo)
        {
            this.tipo = tipo;
            return this;
        }

        internal DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder AdicionarDividaAtivaCobrancaExecFiscMemoriaPagItem(DividaAtivaCobrancaExecFiscMemoriaPagItem item)
        {
            itensMemoriaPagamento.Add(item);
            return this;
        }

        

        internal DividaAtivaExecucaoFiscalAcompanhamentoItem Criar()
        {
            return new DividaAtivaExecucaoFiscalAcompanhamentoItem
            {
                DividaAtivaExecucaoFiscalAcompanhamentoItemID = dividaAtivaExecucaoFiscalAcompanhamentoItemID,
                DividaAtivaExecucaoFiscalAcompanhamentoID = dividaAtivaExecucaoFiscalAcompanhamentoID,
                ExecucaoFiscalAcompanhamentoTipoID = execucaoFiscalAcompanhamentoTipoID,
                Texto = texto,
                Data = data,
                Decimal = valor,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                Tipo = tipo,
                ItensMemoriaPagamento = itensMemoriaPagamento
            };
        }
    }
}
