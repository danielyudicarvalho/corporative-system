namespace Application.ViewModel.Financeiro
{
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ArquivoRetornoCaixaViewModel
    {
        public string NomeArquivo { get; set; }
        public ETipoArquivoRetorno TipoValorID { get; set; }

        //SegmentoE
        public int? SegmentoEAgenciaMantenedoraConta { get; set; }
        public string SegmentoECategoriaLancamento { get; set; }
        public int? SegmentoECodigoBanco { get; set; }
        public string SegmentoECodigoConvenioBanco { get; set; }
        public string SegmentoECodigoHistorico { get; set; }
        public string SegmentoEComplementoLancamento { get; set; }
        public DateTime? SegmentoEDataContabil { get; set; }
        public DateTime? SegmentoEDataLancamento { get; set; }
        public string SegmentoEDigitoVerificadorAgencia { get; set; }
        public string SegmentoEDigitoVerificadorAgenciaConta { get; set; }
        public string SegmentoEDigitoVerificadorConta { get; set; }
        public string SegmentoEHistoricoLancamento { get; set; }
        public string SegmentoEIdentificacaoIsencaoCpmf { get; set; }
        public int? SegmentoELoteServico { get; set; }
        public string SegmentoENaturezaLancamento { get; set; }
        public string SegmentoENomeEmpresa { get; set; }
        public string SegmentoENumeroContaCorrente { get; set; }
        public string SegmentoENumeroDocumentoComplemento { get; set; }
        public string SegmentoENumeroInscricaoCliente { get; set; }
        public int? SegmentoENumeroRegistro { get; set; }
        public string SegmentoESegmento { get; set; }
        public string SegmentoETipoComplementoLancamento { get; set; }
        public string SegmentoETipoInscricaoCliente { get; set; }
        public string SegmentoETipoLancamento { get; set; }
        public string SegmentoETipoRegistro { get; set; }
        public string SegmentoEUsoExclusivoFebrabanCnab { get; set; }
        public string SegmentoEUsoExclusivoFebrabanCnab2 { get; set; }
        public decimal? SegmentoEValorLancamento { get; set; }

        //SegmentoT
        public int? SegmentoTAgencia { get; set; }
        public int? SegmentoTCodigoBanco { get; set; }
        public int? SegmentoTCodigoCarteira { get; set; }
        public string SegmentoTCodigoMovimento { get; set; }
        public string SegmentoTCodigoRejeicao { get; set; }
        public string SegmentoTConta { get; set; }
        public int? SegmentoTDACAgenciaConta { get; set; }
        public DateTime? SegmentoTDataVencimento { get; set; }
        public string SegmentoTDigitoAgencia { get; set; }
        public string SegmentoTDigitoConta { get; set; }
        public int? SegmentoTIdCodigoMovimento { get; set; }
        public string SegmentoTIdentificacaoTituloEmpresa { get; set; }
        public string SegmentoTNomeSacado { get; set; }
        public string SegmentoTNossoNumero { get; set; }
        public string SegmentoTNossoNumeroDigitoModulo11 { get; set; }
        public string SegmentoTNumeroDocumento { get; set; }
        public string SegmentoTNumeroInscricao { get; set; }
        public string SegmentoTRegistro { get; set; }
        public int? SegmentoTTipoInscricao { get; set; }
        public string SegmentoTUsoFebraban { get; set; }
        public decimal? SegmentoTValorTarifas { get; set; }
        public decimal? SegmentoTValorTitulo { get; set; }

        //SegmentoU
        public string SegmentoUCodigoOcorrencia { get; set; }
        public string SegmentoUCodigoOcorrenciaSacado { get; set; }
        public DateTime? SegmentoUDataCredito { get; set; }
        public DateTime? SegmentoUDataOcorrencia { get; set; }
        public DateTime? SegmentoUDataOcorrenciaSacado { get; set; }
        public decimal? SegmentoUJurosMultaEncargos { get; set; }
        public string SegmentoURegistro { get; set; }
        public decimal? SegmentoUServico_Codigo_Movimento_Retorno { get; set; }
        public decimal? SegmentoUValorAbatimentoConcedido { get; set; }
        public decimal? SegmentoUValorDescontoConcedido { get; set; }
        public decimal? SegmentoUValorIOFRecolhido { get; set; }
        public decimal? SegmentoUValorLiquidoASerCreditado { get; set; }
        public decimal? SegmentoUValorOcorrenciaSacado { get; set; }
        public decimal? SegmentoUValorOutrasDespesas { get; set; }
        public decimal? SegmentoUValorOutrosCreditos { get; set; }
        public decimal? SegmentoUValorPagoPeloSacado { get; set; }

        //SegmentoW
        public int? SegmentoWCodigoErro { get; set; }

        //SegmentoY
        public string SegmentoYAgenciaBeneficiario { get; set; }
        public string SegmentoYAgenciaMantenedora { get; set; }
        public string SegmentoYBairroSacador { get; set; }
        public string SegmentoYCEPSacador { get; set; }
        public string SegmentoYCidadeSacador { get; set; }
        public int? SegmentoYCodigoAgenciaBeneficiario { get; set; }
        public int? SegmentoYCodigoAgenciaMantenedora { get; set; }
        public int? SegmentoYCodigoBancoBeneficiario { get; set; }
        public int? SegmentoYCodigoBancoCompensacao { get; set; }
        public string SegmentoYCodigoMovimento { get; set; }
        public int? SegmentoYCodigoMovimentoID { get; set; }
        public string SegmentoYContaBeneficiario { get; set; }
        public string SegmentoYContaMantenedora { get; set; }
        public DateTime? SegmentoYDataCredito { get; set; }
        public string SegmentoYDigitoAgenciaContaBeneficiario { get; set; }
        public string SegmentoYDigitoContaBeneficiario { get; set; }
        public string SegmentoYDigitoVerificadorAgenciaBeneficiario { get; set; }
        public string SegmentoYDigitoVerificadorAgenciaContaMantenedora { get; set; }
        public string SegmentoYDigitoVerificadorAgenciaMantenedora { get; set; }
        public string SegmentoYDigitoVerificadorContaMantenedora { get; set; }
        public string SegmentoYEnderecoSacador { get; set; }
        public string SegmentoYIdentificacaoCheque1 { get; set; }
        public string SegmentoYIdentificacaoCheque2 { get; set; }
        public string SegmentoYIdentificacaoCheque3 { get; set; }
        public string SegmentoYIdentificacaoCheque4 { get; set; }
        public string SegmentoYIdentificacaoCheque5 { get; set; }
        public string SegmentoYIdentificacaoCheque6 { get; set; }
        public int? SegmentoYIdentificacaoRegistro { get; set; }
        public int? SegmentoYLoteServico { get; set; }
        public int? SegmentoYMotivoOcorrido { get; set; }
        public string SegmentoYNomeBeneficiario { get; set; }
        public string SegmentoYNomeSacador { get; set; }
        public string SegmentoYNossoNumero { get; set; }
        public string SegmentoYNumeroContaCorrenteBeneficiario { get; set; }
        public string SegmentoYNumeroContaCorrenteMantenedora { get; set; }
        public string SegmentoYNumeroInscricao { get; set; }
        public int? SegmentoYNumeroRegistro { get; set; }
        public string SegmentoYParcela { get; set; }
        public int? SegmentoYQuantidadeDiasCreditoBeneficiario { get; set; }
        public string SegmentoYRegistro { get; set; }
        public string SegmentoYSegmento { get; set; }
        public string SegmentoYTipoInscricao { get; set; }
        public int? SegmentoYTipoRegistro { get; set; }
        public string SegmentoYTipoValorInformado { get; set; }
        public string SegmentoYUFSacador { get; set; }
        public string SegmentoYUsoExclusivoFebrabanCnab { get; set; }
        public decimal? SegmentoYValorOuPercentual { get; set; }

        public void AtribuirNomeArquivoTipoArquivo(string nomeArquivo)
        {
            NomeArquivo = nomeArquivo;

            if (nomeArquivo.StartsWith("ANU"))
                TipoValorID = ETipoArquivoRetorno.Anuidade;
            else if (nomeArquivo.StartsWith("ART"))
                TipoValorID = ETipoArquivoRetorno.ART;
            if (nomeArquivo.StartsWith("PRO"))
                TipoValorID = ETipoArquivoRetorno.Processo;
            if (nomeArquivo.StartsWith("TAX"))
                TipoValorID = ETipoArquivoRetorno.Taxa;
        }

        public bool PodeSerBaixadao()
        {
            return !string.IsNullOrWhiteSpace(SegmentoTNossoNumeroDigitoModulo11)
                   && SegmentoUValorPagoPeloSacado.HasValue
                   && SegmentoUValorPagoPeloSacado.Value > 0
                   && SegmentoUDataCredito.HasValue
                   && SegmentoUDataCredito.Value != MinValue
                   && SegmentoUDataOcorrencia.HasValue
                   && SegmentoUDataOcorrencia.Value != MinValue
                   && TipoValorID != 0
                   && new[] { ECodigoOcorrenciaArquivoRetorno.Automático, ECodigoOcorrenciaArquivoRetorno.Online }.Contains(ObterCodigoOcorrenciaArquivoRetorno());
        }

        private ECodigoOcorrenciaArquivoRetorno ObterCodigoOcorrenciaArquivoRetorno()
        {
            int.TryParse(SegmentoUCodigoOcorrencia, out var codigoOcorrencia);
            return (ECodigoOcorrenciaArquivoRetorno)codigoOcorrencia;
        }
    }
}