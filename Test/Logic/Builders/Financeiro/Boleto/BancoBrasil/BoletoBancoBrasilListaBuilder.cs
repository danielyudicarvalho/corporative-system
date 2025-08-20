namespace Test.Logic.Builders.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.ConstantTypes.Financeiro.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System;

    internal class BoletoBancoBrasilListaBuilder
    {
        private int _boletoBancoBrasilListaID;
        private int _boletoBancoBrasilConsultaListaID;
        private string _numeroBoletoBB;
        private EEstadoTituloCobrancaBancoBrasil _codigoEstadoTituloCobranca;
        private string _estadoTituloCobranca;
        private string _dataRegistro;
        private string _dataVencimento;
        private string _dataMovimento;
        private string _dataCredito;
        private DateTime _dataRegistroConvertida;
        private DateTime _dataVencimentoConvertida;
        private DateTime? _dataMovimentoConvertida;
        private DateTime? _dataCreditoConvertida;
        private decimal _valorOriginal;
        private decimal _valorAtual;
        private decimal _valorPago;
        private int _contrato;
        private int _carteiraConvenio;
        private int _variacaoCarteiraConvenio;
        private bool _processado;
        private DateTime? _dataProcessamento;
        private int? _usuarioProcessamentoID;
        private bool _foiLiquidado;
        private string _mensagemLiquidacao;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private BoletoBancoBrasilConsultaLista _consulta;

        internal static BoletoBancoBrasilListaBuilder CriarUmNovoBoleto()
        {
            return new BoletoBancoBrasilListaBuilder();
        }

        internal BoletoBancoBrasilListaBuilder ComBoletoBancoBrasilListaID(int boletoBancoBrasilListaID)
        {
            _boletoBancoBrasilListaID = boletoBancoBrasilListaID;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComBoletoBancoBrasilConsultaListaID(int boletoBancoBrasilConsultaListaID)
        {
            _boletoBancoBrasilConsultaListaID = boletoBancoBrasilConsultaListaID;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComConsulta(BoletoBancoBrasilConsultaLista consulta)
        {
            _consulta = consulta;
            _boletoBancoBrasilConsultaListaID = consulta.BoletoBancoBrasilConsultaListaID;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComNumeroBoletoBB(string numeroBoletoBB)
        {
            _numeroBoletoBB = numeroBoletoBB;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComCodigoEstadoTituloCobranca(EEstadoTituloCobrancaBancoBrasil codigoEstadoTituloCobranca)
        {
            _codigoEstadoTituloCobranca = codigoEstadoTituloCobranca;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComEstadoTituloCobranca(string estadoTituloCobranca)
        {
            _estadoTituloCobranca = estadoTituloCobranca;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataRegistro(string dataRegistro)
        {
            _dataRegistro = dataRegistro;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataVencimento(string dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataMovimento(string dataMovimento)
        {
            _dataMovimento = dataMovimento;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataCredito(string dataCredito)
        {
            _dataCredito = dataCredito;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataRegistroConvertida(DateTime dataRegistroConvertida)
        {
            _dataRegistroConvertida = dataRegistroConvertida;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataVencimentoConvertida(DateTime dataVencimentoConvertida)
        {
            _dataVencimentoConvertida = dataVencimentoConvertida;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataMovimentoConvertida(DateTime dataMovimentoConvertida)
        {
            _dataMovimentoConvertida = dataMovimentoConvertida;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataCreditoConvertida(DateTime dataCreditoConvertida)
        {
            _dataCreditoConvertida = dataCreditoConvertida;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComValorOriginal(decimal valorOriginal)
        {
            _valorOriginal = valorOriginal;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComValorAtual(decimal valorAtual)
        {
            _valorAtual = valorAtual;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComContrato(int contrato)
        {
            _contrato = contrato;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComCarteiraConvenio(int carteiraConvenio)
        {
            _carteiraConvenio = carteiraConvenio;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComVariacaoCarteiraConvenio(int variacaoCarteiraConvenio)
        {
            _variacaoCarteiraConvenio = variacaoCarteiraConvenio;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder SendoProcessado()
        {
            _processado = true;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder DataProcessamento(DateTime dataProcessamento)
        {
            _dataProcessamento = dataProcessamento;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder UsuarioProcessamentoID(int usuarioProcessamentoID)
        {
            _usuarioProcessamentoID = usuarioProcessamentoID;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder SendoLiquidado()
        {
            _foiLiquidado = true;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder MensagemLiquidacao(string mensagemLiquidacao)
        {
            _mensagemLiquidacao = mensagemLiquidacao;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal BoletoBancoBrasilListaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal BoletoBancoBrasilLista Criar()
        {
            return new BoletoBancoBrasilLista
            {
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                Consulta = _consulta,
                NumeroBoletoBB = _numeroBoletoBB,
                BoletoBancoBrasilConsultaListaID = _boletoBancoBrasilConsultaListaID,
                BoletoBancoBrasilListaID = _boletoBancoBrasilListaID,
                CarteiraConvenio = _carteiraConvenio,
                CodigoEstadoTituloCobranca = _codigoEstadoTituloCobranca,
                Contrato = _contrato,
                DataMovimento = _dataMovimento,
                DataRegistro = _dataRegistro,
                DataVencimento = _dataVencimento,
                EstadoTituloCobranca = _estadoTituloCobranca,
                Processado = _processado,
                ValorAtual = _valorAtual,
                ValorOriginal = _valorOriginal,
                ValorPago = _valorPago,
                VariacaoCarteiraConvenio = _variacaoCarteiraConvenio,
                DataMovimentoConvertida = _dataMovimentoConvertida,
                DataRegistroConvertida = _dataRegistroConvertida,
                DataVencimentoConvertida = _dataVencimentoConvertida,
                DataCredito = _dataCredito,
                DataCreditoConvertida = _dataCreditoConvertida,
                MensagemLiquidacao = _mensagemLiquidacao,
                UsuarioProcessamentoID = _usuarioProcessamentoID,
                DataProcessamento = _dataProcessamento,
                FoiLiquidado = _foiLiquidado
            };
        }
    }
}