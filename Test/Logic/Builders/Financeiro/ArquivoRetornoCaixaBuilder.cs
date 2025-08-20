namespace Test.Logic.Builders.Financeiro
{
    using System;
    using Domain.Logic.Entities.Financeiro;
    public class ArquivoRetornoCaixaBuilder
    {
        private decimal? _segmentoUValorPagoPeloSacado { get; set; }
        private DateTime? _segmentoUDataCredito;
        private DateTime? _segmentoUDataOcorrencia;
        private decimal? _segmentoTValorTarifas;
        private string _segmentoTNumeroDocumento;
        private string _segmentoTNossoNumeroDigitoModulo11;
        private string _nomeArquivo;
        private string _segmentoUCodigoOcorrencia;

        internal static ArquivoRetornoCaixaBuilder CriarUmNovoArquivoRetornoCaixa()
        {
            return new ArquivoRetornoCaixaBuilder();
        }

        internal ArquivoRetornoCaixaBuilder ComSegmentoUValorPagoPeloSacado(decimal segmentoUValorPagoPeloSacado)
        {
            _segmentoUValorPagoPeloSacado = segmentoUValorPagoPeloSacado;
            return this;
        }

        internal ArquivoRetornoCaixaBuilder ComSegmentoUDataCredito(DateTime segmentoUDataCredito)
        {
            _segmentoUDataCredito = segmentoUDataCredito;
            return this;
        }

        internal ArquivoRetornoCaixaBuilder ComSegmentoUDataOcorrencia(DateTime segmentoUDataOcorrencia)
        {
            _segmentoUDataOcorrencia = segmentoUDataOcorrencia;
            return this;
        }

        internal ArquivoRetornoCaixaBuilder ComSegmentoTValorTarifas(decimal segmentoTValorTarifas)
        {
            _segmentoTValorTarifas = segmentoTValorTarifas;
            return this;
        }

        internal ArquivoRetornoCaixaBuilder ComSegmentoTNumeroDocumento(string segmentoTNumeroDocumento)
        {
            _segmentoTNumeroDocumento = segmentoTNumeroDocumento;
            return this;
        }

        internal ArquivoRetornoCaixaBuilder ComSegmentoTNossoNumeroDigitoModulo11(string segmentoTNossoNumeroDigitoModulo11)
        {
            _segmentoTNossoNumeroDigitoModulo11 = segmentoTNossoNumeroDigitoModulo11;
            return this;
        }

        internal ArquivoRetornoCaixaBuilder ComNomeArquivo(string nomeArquivo)
        {
            _nomeArquivo = nomeArquivo;
            return this;
        }

        internal ArquivoRetornoCaixaBuilder ComSegmentoUCodigoOcorrencia(string segmentoUCodigoOcorrencia)
        {
            _segmentoUCodigoOcorrencia = segmentoUCodigoOcorrencia;
            return this;
        }

        internal ArquivoRetornoCaixa Criar()
        {
            return new ArquivoRetornoCaixa
            {
                SegmentoUValorPagoPeloSacado = _segmentoUValorPagoPeloSacado,
                SegmentoUDataCredito = _segmentoUDataCredito,
                SegmentoUDataOcorrencia = _segmentoUDataOcorrencia,
                SegmentoTValorTarifas = _segmentoTValorTarifas,
                SegmentoTNumeroDocumento = _segmentoTNumeroDocumento,
                SegmentoTNossoNumeroDigitoModulo11 = _segmentoTNossoNumeroDigitoModulo11,
                NomeArquivo = _nomeArquivo,
                SegmentoUCodigoOcorrencia = _segmentoUCodigoOcorrencia
            };
        }
    }
}