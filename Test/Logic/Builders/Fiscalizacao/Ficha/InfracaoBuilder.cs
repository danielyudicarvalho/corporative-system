namespace Test.Logic.Builders.Fiscalizacao.Ficha
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao;

    internal class InfracaoBuilder
    {
        private int _infracaoID;
        private string _nome;
        private ESituacao _situacaoValorID;

        internal static InfracaoBuilder CriarUmaNovaInfracao()
        {
            return new InfracaoBuilder();
        }

        internal InfracaoBuilder ComInfracaoID(int infracaoID)
        {
            _infracaoID = infracaoID;
            return this;
        }

        internal InfracaoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal InfracaoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal Infracao Criar()
        {
            return new Infracao
            {
                Nome = _nome,
                SituacaoValorID = _situacaoValorID,
                InfracaoID = _infracaoID
            };
        }
    }
}