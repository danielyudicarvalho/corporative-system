using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;

namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Autenticacao;
    using Poco;
    using Poco.Boleto.BB.Registro;
    using System;
    using System.Linq;

    public class BoletoLogTransmissao : BaseEntity
    {
        public BoletoLogTransmissao() { }

        public BoletoLogTransmissao(BoletoRetornoCaixa boletoRetornoCaixa, int usuarioID)
        {
            Data = DateTime.Now;
            UsuarioID = usuarioID;
            CodigoErroTransmissaoBoletoCaixa = boletoRetornoCaixa.CodigoTransmissaoBoletoCaixa.ToInt32();
            MensagemRetorno = boletoRetornoCaixa.Mensagem;
            OperacaoBoletoCaixaValorID = boletoRetornoCaixa.OperacaoTransmissaoBoletoCaixa;
        }

        public BoletoLogTransmissao(RetornoRegistroBoletoBB registroBoletoBB, int usuarioID)
        {
            Data = DateTime.Now;
            UsuarioID = usuarioID;
            CodigoErroTransmissaoBoletoCaixa = (int)registroBoletoBB.statusCode;
            MensagemRetorno = string.Join(",", registroBoletoBB.ObterErrros().Select(x => $"{x.ObterCodigo()} - {x.ObterMensagem()}"));
            OperacaoBoletoCaixaValorID = EOperacao.INCLUIR;
        }

        public BoletoLogTransmissao(RetornoBaixaBoletoBB baixa, int usuarioID)
        {
            Data = DateTime.Now;
            UsuarioID = usuarioID;
            CodigoErroTransmissaoBoletoCaixa = (int)baixa.statusCode;
            MensagemRetorno = string.Join(",", baixa.ObterErrros().Select(x => $"{x.ObterCodigo()} - {x.ObterMensagem()}"));
            OperacaoBoletoCaixaValorID = EOperacao.CANCELAR;
        }

        public int BoletoLogTransmissaoID { get; set; }
        public int BoletoID { get; set; }
        public int CodigoErroTransmissaoBoletoCaixa { get; set; }
        public string MensagemRetorno { get; set; }
        public EOperacao OperacaoBoletoCaixaValorID { get; set; }
        public DateTime Data { get; set; }
        public int UsuarioID { get; set; }

        public virtual Boleto Boleto { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (Data == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data!");

            if (UsuarioID == 0)
                AdicionarQuebraDeRegra("Informe o Usuário!");

            if (CodigoErroTransmissaoBoletoCaixa < 0)
                AdicionarQuebraDeRegra("Informe o Código do Retorno!");

            if (string.IsNullOrWhiteSpace(MensagemRetorno))
                AdicionarQuebraDeRegra("Informe a Mensagem do Retorno!");

            if (OperacaoBoletoCaixaValorID == 0)
                AdicionarQuebraDeRegra("Informe a Operação!");

            return EhValido;
        }
    }
}