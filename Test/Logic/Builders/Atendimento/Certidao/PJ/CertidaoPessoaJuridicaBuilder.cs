namespace Test.Logic.Builders.Atendimento.Certidao.PJ
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Collections.Generic;

    internal class CertidaoPessoaJuridicaBuilder
    {
        private int _certidaoPessoaJuridicaID;
        private Guid _numero;
        private ETipoCertidaoPJ _tipoCertidaoPJValorID;
        private int _empresaPessoaID;
        private string _razaoSocial;
        private string _objetoSocial;
        private string _endereco;
        private string _cep;
        private decimal _capitalSocial;
        private string _naturezaJuridica;
        private string _restricao;
        private string _profissionalEmOutraEmpresa;
        private DateTime? _dataRegistro;
        private DateTime _dataValidade;
        private ESituacaoCertidaoPessoaJuridica _situacaoValorID;
        private int? _processoID;
        private EmpresaSistema _empresaSistema;
        private Processo _processo;
        private readonly List<CertidaoPessoaJuridicaAtividadeEconomica> _atividadesEconomicas = new List<CertidaoPessoaJuridicaAtividadeEconomica>();
        private readonly List<CertidaoPessoaJuridicaComponenteEmpresa> _componentesEmpresa = new List<CertidaoPessoaJuridicaComponenteEmpresa>();
        private readonly List<CertidaoPessoaJuridicaResponsavelTecnico> _quadrosTecnico = new List<CertidaoPessoaJuridicaResponsavelTecnico>();

        internal static CertidaoPessoaJuridicaBuilder CriarUmaNovaCertidaoPessoaJuridica()
        {
            return new CertidaoPessoaJuridicaBuilder();
        }

        internal CertidaoPessoaJuridicaBuilder ComCertidaoPessoaJuridicaID(int certidaoPessoaJuridicaID)
        {
            _certidaoPessoaJuridicaID = certidaoPessoaJuridicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComNumero(Guid numero)
        {
            _numero = numero;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComTipoCertidaoPJ(ETipoCertidaoPJ tipoCertidaoPJValorID)
        {
            _tipoCertidaoPJValorID = tipoCertidaoPJValorID;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComEmpresaPessoaID(int empresaPessoaID)
        {
            _empresaPessoaID = empresaPessoaID;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComEmpresaSistema(EmpresaSistema empresaSistema)
        {
            _empresaSistema = empresaSistema;
            _empresaPessoaID = empresaSistema.PessoaID;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComRazaoSocial(string razaoSocial)
        {
            _razaoSocial = razaoSocial;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComObjetoSocial(string objetoSocial)
        {
            _objetoSocial = objetoSocial;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComEndereco(string endereco)
        {
            _endereco = endereco;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComCep(string cep)
        {
            _cep = cep;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComCapitalSocial(decimal capitalSocial)
        {
            _capitalSocial = capitalSocial;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComNaturezaJuridica(string naturezaJuridica)
        {
            _naturezaJuridica = naturezaJuridica;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComRestricao(string restricao)
        {
            _restricao = restricao;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComProfissionalEmOutraEmpresa(string profissionalEmOutraEmpresa)
        {
            _profissionalEmOutraEmpresa = profissionalEmOutraEmpresa;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComDataRegistro(DateTime dataRegistro)
        {
            _dataRegistro = dataRegistro;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComDataValidade(DateTime dataValidade)
        {
            _dataValidade = dataValidade;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComSituacaoValorID(ESituacaoCertidaoPessoaJuridica situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComProcessoID(int processoID)
        {
            _processoID = processoID;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder ComProcesso(Processo processo)
        {
            _processo = processo;
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder AdicionarCertidaoPessoaJuridicaAtividadeEconomica(CertidaoPessoaJuridicaAtividadeEconomica certidaoPessoaJuridicaAtividadeEconomica)
        {
            _atividadesEconomicas.Add(certidaoPessoaJuridicaAtividadeEconomica);
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder AdicionarCertidaoPessoaJuridicaComponenteEmpresa(CertidaoPessoaJuridicaComponenteEmpresa certidaoPessoaJuridicaComponenteEmpresa)
        {
            _componentesEmpresa.Add(certidaoPessoaJuridicaComponenteEmpresa);
            return this;
        }

        internal CertidaoPessoaJuridicaBuilder AdicionarCertidaoPessoaJuridicaResponsavelTecnico(CertidaoPessoaJuridicaResponsavelTecnico certidaoPessoaJuridicaResponsavelTecnico)
        {
            _quadrosTecnico.Add(certidaoPessoaJuridicaResponsavelTecnico);
            return this;
        }

        internal CertidaoPessoaJuridica Criar()
        {
            return new CertidaoPessoaJuridica
            {
                TipoCertidaoPJValorID = _tipoCertidaoPJValorID,
                SituacaoValorID = _situacaoValorID,
                DataValidade = _dataValidade,
                EmpresaSistema = _empresaSistema,
                CertidaoPessoaJuridicaID = _certidaoPessoaJuridicaID,
                AtividadesEconomicas = _atividadesEconomicas,
                CapitalSocial = _capitalSocial,
                Cep = _cep,
                ComponentesEmpresa = _componentesEmpresa,
                DataRegistro = _dataRegistro,
                EmpresaPessoaID = _empresaPessoaID,
                Endereco = _endereco,
                NaturezaJuridica = _naturezaJuridica,
                Numero = _numero,
                ObjetoSocial = _objetoSocial,
                Processo = _processo,
                ProcessoID = _processoID,
                ProfissionalEmOutraEmpresa = _profissionalEmOutraEmpresa,
                QuadroTecnico = _quadrosTecnico,
                RazaoSocial = _razaoSocial,
                Restricao = _restricao
            };
        }
    }
}