namespace Test.Logic.Builders.Financeiro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    internal class CaixaBuilder
    {
        private string _descricao { get; set; }
        private bool _geraBoleto { get; set; }
        private ESituacao _situacaoValorID { get; set; }
        private ContaBancaria _contaBancaria;
        internal static CaixaBuilder CriarUmNovoCaixa()
        {
            return new CaixaBuilder();
        }

        internal CaixaBuilder ComContaBancaria(ContaBancaria contaBancaria)
        {
            _contaBancaria = contaBancaria;
            return this;
        }

        internal CaixaBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal CaixaBuilder GerarBoleto(bool gerarBoleto)
        {
            _geraBoleto = gerarBoleto;
            return this;
        }

        internal CaixaBuilder ComSituacao(ESituacao situacao)
        {
            _situacaoValorID = situacao;
            return this;
        }

        internal Caixa Criar()
        {
            return new Caixa(_contaBancaria, _descricao, _geraBoleto, _situacaoValorID);
        }
    }
}