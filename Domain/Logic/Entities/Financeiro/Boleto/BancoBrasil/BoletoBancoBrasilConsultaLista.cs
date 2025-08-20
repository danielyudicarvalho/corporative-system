namespace Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Financeiro.BancoBrasil;
    using Poco.Boleto.BB.Lista;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class BoletoBancoBrasilConsultaLista : BaseEntity
    {
        private readonly string[] _indicadoresSituacaoPermitidos = { "A", "B" };

        public BoletoBancoBrasilConsultaLista() { }

        public BoletoBancoBrasilConsultaLista(RetornoListaBoletosBB retorno, ConsultaListaBoletosBB consulta, int usuarioID)
        {
            IndicadorSituacao = consulta.indicadorSituacao;
            ContaCaucao = consulta.contaCaucao;
            AgenciaBeneficiario = consulta.agenciaBeneficiario;
            ContaBeneficiario = consulta.contaBeneficiario;
            CarteiraConvenio = consulta.carteiraConvenio;
            VariacaoCarteiraConvenio = consulta.variacaoCarteiraConvenio;
            ModalidadeCobranca = consulta.modalidadeCobranca;
            CnpjPagador = consulta.digitoCNPJPagador;
            DigitoCNPJPagador = consulta.digitoCNPJPagador;
            CpfPagador = consulta.cpfPagador;
            DigitoCPFPagador = consulta.digitoCPFPagador;
            DataInicioVencimento = consulta.dataInicioVencimento;
            DataFimVencimento = consulta.dataFimVencimento;
            DataInicioRegistro = consulta.dataInicioRegistro;
            DataFimRegistro = consulta.dataFimRegistro;
            DataInicioMovimento = consulta.dataInicioMovimento;
            DataFimMovimento = consulta.dataFimMovimento;
            DataInicioVencimentoConvertida = consulta.dataInicioVencimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            DataFimVencimentoConvertida = consulta.dataFimVencimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            DataInicioRegistroConvertida = consulta.dataInicioRegistro.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            DataFimRegistroConvertida = consulta.dataFimRegistro.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            DataInicioMovimentoConvertida = consulta.dataInicioMovimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            DataFimMovimentoConvertida = consulta.dataFimMovimento.ConverterDataFormatoDiaMesAnoSeparadoPorPonto();
            CodigoEstadoTituloCobranca = consulta.codigoEstadoTituloCobranca;
            BoletoVencido = consulta.boletoVencido;
            Indice = consulta.indice;
            Boletos.AddRange(retorno.boletos.Select(boleto => new BoletoBancoBrasilLista(boleto, usuarioID) { Consulta = this }));

            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int BoletoBancoBrasilConsultaListaID { get; set; }
        public string IndicadorSituacao { get; set; }
        public EContaCaucaoBancoBrasil? ContaCaucao { get; set; }
        public int AgenciaBeneficiario { get; set; }
        public int ContaBeneficiario { get; set; }
        public int? CarteiraConvenio { get; set; }
        public int? VariacaoCarteiraConvenio { get; set; }
        public EModalidadeTituloBancoBrasil? ModalidadeCobranca { get; set; }
        public int? CnpjPagador { get; set; }
        public int? DigitoCNPJPagador { get; set; }
        public int? CpfPagador { get; set; }
        public int? DigitoCPFPagador { get; set; }
        public string DataInicioVencimento { get; set; }
        public string DataFimVencimento { get; set; }
        public string DataInicioRegistro { get; set; }
        public string DataFimRegistro { get; set; }
        public string DataInicioMovimento { get; set; }
        public string DataFimMovimento { get; set; }
        public DateTime? DataInicioVencimentoConvertida { get; set; }
        public DateTime? DataFimVencimentoConvertida { get; set; }
        public DateTime? DataInicioRegistroConvertida { get; set; }
        public DateTime? DataFimRegistroConvertida { get; set; }
        public DateTime? DataInicioMovimentoConvertida { get; set; }
        public DateTime? DataFimMovimentoConvertida { get; set; }
        public EEstadoTituloCobrancaBancoBrasil? CodigoEstadoTituloCobranca { get; set; }
        public string BoletoVencido { get; set; }
        public int? Indice { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual List<BoletoBancoBrasilLista> Boletos { get; set; } = new List<BoletoBancoBrasilLista>();

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(IndicadorSituacao))
                AdicionarQuebraDeRegra("Obrigatório informar o indicador da situação!");
            else if (!_indicadoresSituacaoPermitidos.Contains(IndicadorSituacao))
                AdicionarQuebraDeRegra($"O indicador da situação deve ser {string.Join(" ou ", _indicadoresSituacaoPermitidos)}!");

            if (AgenciaBeneficiario <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a agência do beneficiário!");

            if (ContaBeneficiario <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a conta do beneficiário!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            foreach (var boleto in Boletos)
            {
                if (boleto.EstadoValido()) continue;

                AdicionarQuebrasDeRegra(boleto.ObterMensagens());
            }

            return EhValido;
        }
    }
}