namespace Test.Logic.Builders.Atendimento.Certidao.PJ
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;

    internal class CertidaoPessoaJuridicaComponenteEmpresaBuilder
    {
        private int _componenteID;
        private string _nome;
        private string _cpfCnpj;
        private string _formacao;
        private EQualificacaoPJ? _qualificaoPJID;
        private long _quantidadeCotas;
        private int _certidaoPessoaJuridicaID;
        private CertidaoPessoaJuridica _certidaoPessoaJuridica;

        internal static CertidaoPessoaJuridicaComponenteEmpresaBuilder CriarUmaNovaCertidaoPessoaJuridicaComponenteEmpresa()
        {
            return new CertidaoPessoaJuridicaComponenteEmpresaBuilder();
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComComponenteID(int componenteID)
        {
            _componenteID = componenteID;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComFormacao(string formacao)
        {
            _formacao = formacao;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComQualificaoPJID(EQualificacaoPJ qualificaoPJID)
        {
            _qualificaoPJID = qualificaoPJID;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComQuantidadeCotas(long quantidadeCotas)
        {
            _quantidadeCotas = quantidadeCotas;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComCertidaoPessoaJuridicaID(int certidaoPessoaJuridicaID)
        {
            _certidaoPessoaJuridicaID = certidaoPessoaJuridicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresaBuilder ComCertidaoPessoaJuridica(CertidaoPessoaJuridica certidaoPessoaJuridica)
        {
            _certidaoPessoaJuridica = certidaoPessoaJuridica;
            _certidaoPessoaJuridicaID = certidaoPessoaJuridica.CertidaoPessoaJuridicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaComponenteEmpresa Criar()
        {
            return new CertidaoPessoaJuridicaComponenteEmpresa
            {
                CertidaoPessoaJuridicaID = _certidaoPessoaJuridicaID,
                CertidaoPessoaJuridica = _certidaoPessoaJuridica,
                CpfCnpj = _cpfCnpj,
                ComponenteID = _componenteID,
                Formacao = _formacao,
                Nome = _nome,
                QualificaoPJID = _qualificaoPJID,
                QuantidadeCotas = _quantidadeCotas
            };
        }
    }
}