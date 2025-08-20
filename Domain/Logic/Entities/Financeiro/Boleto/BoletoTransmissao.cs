using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;

namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using Poco;
    using Commons.Util;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    using static System.DateTime;
    public partial class Boleto
    {
        internal void AtribuirDataTransmissao(int usuarioID, EOperacao operacaoBoletoCaixa)
        {
            switch (operacaoBoletoCaixa)
            {
                case EOperacao.INCLUIR when !DataTransmissaoCaixa.HasValue:
                    DataTransmissaoCaixa = Now;
                    UsuarioTransmissaoCaixaID = usuarioID;
                    break;
                case EOperacao.ALTERAR when !DataAtualizacao.HasValue:
                    DataAlteracaoCaixa = Now;
                    UsuarioAlteracaoCaixaID = usuarioID;
                    break;
                case EOperacao.CANCELAR when !DataCancelamentoCaixa.HasValue:
                    DataCancelamentoCaixa = Now;
                    UsuarioCancelamentoCaixaID = usuarioID;
                    break;
            }

            DesbloquearTransmissao();
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void AdicionarLogTransmissao(BoletoRetornoCaixa boletoRetornoCaixa, int usuarioID)
        {
            AdicionarLogTransmissao(new BoletoLogTransmissao(boletoRetornoCaixa, usuarioID));
        }
        internal void AdicionarLogTransmissao(RetornoRegistroBoletoBB boletoBB, int usuarioID)
        {
            AdicionarLogTransmissao(new BoletoLogTransmissao(boletoBB, usuarioID));
        }
        internal void AdicionarLogTransmissao(RetornoBaixaBoletoBB boletoBB, int usuarioID)
        {
            AdicionarLogTransmissao(new BoletoLogTransmissao(boletoBB, usuarioID));
        }

        private void AdicionarLogTransmissao(BoletoLogTransmissao logTransmissao)
        {
            DesbloquearTransmissao();

            if (logTransmissao.EstadoValido())
                LogsTransmissao.Add(logTransmissao);
            else
                AdicionarQuebrasDeRegra(logTransmissao.ObterMensagens());
        }
        internal void BloquearParaTransmissao()
        {
            EmTransmissao = true;
            DataLimiteBloqueioTransmissao = Now.AddMinutes(15);
        }

        internal void DesbloquearTransmissao()
        {
            EmTransmissao = false;
            DataLimiteBloqueioTransmissao = null;
        }

        internal void VerificaSePodeSerTransmitidoParaInclusaoNaInstituicaoFinanceira(EBanco bancoID)
        {
            VerificaSeNaoEstaEmTransmissao();

            if (SituacaoValorID != ESituacaoBoleto.PENDENTE)
                AdicionarQuebraDeRegra("Boleto não pode ser transmitido, pois não está mais Pendente!");

            VerificaSePertenceAoBanco(bancoID);

            if (DataVencimento < Today)
                AdicionarQuebraDeRegra("Boleto não pode ser transmitido, pois está vencido!");

            if (DataTransmissaoCaixa.HasValue || RemessaID.HasValue)
                AdicionarQuebraDeRegra("Boleto já foi transmitido!");

            if (!PagadorPessoa.PossuiEnderecoCorrespondenciaAtivo())
                AdicionarQuebraDeRegra("Boleto não pode ser transmitido, pois o pagador não possui endereço de correspondência!");
            else
            {
                var enderecoCorrespondencia = PagadorPessoa.ObterEnderecoCorrespondencia();
                if (!enderecoCorrespondencia.EstadoValido())
                {
                    EhValido = false;
                    AdicionarMensagens(enderecoCorrespondencia.ObterMensagens());
                }
            }
        }

        internal void VerificaSePodeSerTransmitidoParaCancelamentoNaInstituicaoFinanceira(EBanco bancoID)
        {
            VerificaSeNaoEstaEmTransmissao();

            VerificaSeEstaComSituacao(new []{ESituacaoBoleto.CANCELADO,ESituacaoBoleto.SUBSTITUÍDO});

            VerificaSePertenceAoBanco(bancoID);

            if (DataVencimento < Today)
                AdicionarQuebraDeRegra("Boleto não pode ser transmitido, pois está vencido!");

            if (!DataTransmissaoCaixa.HasValue) 
                AdicionarQuebraDeRegra("Boleto não foi transmitido!");
        }

        private void VerificaSePertenceAoBanco(EBanco bancoID)
        {
            if (BeneficiarioContaBancaria.Banco.EBanco != bancoID)
                AdicionarQuebraDeRegra($"Boleto não pode ser transmitido, pois não pertence ao {bancoID.Descricao()}!");
        }

        private void VerificaSeNaoEstaEmTransmissao()
        {
            if (EmTransmissao)
                AdicionarQuebraDeRegra("Boleto não pode ser transmitido, pois já está em transmissão!");
        }
    }
}