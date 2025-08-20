namespace Test.Logic.Builders.Cadastro.PessoaJuridica
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;

    internal class AtividadeEconomicaPessoaJuridicaBuilder
    {
        private int _atividadeEconomicaPessoaJuridicaID;
        private int _cnaeID;
        private int _pessoaJuridicaID;
        private bool _atividadePrimaria;
        private ESituacaoAtividadeEconomicaPessoaJuridica _situacaoValorID;
        private Cnae _cnae;
        private PessoaJuridica _pessoaJuridica;

        internal static AtividadeEconomicaPessoaJuridicaBuilder CriarUmaNovaAtividadeEconomicaPessoaJuridica()
        {
            return new AtividadeEconomicaPessoaJuridicaBuilder();
        }

        internal AtividadeEconomicaPessoaJuridicaBuilder ComAtividadeEconomicaPessoaJuridicaID(int atividadeEconomicaPessoaJuridicaID)
        {
            _atividadeEconomicaPessoaJuridicaID = atividadeEconomicaPessoaJuridicaID;
            return this;
        }

        internal AtividadeEconomicaPessoaJuridicaBuilder ComCnaeID(int cnaeID)
        {
            _cnaeID = cnaeID;
            return this;
        }

        internal AtividadeEconomicaPessoaJuridicaBuilder ComCnae(Cnae cnae)
        {
            _cnae = cnae;
            _cnaeID = cnae.CnaeID;
            return this;
        }

        internal AtividadeEconomicaPessoaJuridicaBuilder ComPessoaJuridicaID(int pessoaJuridicaID)
        {
            _pessoaJuridicaID = pessoaJuridicaID;
            return this;
        }

        internal AtividadeEconomicaPessoaJuridicaBuilder ComPessoaJuridica(PessoaJuridica pessoaJuridica)
        {
            _pessoaJuridica = pessoaJuridica;
            _pessoaJuridicaID = pessoaJuridica.PessoaID;
            return this;
        }

        internal AtividadeEconomicaPessoaJuridicaBuilder ComSituacao(ESituacaoAtividadeEconomicaPessoaJuridica situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AtividadeEconomicaPessoaJuridicaBuilder SendoAtividadePrimaria()
        {
            _atividadePrimaria = true;
            return this;
        }

        internal AtividadeEconomicaPessoaJuridica Criar()
        {
            return new AtividadeEconomicaPessoaJuridica
            {
                Cnae = _cnae,
                CnaeID = _cnaeID,
                AtividadeEconomicaPessoaJuridicaID = _atividadeEconomicaPessoaJuridicaID,
                Pessoa = _pessoaJuridica,
                PessoaJuridicaID = _pessoaJuridicaID,
                AtividadePrimaria = _atividadePrimaria,
                SituacaoValorID = _situacaoValorID,
            };
        }
    }
}