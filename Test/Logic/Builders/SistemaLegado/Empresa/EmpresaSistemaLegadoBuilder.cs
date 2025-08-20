namespace Test.Logic.Builders.SistemaLegado.Empresa
{
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Entities.Galera.Financeiro;
    using System;
    using System.Collections.Generic;

    internal class EmpresaSistemaLegadoBuilder
    {
        private int _empresaPocoID;
        private string _numeroRegistro;
        private string _numeroVisto;
        private string _razaoSocial;
        private string _cnpj;
        private string _tipoEmpresa;
        private DateTime _dataValidade;
        private int _situacaoPocoID;
        private string _complemento;
        private string _endereco;
        private string _bairro;
        private string _estado;
        private int _cidadeID;
        private string _cep;
        private string _telefone;
        private string _ddd;
        private string _fax;
        private string _email;
        private string _caixaPostal;
        private string _situEndereco;
        private string _nomeFantasia;
        private SituacaoResponsavelGaleraPoco _situacao;
        private readonly List<AnuidadeEmpresaGaleraPoco> _anuidades = new List<AnuidadeEmpresaGaleraPoco>();

        internal static EmpresaSistemaLegadoBuilder CriarUmaNovaEmpresaSistema()
        {
            return new EmpresaSistemaLegadoBuilder();
        }

        internal EmpresaSistemaLegadoBuilder ComEmpresaPocoID(int empresaPocoID)
        {
            _empresaPocoID = empresaPocoID;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComNumeroVisto(string numeroVisto)
        {
            _numeroVisto = numeroVisto;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComRazaoSocial(string razaoSocial)
        {
            _razaoSocial = razaoSocial;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComCNPJ(string cnpj)
        {
            _cnpj = cnpj;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComTipoEmpresa(string tipoEmpresa)
        {
            _tipoEmpresa = tipoEmpresa;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComDataValidade(DateTime dataValidade)
        {
            _dataValidade = dataValidade;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComSituacao(int situacaoPocoID)
        {
            _situacaoPocoID = situacaoPocoID;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComComplemento(string complemento)
        {
            _complemento = complemento;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComEndereco(string endereco)
        {
            _endereco = endereco;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComBairro(string bairro)
        {
            _bairro = bairro;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComEstado(string estado)
        {
            _estado = estado;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComCidadeID(int cidadeID)
        {
            _cidadeID = cidadeID;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComCep(string cep)
        {
            _cep = cep;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComTelefone(string telefone)
        {
            _telefone = telefone;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComDDD(string ddd)
        {
            _ddd = ddd;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComFax(string fax)
        {
            _fax = fax;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComCaixaPostal(string caixaPostal)
        {
            _caixaPostal = caixaPostal;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComSituacaoEndereco(string situacaoEndereco)
        {
            _situEndereco = situacaoEndereco;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComNomeFantasia(string nomeFantasia)
        {
            _nomeFantasia = nomeFantasia;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder ComSituacao(SituacaoResponsavelGaleraPoco situacao)
        {
            _situacao = situacao;
            return this;
        }

        internal EmpresaSistemaLegadoBuilder AdicionarAnuidade(AnuidadeEmpresaGaleraPoco anuidade)
        {
            _anuidades.Add(anuidade);
            return this;
        }

        internal EmpresaSistemaLegado Criar()
        {
            return new EmpresaSistemaLegado
            {
                Anuidades = _anuidades,
                Bairro = _bairro,
                CaixaPostal = _caixaPostal,
                Cep = _cep,
                CidadeID = _cidadeID,
                CNPJ = _cnpj,
                Complemento = _complemento,
                DataValidade = _dataValidade,
                DDD = _ddd,
                Email = _email,
                EmpresaPocoID = _empresaPocoID,
                Endereco = _endereco,
                Estado = _estado,
                Fax = _fax,
                NomeFantasia = _nomeFantasia,
                NumeroRegistro = _numeroRegistro,
                NumeroVisto = _numeroVisto,
                RazaoSocial = _razaoSocial,
                Situacao = _situacao,
                SituacaoPocoID = _situacaoPocoID,
                SituEndereco = _situEndereco,
                Telefone = _telefone,
                TipoEmpresa = _tipoEmpresa
            };
        }
    }
}