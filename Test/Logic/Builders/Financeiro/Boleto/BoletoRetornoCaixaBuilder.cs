namespace Test.Logic.Builders.Financeiro.Boleto
{
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Poco;

    internal class BoletoRetornoCaixaBuilder
    {
        private ECodigoTransmissaoBoletoCaixa _codigoTransmissaoBoletoCaixa;
        private EOperacao _operacaoTransmissaoBoletoCaixa;
        private string _mensagem;
        private int _boletoID;

        internal static BoletoRetornoCaixaBuilder CriarUmNovoBoletoRetornoCaixa()
        {
            return new BoletoRetornoCaixaBuilder();
        }

        internal BoletoRetornoCaixaBuilder ComCodigoTransmissaoBoletoCaixa(ECodigoTransmissaoBoletoCaixa codigoTransmissaoBoletoCaixa)
        {
            _codigoTransmissaoBoletoCaixa = codigoTransmissaoBoletoCaixa;
            return this;
        }

        internal BoletoRetornoCaixaBuilder ComOperacaoTransmissaoBoletoCaixa(EOperacao operacaoTransmissaoBoletoCaixa)
        {
            _operacaoTransmissaoBoletoCaixa = operacaoTransmissaoBoletoCaixa;
            return this;
        }

        internal BoletoRetornoCaixaBuilder ComMensagem(string mensagem)
        {
            _mensagem = mensagem;
            return this;
        }

        internal BoletoRetornoCaixaBuilder ComBoletoID(int boletoID)
        {
            _boletoID = boletoID;
            return this;
        }

        internal BoletoRetornoCaixa Criar()
        {
            return new BoletoRetornoCaixa
            {
                CodigoTransmissaoBoletoCaixa = _codigoTransmissaoBoletoCaixa,
                OperacaoTransmissaoBoletoCaixa = _operacaoTransmissaoBoletoCaixa,
                Mensagem = _mensagem,
                BoletoID = _boletoID
            };
        }
    }
}