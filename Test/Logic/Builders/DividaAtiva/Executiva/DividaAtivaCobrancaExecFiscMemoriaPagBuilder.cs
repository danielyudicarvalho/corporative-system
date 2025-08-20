using Commons.Util;

namespace Test.Logic.Builders.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaCobrancaExecFiscMemoriaPagBuilder
    {
        private int dividaAtivaCobrancaExecFiscMemoriaPagID;
        private int dividaAtivaCobrancaExecucaoFiscalID;
        private int memoriaCalculoAcaoID;
        private int memoriaCalculoFinalID;
        private decimal valorAtualizadoSemDesconto;
        private decimal valorHonorarioSucumbencia;
        private int percentualHonorarioSucumbencia;
        private int? dividaAtivaTermoConfissaoID;
        private decimal? valorDesconto;
        private DateTime dataCadastro;
        private int usuarioCadastroID;
        private DividaAtivaCobrancaExecucaoFiscal execucaoFiscal;
        private DividaAtivaMemoriaCalculo memoriaCalculoAcao;
        private DividaAtivaMemoriaCalculo memoriaCalculoFinal;
        private DividaAtivaTermoConfissao termoConfissao;

        private readonly List<DividaAtivaCobrancaExecFiscMemoriaPagItem> itens = new List<DividaAtivaCobrancaExecFiscMemoriaPagItem>();

        internal static DividaAtivaCobrancaExecFiscMemoriaPagBuilder CriarUmaNovaDividaAtivaCobrancaExecFiscMemoriaPag()
        {
            return new DividaAtivaCobrancaExecFiscMemoriaPagBuilder();
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComDividaAtivaCobrancaExecFiscMemoriaPagID(int dividaAtivaCobrancaExecFiscMemoriaPagID)
        {
            this.dividaAtivaCobrancaExecFiscMemoriaPagID = dividaAtivaCobrancaExecFiscMemoriaPagID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            this.dividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComDividaAtivaCobrancaExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal)
        {
            this.execucaoFiscal = execucaoFiscal;
            dividaAtivaCobrancaExecucaoFiscalID = execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComMemoriaCalculoAcaoID(int memoriaCalculoAcaoID)
        {
            this.memoriaCalculoAcaoID = memoriaCalculoAcaoID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComMemoriaCalculoAcao(DividaAtivaMemoriaCalculo memoriaCalculoAcao)
        {
            this.memoriaCalculoAcao = memoriaCalculoAcao;
            memoriaCalculoAcaoID = memoriaCalculoAcao.DividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComMemoriaCalculoFinalID(int memoriaCalculoFinalID)
        {
            this.memoriaCalculoFinalID = memoriaCalculoFinalID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComMemoriaCalculoFinal(DividaAtivaMemoriaCalculo memoriaCalculoFinal)
        {
            this.memoriaCalculoFinal = memoriaCalculoFinal;
            memoriaCalculoFinalID = memoriaCalculoFinal.DividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComValorAtualizadoSemDesconto(decimal valorAtualizadoSemDesconto)
        {
            this.valorAtualizadoSemDesconto = valorAtualizadoSemDesconto;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComValorHonorarioSucumbencia(decimal valorHonorarioSucumbencia)
        {
            this.valorHonorarioSucumbencia = valorHonorarioSucumbencia;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComPercentualHonorarioSucumbencia(int percentualHonorarioSucumbencia)
        {
            this.percentualHonorarioSucumbencia = percentualHonorarioSucumbencia;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComValorDesconto(decimal valorDesconto)
        {
            this.valorDesconto = valorDesconto;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder AdicionarItem(DividaAtivaCobrancaExecFiscMemoriaPagItem item)
        {
            itens.Add(item);
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComTermoDeConfissao(DividaAtivaTermoConfissao termoConfissao)
        {
            this.termoConfissao = termoConfissao;
            dividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            return this;
        }

        internal DividaAtivaCobrancaExecFiscMemoriaPagBuilder ComDividaAtivaTermoConfissaoID(int dividaAtivaTermoConfissaoID)
        {

            this.dividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID;
            return this;
        }


        internal DividaAtivaCobrancaExecFiscMemoriaPag Criar()
        {
            return new DividaAtivaCobrancaExecFiscMemoriaPag
            {
                PercentualHonorarioSucumbencia = percentualHonorarioSucumbencia,
                DividaAtivaCobrancaExecFiscMemoriaPagID = dividaAtivaCobrancaExecFiscMemoriaPagID,
                DividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscalID,
                ExecucaoFiscal = execucaoFiscal,
                Itens = itens,
                MemoriaCalculoAcao = memoriaCalculoAcao,
                MemoriaCalculoAcaoID = memoriaCalculoAcaoID,
                MemoriaCalculoFinal = memoriaCalculoFinal,
                MemoriaCalculoFinalID = memoriaCalculoFinalID,
                ValorAtualizadoSemDesconto = valorAtualizadoSemDesconto,
                ValorDesconto = valorDesconto,
                ValorHonorarioSucumbencia = valorHonorarioSucumbencia,
                DividaAtivaTermoConfissaoID = dividaAtivaTermoConfissaoID,
                DataCadastro = dataCadastro,
                UsuarioCadastroID = usuarioCadastroID,
                TermoConfissao = termoConfissao
            };
        }
    }
}