namespace Test.Logic.Builders.Cadastro.PessoaJuridica
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;

    internal class ComponenteEmpresaBuilder
    {
        private int _componenteEmpresaID;
        private int _pessoaID;
        private int? _profissionalSistemaID;
        private int? _empresaSistemaID;
        private string _nome;
        private string _cpfCnpj;
        private EQualificacaoPJ? _qualificacaoPJID;
        private ESituacaoComponenteEmpresa _situacaoValorID;
        private string _formacao;
        private int? _grauInstrucaoValorID;
        private long _quantidadeCotas;
        private PessoaJuridica _pessoaJuridica;
        private ProfissionalSistema _profissionalSistema;
        private Domain.Logic.Entities.Cadastro.PJ.Empresa.EmpresaSistema _empresaSistema;

        internal static ComponenteEmpresaBuilder CriarUmNovoComponenteEmpresa()
        {
            return new ComponenteEmpresaBuilder();
        }

        internal ComponenteEmpresaBuilder ComcomponenteEmpresaID(int componenteEmpresaID)
        {
            _componenteEmpresaID = componenteEmpresaID;
            return this;
        }

        internal ComponenteEmpresaBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ComponenteEmpresaBuilder ComPessoaJuridica(PessoaJuridica pessoaJuridica)
        {
            _pessoaJuridica = pessoaJuridica;
            _pessoaID = pessoaJuridica.PessoaID;
            return this;
        }

        internal ComponenteEmpresaBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal ComponenteEmpresaBuilder ComEmpresaSistemaID(int empresaSistemaID)
        {
            _empresaSistemaID = empresaSistemaID;
            return this;
        }

        internal ComponenteEmpresaBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal ComponenteEmpresaBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal ComponenteEmpresaBuilder ComQualificacaoPJID(EQualificacaoPJ? qualificacaoPJID)
        {
            _qualificacaoPJID = qualificacaoPJID;
            return this;
        }

        internal ComponenteEmpresaBuilder ComFormacao(string formacao)
        {
            _formacao = formacao;
            return this;
        }

        internal ComponenteEmpresaBuilder ComGrauInstrucaoValorID(int grauInstrucaoValorID)
        {
            _grauInstrucaoValorID = grauInstrucaoValorID;
            return this;
        }

        internal ComponenteEmpresaBuilder ComQuantidadeCotas(long quantidadeCotas)
        {
            _quantidadeCotas = quantidadeCotas;
            return this;
        }

        internal ComponenteEmpresaBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalSistemaID = profissionalSistema.PessoaID;
            _pessoaID = profissionalSistema.PessoaID;
            _nome = profissionalSistema.Nome;
            _cpfCnpj = profissionalSistema.Cpf;
            return this;
        }

        internal ComponenteEmpresaBuilder ComEmpresaSistema(Domain.Logic.Entities.Cadastro.PJ.Empresa.EmpresaSistema empresaSistema)
        {
            _empresaSistema = empresaSistema;
            _empresaSistemaID = empresaSistema.PessoaID;
            _pessoaID = empresaSistema.PessoaID;
            _nome = empresaSistema.Nome;
            _cpfCnpj = empresaSistema.CpfCnpj;
            return this;
        }

        internal ComponenteEmpresaBuilder ComSituacao(ESituacaoComponenteEmpresa situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ComponenteEmpresa Criar()
        {
            return new ComponenteEmpresa
            {
                ComponenteEmpresaID = _componenteEmpresaID,
                PessoaID = _pessoaID,
                ProfissionalSistemaID = _profissionalSistemaID,
                EmpresaSistemaID = _empresaSistemaID,
                Nome = _nome,
                CpfCnpj = _cpfCnpj,
                QualificacaoPJID = _qualificacaoPJID,
                Formacao = _formacao,
                GrauInstrucaoValorID = _grauInstrucaoValorID,
                QuantidadeCotas = _quantidadeCotas,
                ProfissionalSistema = _profissionalSistema,
                EmpresaSistema = _empresaSistema,
                SituacaoValorID = _situacaoValorID,
                PessoaJuridica = _pessoaJuridica
            };
        }
    }
}