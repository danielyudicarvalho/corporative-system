namespace Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Financeiro.BancoBrasil;
    using Poco.Boleto.BB.Lista;
    using System;
    using static System.DateTime;

    public class BoletoBancoBrasilLista : BaseEntity
    {
        public BoletoBancoBrasilLista() { }

        public BoletoBancoBrasilLista(RetornoListaBoletoBB boleto, int usuarioID)
        {
            NumeroBoletoBB = boleto.numeroBoletoBB;
            CodigoEstadoTituloCobranca = boleto.codigoEstadoTituloCobranca;
            EstadoTituloCobranca = boleto.estadoTituloCobranca;
            DataRegistro = boleto.dataRegistro;
            DataVencimento = boleto.dataVencimento;
            DataMovimento = boleto.dataMovimento;
            DataCredito = boleto.dataCredito;
            DataRegistroConvertida = boleto.dataRegistro.ConverterDataFormatoDiaMesAnoSeparadoPorPonto() ?? MinValue;
            DataVencimentoConvertida = boleto.dataVencimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto() ?? MinValue;
            DataMovimentoConvertida = boleto.dataMovimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            DataCreditoConvertida = boleto.dataCredito.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            ValorOriginal = boleto.valorOriginal;
            ValorAtual = boleto.valorAtual;
            ValorPago = boleto.valorPago;
            Contrato = boleto.contrato;
            CarteiraConvenio = boleto.carteiraConvenio;
            VariacaoCarteiraConvenio = boleto.variacaoCarteiraConvenio;

            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int BoletoBancoBrasilListaID { get; set; }
        public int BoletoBancoBrasilConsultaListaID { get; set; }
        public string NumeroBoletoBB { get; set; }
        public EEstadoTituloCobrancaBancoBrasil CodigoEstadoTituloCobranca { get; set; }
        public string EstadoTituloCobranca { get; set; }
        public string DataRegistro { get; set; }
        public string DataVencimento { get; set; }
        public string DataMovimento { get; set; }
        public string DataCredito { get; set; }
        public DateTime DataRegistroConvertida { get; set; }
        public DateTime DataVencimentoConvertida { get; set; }
        public DateTime? DataMovimentoConvertida { get; set; }
        public DateTime? DataCreditoConvertida { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorAtual { get; set; }
        public decimal ValorPago { get; set; }
        public int Contrato { get; set; }
        public int CarteiraConvenio { get; set; }
        public int VariacaoCarteiraConvenio { get; set; }
        public bool Processado { get; set; }
        public DateTime? DataProcessamento { get; set; }
        public int? UsuarioProcessamentoID { get; set; }
        public bool FoiLiquidado { get; set; }
        public string MensagemLiquidacao { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual BoletoBancoBrasilConsultaLista Consulta { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioProcessamento { get; set; }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NumeroBoletoBB))
                AdicionarQuebraDeRegra("Obrigatório informar o nosso número do boleto!");

            if (CodigoEstadoTituloCobranca <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o código de estado do titulo de cobrança!");

            if (string.IsNullOrWhiteSpace(EstadoTituloCobranca))
                AdicionarQuebraDeRegra("Obrigatório informar o estado do titulo de cobrança!");

            if (string.IsNullOrWhiteSpace(DataRegistro))
                AdicionarQuebraDeRegra("Obrigatório informar a data de registro!");

            if (string.IsNullOrWhiteSpace(DataVencimento))
                AdicionarQuebraDeRegra("Obrigatório informar a data de vencimento!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        internal void MarcarComoProcessadoAposLiquidacao(int usuarioID)
        {
            FoiLiquidado = true;
            MarcarComoProcessado(usuarioID);
        }

        internal void MarcarComoProcessadoNaoLiquidado(string mensagem, int usuarioID)
        {
            FoiLiquidado = false;
            MensagemLiquidacao = mensagem;
            MarcarComoProcessado(usuarioID);
        }

        private void MarcarComoProcessado(int usuarioID)
        {
            Processado = true;
            DataProcessamento = Now;
            UsuarioProcessamentoID = usuarioID;
        }
    }
}