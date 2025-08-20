namespace Test.Logic.Builders.Atendimento.Certidao.PJ
{
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;

    internal class CertidaoPessoaJuridicaResponsavelTecnicoBuilder
    {
        private int _certidaoPessoaJuridicaResponsavelTecnicoID;
        private int _certidaoPessoaJuridicaID;
        private int _profissionalPessoaID;
        private string _nome;
        private string _numeroRegistro;
        private string _numeroVisto;
        private string _rnp;
        private DateTime? _dataRegistro;
        private ProfissionalSistema _profissionalSistema;
        private CertidaoPessoaJuridica _certidaoPessoaJuridica;
        private readonly List<ProfissionalTitulo> _titulos = new List<ProfissionalTitulo>();
        private readonly List<CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa> _tecnicosEmOutrasEmpresa = new List<CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa>();

        internal static CertidaoPessoaJuridicaResponsavelTecnicoBuilder CriarUmaNovaCertidaoPessoaJuridicaResponsavelTecnico()
        {
            return new CertidaoPessoaJuridicaResponsavelTecnicoBuilder();
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComCertidaoPessoaJuridicaResponsavelTecnicoID(int certidaoPessoaJuridicaResponsavelTecnicoID)
        {
            _certidaoPessoaJuridicaResponsavelTecnicoID = certidaoPessoaJuridicaResponsavelTecnicoID;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComCertidaoPessoaJuridicaID(int certidaoPessoaJuridicaID)
        {
            _certidaoPessoaJuridicaID = certidaoPessoaJuridicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComCertidaoPessoaJuridica(CertidaoPessoaJuridica certidaoPessoaJuridica)
        {
            _certidaoPessoaJuridica = certidaoPessoaJuridica;
            _certidaoPessoaJuridicaID = certidaoPessoaJuridica.CertidaoPessoaJuridicaID;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            _profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalPessoaID = profissionalSistema.PessoaID;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComNumeroVisto(string numeroVisto)
        {
            _numeroVisto = numeroVisto;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComRnp(string rnp)
        {
            _rnp = rnp;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder ComDataRegistro(DateTime dataRegistro)
        {
            _dataRegistro = dataRegistro;
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder AdicionarProfissionalTitulo(ProfissionalTitulo profissionalTitulo)
        {
            _titulos.Add(profissionalTitulo);
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnicoBuilder AdicionarCertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa(CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa)
        {
            _tecnicosEmOutrasEmpresa.Add(certidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresa);
            return this;
        }

        internal CertidaoPessoaJuridicaResponsavelTecnico Criar()
        {
            return new CertidaoPessoaJuridicaResponsavelTecnico
            {
                CertidaoPessoaJuridicaID = _certidaoPessoaJuridicaID,
                Certidao = _certidaoPessoaJuridica,
                CertidaoPessoaJuridicaResponsavelTecnicoID = _certidaoPessoaJuridicaResponsavelTecnicoID,
                DataRegistro = _dataRegistro,
                Nome = _nome,
                NumeroRegistro = _numeroRegistro,
                NumeroVisto = _numeroVisto,
                Profissional = _profissionalSistema,
                ProfissionalPessoaID = _profissionalPessoaID,
                Rnp = _rnp,
                TecnicoEmOutrasEmpresa = _tecnicosEmOutrasEmpresa,
                Titulos = _titulos
            };
        }
    }
}