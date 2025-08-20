namespace Test.Logic.Builders.SistemaLegado.Profissional
{
    using Domain.Logic.Entities.Galera;
    using System;
    using System.Collections.Generic;

    internal class ProfissionalSistemaLegadoBuilder
    {
        private int _profissionalPocoID;
        private string _nome;
        private string _cpf;
        private string _numeroRegistro;
        private string _numeroVisto;
        private string _tipoProfissional;
        private DateTime? _dataValidadeProfissionalProvisorio;
        private int _situacaoPocoID;
        private string _naturalidade;
        private int _cidadeID;
        private string _complemento;
        private string _endereco;
        private string _bairro;
        private string _estado;
        private string _tipoEndereco;
        private string _cep;
        private string _ddd;
        private string _ramal;
        private string _celular;
        private string _fax;
        private string _email;
        private string _pais;
        private string _senha;
        private DateTime _dataValidadeAnuidade;
        private SituacaoResponsavelGaleraPoco _situacao;
        private readonly List<ProfissionalTituloSistemaLegado> _titulos = new List<ProfissionalTituloSistemaLegado>();

        internal static ProfissionalSistemaLegadoBuilder CriarUmNovoProfissional()
        {
            return new ProfissionalSistemaLegadoBuilder();
        }

        internal ProfissionalSistemaLegadoBuilder ComProfissionalPocoID(int profissionalPocoID)
        {
            _profissionalPocoID = profissionalPocoID;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComCPF(string cpf)
        {
            _cpf = cpf;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComNumeroVisto(string numeroVisto)
        {
            _numeroVisto = numeroVisto;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComTipoProfissional(string tipoProfissional)
        {
            _tipoProfissional = tipoProfissional;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComDataValidadeProfissionalProvisorio(DateTime dataValidadeProfissionalProvisorio)
        {
            _dataValidadeProfissionalProvisorio = dataValidadeProfissionalProvisorio;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComSituacaoPocoID(int situacaoPocoID)
        {
            _situacaoPocoID = situacaoPocoID;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComNaturalidade(string naturalidade)
        {
            _naturalidade = naturalidade;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComCidadeID(int cidadeID)
        {
            _cidadeID = cidadeID;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComComplemento(string complemento)
        {
            _complemento = complemento;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComEndereco(string endereco)
        {
            _endereco = endereco;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComBairro(string bairro)
        {
            _bairro = bairro;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComEstado(string estado)
        {
            _estado = estado;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComTipoEndereco(string tipoEndereco)
        {
            _tipoEndereco = tipoEndereco;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComCep(string cep)
        {
            _cep = cep;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComDDD(string ddd)
        {
            _ddd = ddd;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComRamal(string ramal)
        {
            _ramal = ramal;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComCelular(string celular)
        {
            _celular = celular;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComFax(string fax)
        {
            _fax = fax;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComPais(string pais)
        {
            _pais = pais;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComSenha(string senha)
        {
            _senha = senha;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComDataValidadeAnuidade(DateTime dataValidadeAnuidade)
        {
            _dataValidadeAnuidade = dataValidadeAnuidade;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder ComSituacaoResponsavel(SituacaoResponsavelGaleraPoco situacaoResponsavel)
        {
            _situacao = situacaoResponsavel;
            return this;
        }

        internal ProfissionalSistemaLegadoBuilder AdicionarTitulo(ProfissionalTituloSistemaLegado titulo)
        {
            _titulos.Add(titulo);
            return this;
        }

        internal ProfissionalSistemaLegado Criar()
        {
            return new ProfissionalSistemaLegado
            {
                Bairro = _bairro,
                Celular = _celular,
                Cep = _cep,
                CidadeID = _cidadeID,
                Complemento = _complemento,
                CPF = _cpf,
                DataValidadeAnuidade = _dataValidadeAnuidade,
                DataValidadeProfissionalProvisorio = _dataValidadeProfissionalProvisorio,
                DDD = _ddd,
                Email = _email,
                Endereco = _endereco,
                Estado = _estado,
                Fax = _fax,
                Naturalidade = _naturalidade,
                Nome = _nome,
                NumeroRegistro = _numeroRegistro,
                NumeroVisto = _numeroVisto,
                Pais = _pais,
                ProfissionalPocoID = _profissionalPocoID,
                Ramal = _ramal,
                Senha = _senha,
                Situacao = _situacao,
                SituacaoPocoID = _situacaoPocoID,
                TipoEndereco = _tipoEndereco,
                TipoProfissional = _tipoProfissional,
                Titulos = _titulos
            };
        }
    }
}