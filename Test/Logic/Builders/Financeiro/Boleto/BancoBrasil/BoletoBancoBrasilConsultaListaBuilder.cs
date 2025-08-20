namespace Test.Logic.Builders.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.ConstantTypes.Financeiro.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System;
    using System.Collections.Generic;

    internal class BoletoBancoBrasilConsultaListaBuilder
    {
        private int _boletoBancoBrasilConsultaListaID;
        private string _indicadorSituacao;
        private int _agenciaBeneficiario;
        private int _contaBeneficiario;
        private int? _carteiraConvenio;
        private int? _variacaoCarteiraConvenio;
        private EModalidadeTituloBancoBrasil? _modalidadeCobranca;
        private int? _cnpjPagador;
        private int? _digitoCNPJPagador;
        private int? _cpfPagador;
        private int? _digitoCPFPagador;
        private string _dataInicioVencimento;
        private string _dataFimVencimento;
        private string _dataInicioRegistro;
        private string _dataFimRegistro;
        private string _dataInicioMovimento;
        private string _dataFimMovimento;
        private DateTime? _dataInicioVencimentoConvertida;
        private DateTime? _dataFimVencimentoConvertida;
        private DateTime? _dataInicioRegistroConvertida;
        private DateTime? _dataFimRegistroConvertida;
        private DateTime? _dataInicioMovimentoConvertida;
        private DateTime? _dataFimMovimentoConvertida;
        private EEstadoTituloCobrancaBancoBrasil? _codigoEstadoTituloCobranca;
        private string _boletoVencido;
        private int? _indice;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private readonly List<BoletoBancoBrasilLista> _boletos = new List<BoletoBancoBrasilLista>();

        internal static BoletoBancoBrasilConsultaListaBuilder CriarUmaNovaConsulta()
        {
            return new BoletoBancoBrasilConsultaListaBuilder();
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComBoletoBancoBrasilConsultaListaID(int boletoBancoBrasilConsultaListaID)
        {
            _boletoBancoBrasilConsultaListaID = boletoBancoBrasilConsultaListaID;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComIndicadorSituacao(string indicadorSituacao)
        {
            _indicadorSituacao = indicadorSituacao;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComAgenciaBeneficiario(int agenciaBeneficiario)
        {
            _agenciaBeneficiario = agenciaBeneficiario;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComContaBeneficiario(int contaBeneficiario)
        {
            _contaBeneficiario = contaBeneficiario;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComCarteiraConvenio(int carteiraConvenio)
        {
            _carteiraConvenio = carteiraConvenio;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComVariacaoCarteiraConvenio(int variacaoCarteiraConvenio)
        {
            _variacaoCarteiraConvenio = variacaoCarteiraConvenio;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComModalidadeCobranca(EModalidadeTituloBancoBrasil modalidadeCobranca)
        {
            _modalidadeCobranca = modalidadeCobranca;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComCnpjPagador(int cnpjPagador)
        {
            _cnpjPagador = cnpjPagador;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDigitoCNPJPagador(int digitoCNPJPagador)
        {
            _digitoCNPJPagador = digitoCNPJPagador;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComCpfPagador(int cpfPagador)
        {
            _cpfPagador = cpfPagador;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDigitoCPFPagador(int digitoCPFPagador)
        {
            _digitoCPFPagador = digitoCPFPagador;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataInicioVencimento(string dataInicioVencimento)
        {
            _dataInicioVencimento = dataInicioVencimento;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataFimVencimento(string dataFimVencimento)
        {
            _dataFimVencimento = dataFimVencimento;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataInicioRegistro(string dataInicioRegistro)
        {
            _dataInicioRegistro = dataInicioRegistro;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataFimRegistro(string dataFimRegistro)
        {
            _dataFimRegistro = dataFimRegistro;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataInicioMovimento(string dataInicioMovimento)
        {
            _dataInicioMovimento = dataInicioMovimento;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataFimMovimento(string dataFimMovimento)
        {
            _dataFimMovimento = dataFimMovimento;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataInicioVencimentoConvertida(DateTime dataInicioVencimentoConvertida)
        {
            _dataInicioVencimentoConvertida = dataInicioVencimentoConvertida;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataFimVencimentoConvertida(DateTime dataFimVencimentoConvertida)
        {
            _dataFimVencimentoConvertida = dataFimVencimentoConvertida;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataInicioRegistroConvertida(DateTime dataInicioRegistroConvertida)
        {
            _dataInicioRegistroConvertida = dataInicioRegistroConvertida;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataFimRegistroConvertida(DateTime dataFimRegistroConvertida)
        {
            _dataFimRegistroConvertida = dataFimRegistroConvertida;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataInicioMovimentoConvertida(DateTime dataInicioMovimentoConvertida)
        {
            _dataInicioMovimentoConvertida = dataInicioMovimentoConvertida;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataFimMovimentoConvertida(DateTime dataFimMovimentoConvertida)
        {
            _dataFimMovimentoConvertida = dataFimMovimentoConvertida;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComCodigoEstadoTituloCobranca(EEstadoTituloCobrancaBancoBrasil codigoEstadoTituloCobranca)
        {
            _codigoEstadoTituloCobranca = codigoEstadoTituloCobranca;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComBoletoVencido(string boletoVencido)
        {
            _boletoVencido = boletoVencido;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComIndice(int indice)
        {
            _indice = indice;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal BoletoBancoBrasilConsultaListaBuilder AdicionarBoleto(BoletoBancoBrasilLista boleto)
        {
            _boletos.Add(boleto);
            return this;
        }

        internal BoletoBancoBrasilConsultaLista Criar()
        {
            return new BoletoBancoBrasilConsultaLista
            {
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                Boletos = _boletos,
                AgenciaBeneficiario = _agenciaBeneficiario,
                BoletoBancoBrasilConsultaListaID = _boletoBancoBrasilConsultaListaID,
                BoletoVencido = _boletoVencido,
                CarteiraConvenio = _carteiraConvenio,
                CnpjPagador = _cnpjPagador,
                CodigoEstadoTituloCobranca = _codigoEstadoTituloCobranca,
                ContaBeneficiario = _contaBeneficiario,
                CpfPagador = _cpfPagador,
                DataFimMovimento = _dataFimMovimento,
                DataFimRegistro = _dataFimRegistro,
                DataFimVencimento = _dataFimVencimento,
                DataInicioMovimento = _dataInicioMovimento,
                DataInicioRegistro = _dataInicioRegistro,
                DataInicioVencimento = _dataInicioVencimento,
                DigitoCNPJPagador = _digitoCNPJPagador,
                DigitoCPFPagador = _digitoCPFPagador,
                IndicadorSituacao = _indicadorSituacao,
                Indice = _indice,
                ModalidadeCobranca = _modalidadeCobranca,
                VariacaoCarteiraConvenio = _variacaoCarteiraConvenio,
                DataFimMovimentoConvertida = _dataFimMovimentoConvertida,
                DataFimRegistroConvertida = _dataFimRegistroConvertida,
                DataFimVencimentoConvertida = _dataFimVencimentoConvertida,
                DataInicioMovimentoConvertida = _dataInicioMovimentoConvertida,
                DataInicioRegistroConvertida = _dataInicioRegistroConvertida,
                DataInicioVencimentoConvertida = _dataInicioVencimentoConvertida
            };
        }
    }
}