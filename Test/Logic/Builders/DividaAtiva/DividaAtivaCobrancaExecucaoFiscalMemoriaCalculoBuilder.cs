using Domain.Logic.Entities.DividaAtiva.Executiva;

namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using System;

    internal class DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder
    {
        private int _dividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID;
        private int _dividaAtivaCobrancaExecucaoFiscalID;
        private int _dividaAtivaCertidaoID;
        private int _dividaAtivaMemoriaCalculoID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DividaAtivaCobrancaExecucaoFiscal _execucaoFiscal;
        private DividaAtivaCertidao _certidao;
        private DividaAtivaMemoriaCalculo _memoriaCalculo;

        internal static DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder CriarUmaNovaDividaAtivaCobrancaExecucaoFiscalMemoriaCalculo()
        {
            return new DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder();
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComDividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID(int dividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID)
        {
            _dividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID = dividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            _dividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComDividaAtivaCertidaoID(int dividaAtivaCertidaoID)
        {
            _dividaAtivaCertidaoID = dividaAtivaCertidaoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComDividaAtivaMemoriaCalculoID(int dividaAtivaMemoriaCalculoID)
        {
            _dividaAtivaMemoriaCalculoID = dividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComDividaAtivaCobrancaExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal)
        {
            _execucaoFiscal = execucaoFiscal;
            _dividaAtivaCobrancaExecucaoFiscalID = execucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComCertidao(DividaAtivaCertidao certidao)
        {
            _certidao = certidao;
            _dividaAtivaCertidaoID = certidao.DividaAtivaCertidaoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder ComMemoriaCalculo(DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            _memoriaCalculo = memoriaCalculo;
            _dividaAtivaMemoriaCalculoID = memoriaCalculo.DividaAtivaMemoriaCalculoID;
            return this;
        }

        internal DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo Criar()
        {
            return new DividaAtivaCobrancaExecucaoFiscalMemoriaCalculo
            {
                MemoriaCalculo = _memoriaCalculo,
                Certidao = _certidao,
                DividaAtivaCertidaoID = _dividaAtivaCertidaoID,
                DividaAtivaCobrancaExecucaoFiscalID = _dividaAtivaCobrancaExecucaoFiscalID,
                DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID = _dividaAtivaCobrancaExecucaoFiscalMemoriaCalculoID,
                DividaAtivaMemoriaCalculoID = _dividaAtivaMemoriaCalculoID,
                ExecucaoFiscal = _execucaoFiscal,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}