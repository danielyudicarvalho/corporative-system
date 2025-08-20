namespace Test.Logic.Builders.Atendimento.Certidao.PJ
{
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Cadastro;

    internal class CertidaoPessoaJuridicaAtividadeEconomicaBuilder
    {
        private int _atividadeEconomicaID;
        private int _certidaoPessoaJuridicaID;
        private int _cnaeID;
        private bool _atividadePrimaria;
        private Cnae _cnae;
        private CertidaoPessoaJuridica _certidaoPessoaJuridica;

        internal static CertidaoPessoaJuridicaAtividadeEconomicaBuilder CriarUmaNovaCertidaoPessoaJuridicaAtividadeEconomica()
        {
            return new CertidaoPessoaJuridicaAtividadeEconomicaBuilder();
        }

        internal CertidaoPessoaJuridicaAtividadeEconomicaBuilder ComAtividadeEconomicaID(int atividadeEconomicaID)
        {
            _atividadeEconomicaID = atividadeEconomicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaAtividadeEconomicaBuilder ComCertidaoPessoaJuridicaID(int certidaoPessoaJuridicaID)
        {
            _certidaoPessoaJuridicaID = certidaoPessoaJuridicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaAtividadeEconomicaBuilder ComCertidaoPessoaJuridica(CertidaoPessoaJuridica certidaoPessoaJuridica)
        {
            _certidaoPessoaJuridica = certidaoPessoaJuridica;
            _certidaoPessoaJuridicaID = certidaoPessoaJuridica.CertidaoPessoaJuridicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaAtividadeEconomicaBuilder ComCnaeID(int cnaeID)
        {
            _cnaeID = cnaeID;
            return this;
        }

        internal CertidaoPessoaJuridicaAtividadeEconomicaBuilder ComCnae(Cnae cnae)
        {
            _cnae = cnae;
            _cnaeID = cnae.CnaeID;
            return this;
        }

        internal CertidaoPessoaJuridicaAtividadeEconomicaBuilder SendoAtividadePrimaria()
        {
            _atividadePrimaria = true;
            return this;
        }

        internal CertidaoPessoaJuridicaAtividadeEconomica Criar()
        {
            return new CertidaoPessoaJuridicaAtividadeEconomica
            {
                CertidaoPessoaJuridicaID = _certidaoPessoaJuridicaID,
                CertidaoPessoaJuridica = _certidaoPessoaJuridica,
                CnaeID = _cnaeID,
                AtividadeEconomicaID = _atividadeEconomicaID,
                AtividadePrimaria = _atividadePrimaria,
                Cnae = _cnae
            };
        }
    }
}