namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class CertidaoDividaAtivaBuilder
    {
        private int _certidaoDividaAtivaID;
        private int? _certidaoDividaAtivaAnteriorID;
        private int? _processoAdmDocumentoID;
        private string _numero;
        private DateTime _dataEmissao;
        private DateTime? _dataEnvioProtesto;
        private DateTime? _dataProtesto;
        private DateTime? _dataPagamentoCartorio;
        private int? _cartorioID;
        private int? _dividaAtivaCobrancaExecucaoFiscalID;
        private ESituacaoCertidaoDividaAtiva _situacaoValorID;
        private int usuarioCadastroID;
        private DividaAtivaCertidao _certidaoDividaAtivaAnterior;
        private DividaAtivaCobrancaExecucaoFiscal _dividaAtivaCobrancaExecucaoFiscal;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private readonly List<DividaAtivaCobranca> _cobrancas = new List<DividaAtivaCobranca>();

        internal static CertidaoDividaAtivaBuilder CriarUmaNovaCertidaoDividaAtiva()
        {
            return new CertidaoDividaAtivaBuilder();
        }

        internal CertidaoDividaAtivaBuilder ComCertidaoDividaAtivaID(int certidaoDividaAtivaID)
        {
            _certidaoDividaAtivaID = certidaoDividaAtivaID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComCertidaoDividaAtivaAnteriorID(int certidaoDividaAtivaAnteriorID)
        {
            _certidaoDividaAtivaAnteriorID = certidaoDividaAtivaAnteriorID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComCertidaoDividaAtivaAnterior(DividaAtivaCertidao certidaoDividaAtivaAnterior)
        {
            _certidaoDividaAtivaAnterior = certidaoDividaAtivaAnterior;
            _certidaoDividaAtivaAnteriorID = certidaoDividaAtivaAnterior.DividaAtivaCertidaoID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComDataEmissao(DateTime dataEmissao)
        {
            _dataEmissao = dataEmissao;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComDataEnvioProtesto(DateTime dataEnvioProtesto)
        {
            _dataEnvioProtesto = dataEnvioProtesto;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComDataProtesto(DateTime dataProtesto)
        {
            _dataProtesto = dataProtesto;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComCartorioID(int cartorioID)
        {
            _cartorioID = cartorioID;
            return this;
        }



        internal CertidaoDividaAtivaBuilder ComDataPagamentoCartorio(DateTime dataPagamentoCartorio)
        {
            _dataPagamentoCartorio = dataPagamentoCartorio;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            _dividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComDividaAtivaCobrancaExecucaoFiscal(DividaAtivaCobrancaExecucaoFiscal dividaAtivaCobrancaExecucaoFiscal)
        {
            _dividaAtivaCobrancaExecucaoFiscal = dividaAtivaCobrancaExecucaoFiscal;
            _dividaAtivaCobrancaExecucaoFiscalID = dividaAtivaCobrancaExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder ComSituacao(ESituacaoCertidaoDividaAtiva situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal CertidaoDividaAtivaBuilder AdicionarCobranca(DividaAtivaCobranca dividaAtivaCobranca)
        {
            _cobrancas.Add(dividaAtivaCobranca);
            return this;
        }

        internal DividaAtivaCertidao Criar()
        {
            return new DividaAtivaCertidao
            {
                DividaAtivaCobrancaExecucaoFiscal = _dividaAtivaCobrancaExecucaoFiscal,
                CertidaoDividaAtivaAnterior = _certidaoDividaAtivaAnterior,
                DividaAtivaCertidaoAnteriorID = _certidaoDividaAtivaAnteriorID,
                DividaAtivaCertidaoID = _certidaoDividaAtivaID,
                DataEmissao = _dataEmissao,
                DataEnvioProtesto = _dataEnvioProtesto,
                DataProtesto = _dataProtesto,
                DataPagamentoCartorio = _dataPagamentoCartorio,
                CartorioID = _cartorioID,
                UsuarioCadastroID = usuarioCadastroID,
                DividaAtivaCobrancaExecucaoFiscalID = _dividaAtivaCobrancaExecucaoFiscalID,
                Numero = _numero,
                SituacaoValorID = _situacaoValorID,
                Cobrancas = _cobrancas,
                DataCadastro = Now,
                ProcessoAdmDocumento = _processoAdmDocumento,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID
            };
        }
    }
}