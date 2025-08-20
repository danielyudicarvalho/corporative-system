namespace Test.Logic.Builders.Financeiro
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    internal class BancoBuilder
    {
        private int _bancoID;
        private string _codigo;
        private string _nome;
        private ESituacao _situacaoValorID;

        internal static BancoBuilder CriarUmNovoBanco()
        {
            return new BancoBuilder();
        }

        internal BancoBuilder ComBancoID(int bancoID)
        {
            _bancoID = bancoID;
            return this;
        }

        internal BancoBuilder ComCodigo(string codigo)
        {
            _codigo = codigo;
            return this;
        }

        internal BancoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal BancoBuilder ComEBanco(EBanco eBanco)
        {
            _nome = eBanco.Descricao();
            _bancoID = eBanco.ToInt32();
            return this;
        }

        internal BancoBuilder ComSituacao(ESituacao situacao)
        {
            _situacaoValorID = situacao;
            return this;
        }

        internal Banco Criar()
        {
            return new Banco
            {
                Nome = _nome,
                BancoID = _bancoID,
                Codigo = _codigo,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}