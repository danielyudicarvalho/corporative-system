namespace Test.Logic.Builders.Fiscalizacao.Ficha
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Fiscalizacao;

    internal class PenalidadeBuilder
    {
        private int _penalidadeID;
        private string _nome;
        private ESituacao _situacaoValorID;
        private ETipoCriterioCobrancaAutoInfracaoPF? _tipoCriterioCobrancaMinimoPessoaFisicaID;
        private ETipoCriterioCobrancaAutoInfracaoPF? _tipoCriterioCobrancaMaximoPessoaFisicaID;
        private ETipoCriterioCobrancaAutoInfracaoPJ? _tipoCriterioCobrancaMinimoPessoaJuridicaID;
        private ETipoCriterioCobrancaAutoInfracaoPJ? _tipoCriterioCobrancaMaximoPessoaJuridicaID;
        private ETipoCriterioCobrancaProcessoAutoInfracaoPF? _tipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID;
        private ETipoCriterioCobrancaProcessoAutoInfracaoPF? _tipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID;
        private ETipoCriterioCobrancaProcessoAutoInfracaoPJ? _tipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID;
        private ETipoCriterioCobrancaProcessoAutoInfracaoPJ? _tipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID;

        internal static PenalidadeBuilder CriarUmaNovaPenalidade()
        {
            return new PenalidadeBuilder();
        }

        internal PenalidadeBuilder ComPenalidadeID(int penalidadeID)
        {
            _penalidadeID = penalidadeID;
            return this;
        }

        internal PenalidadeBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal PenalidadeBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF tipoCriterioCobrancaMinimoPessoaFisicaID)
        {
            _tipoCriterioCobrancaMinimoPessoaFisicaID = tipoCriterioCobrancaMinimoPessoaFisicaID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF tipoCriterioCobrancaMaximoPessoaFisicaID)
        {
            _tipoCriterioCobrancaMaximoPessoaFisicaID = tipoCriterioCobrancaMaximoPessoaFisicaID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ tipoCriterioCobrancaMinimoPessoaJuridicaID)
        {
            _tipoCriterioCobrancaMinimoPessoaJuridicaID = tipoCriterioCobrancaMinimoPessoaJuridicaID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ tipoCriterioCobrancaMaximoPessoaJuridicaID)
        {
            _tipoCriterioCobrancaMaximoPessoaJuridicaID = tipoCriterioCobrancaMaximoPessoaJuridicaID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaProcessoAIMinimoPessoaFisica(ETipoCriterioCobrancaProcessoAutoInfracaoPF tipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID)
        {
            _tipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID = tipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaProcessoAIMaximoPessoaFisica(ETipoCriterioCobrancaProcessoAutoInfracaoPF tipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID)
        {
            _tipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID = tipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaProcessoAIMinimoPessoaJuridica(ETipoCriterioCobrancaProcessoAutoInfracaoPJ tipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID)
        {
            _tipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID = tipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID;
            return this;
        }

        internal PenalidadeBuilder ComTipoCriterioCobrancaProcessoAIMaximoPessoaJuridica(ETipoCriterioCobrancaProcessoAutoInfracaoPJ tipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID)
        {
            _tipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID = tipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID;
            return this;
        }

        internal Penalidade Criar()
        {
            return new Penalidade
            {
                Nome = _nome,
                PenalidadeID = _penalidadeID,
                SituacaoValorID = _situacaoValorID,
                TipoCriterioCobrancaMaximoPessoaFisicaID = _tipoCriterioCobrancaMaximoPessoaFisicaID,
                TipoCriterioCobrancaMaximoPessoaJuridicaID = _tipoCriterioCobrancaMaximoPessoaJuridicaID,
                TipoCriterioCobrancaMinimoPessoaFisicaID = _tipoCriterioCobrancaMinimoPessoaFisicaID,
                TipoCriterioCobrancaMinimoPessoaJuridicaID = _tipoCriterioCobrancaMinimoPessoaJuridicaID,
                TipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID = _tipoCriterioCobrancaProcessoAIMaximoPessoaFisicaID,
                TipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID = _tipoCriterioCobrancaProcessoAIMaximoPessoaJuridicaID,
                TipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID = _tipoCriterioCobrancaProcessoAIMinimoPessoaFisicaID,
                TipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID = _tipoCriterioCobrancaProcessoAIMinimoPessoaJuridicaID
            };
        }
    }
}