namespace Test.Logic.Builders.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.ConstantTypes.Financeiro.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using System;

    internal class BoletoBancoBrasilDetalheBuilder
    {
        private int _boletoBancoBrasilDetalheID;
        private int? _boletoBancoBrasilListaID;
        private int _boletoID;
        private string _codigoLinhaDigitavel;
        private EEstadoTituloCobrancaBancoBrasil _codigoEstadoTituloCobranca;
        private decimal _valorOriginalTituloCobranca;
        private EOcorrenciaCartorioBancoBrasil _codigoOcorrenciaCartorio;
        private ETipoLiquidacaoBancoBrasil _codigoTipoLiquidacao;
        private string _dataCreditoLiquidacao;
        private string _dataRecebimentoTitulo;
        private DateTime? _dataCreditoLiquidacaoConvertida;
        private DateTime? _dataRecebimentoTituloConvertida;
        private decimal? _valorPagoSacado;
        private decimal? _valorCreditoCedente;
        private int _boletoBancoBrasilLogApiID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private BoletoBancoBrasilLista _boletoBB;
        private BoletoBancoBrasilLogApi _log;
        private Boleto _boleto;

        internal static BoletoBancoBrasilDetalheBuilder CriarUmNovoBoletoDetalhe()
        {
            return new BoletoBancoBrasilDetalheBuilder();
        }

        internal BoletoBancoBrasilDetalheBuilder ComBoletoBancoBrasilDetalheID(int boletoBancoBrasilDetalheID)
        {
            _boletoBancoBrasilDetalheID = boletoBancoBrasilDetalheID;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComBoletoBancoBrasilListaID(int boletoBancoBrasilListaID)
        {
            _boletoBancoBrasilListaID = boletoBancoBrasilListaID;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComBoletoBB(BoletoBancoBrasilLista boleto)
        {
            _boletoBB = boleto;
            _boletoBancoBrasilListaID = boleto.BoletoBancoBrasilListaID;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComBoleto(Boleto boleto)
        {
            _boleto = boleto;
            _boletoID = boleto.BoletoID;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComCodigoLinhaDigitavel(string codigoLinhaDigitavel)
        {
            _codigoLinhaDigitavel = codigoLinhaDigitavel;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComCodigoEstadoTituloCobranca(EEstadoTituloCobrancaBancoBrasil codigoEstadoTituloCobranca)
        {
            _codigoEstadoTituloCobranca = codigoEstadoTituloCobranca;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComValorOriginalTituloCobranca(decimal valorOriginalTituloCobranca)
        {
            _valorOriginalTituloCobranca = valorOriginalTituloCobranca;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComCodigoOcorrenciaCartorio(EOcorrenciaCartorioBancoBrasil codigoOcorrenciaCartorio)
        {
            _codigoOcorrenciaCartorio = codigoOcorrenciaCartorio;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComCodigoTipoLiquidacao(ETipoLiquidacaoBancoBrasil codigoTipoLiquidacao)
        {
            _codigoTipoLiquidacao = codigoTipoLiquidacao;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComDataCreditoLiquidacao(string dataCreditoLiquidacao)
        {
            _dataCreditoLiquidacao = dataCreditoLiquidacao;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComDataRecebimentoTitulo(string dataRecebimentoTitulo)
        {
            _dataRecebimentoTitulo = dataRecebimentoTitulo;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComDataCreditoLiquidacaoConvertida(DateTime dataCreditoLiquidacaoConvertida)
        {
            _dataCreditoLiquidacaoConvertida = dataCreditoLiquidacaoConvertida;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComDataRecebimentoTituloConvertida(DateTime dataRecebimentoTituloConvertida)
        {
            _dataRecebimentoTituloConvertida = dataRecebimentoTituloConvertida;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComValorPagoSacado(decimal valorPagoSacado)
        {
            _valorPagoSacado = valorPagoSacado;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComValorCreditoCedente(decimal valorCreditoCedente)
        {
            _valorCreditoCedente = valorCreditoCedente;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComBoletoBancoBrasilLogApiID(int boletoBancoBrasilLogApiID)
        {
            _boletoBancoBrasilLogApiID = boletoBancoBrasilLogApiID;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComBoletoBancoBrasilLogApi(BoletoBancoBrasilLogApi log)
        {
            _log = log;
            _boletoBancoBrasilLogApiID = log.BoletoBancoBrasilLogApiID;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal BoletoBancoBrasilDetalheBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal BoletoBancoBrasilDetalhe Criar()
        {
            return new BoletoBancoBrasilDetalhe
            {
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                BoletoBB = _boletoBB,
                CodigoEstadoTituloCobranca = _codigoEstadoTituloCobranca,
                BoletoBancoBrasilListaID = _boletoBancoBrasilListaID,
                BoletoBancoBrasilDetalheID = _boletoBancoBrasilDetalheID,
                CodigoOcorrenciaCartorio = _codigoOcorrenciaCartorio,
                CodigoTipoLiquidacao = _codigoTipoLiquidacao,
                DataCreditoLiquidacao = _dataCreditoLiquidacao,
                DataRecebimentoTitulo = _dataRecebimentoTitulo,
                ValorCreditoCedente = _valorCreditoCedente,
                ValorOriginalTituloCobranca = _valorOriginalTituloCobranca,
                ValorPagoSacado = _valorPagoSacado,
                DataCreditoLiquidacaoConvertida = _dataCreditoLiquidacaoConvertida,
                DataRecebimentoTituloConvertida = _dataRecebimentoTituloConvertida,
                BoletoBancoBrasilLogApiID = _boletoBancoBrasilLogApiID,
                Log = _log,
                CodigoLinhaDigitavel = _codigoLinhaDigitavel,
                BoletoID = _boletoID,
                Boleto = _boleto
            };
        }
    }
}