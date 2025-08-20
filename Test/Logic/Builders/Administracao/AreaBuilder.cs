namespace Test.Logic.Builders.Administracao
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    internal class AreaBuilder
    {
        private int _areaID;
        private string _sigla;
        private string _descricao;
        private string _email;
        private int? _areaPaiID;
        private int _municipioID;
        private ESituacaoArea _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private Municipio _municipio;
        private Area _areaPai;
        private readonly List<PessoaArea> _pessoasAreas = new List<PessoaArea>();
        private readonly List<AreaRamal> _ramais = new List<AreaRamal>();
        private readonly List<AreaCargo> _cargos = new List<AreaCargo>();
        private readonly List<EstruturaBasica> _estruturasBasicas = new List<EstruturaBasica>();
        private readonly List<ProfissionalSistemaConselheiro> _conselheiros = new List<ProfissionalSistemaConselheiro>();
        private readonly IList<ProcessoAIInstanciaJulgadora> instanciasJulgadoras = new List<ProcessoAIInstanciaJulgadora>();

        internal static AreaBuilder CriarUmaNovaArea()
        {
            return new AreaBuilder();
        }

        internal AreaBuilder AdicionarPessoaArea(PessoaArea pessoaArea)
        {
            _pessoasAreas.Add(pessoaArea);
            return this;
        }

        internal AreaBuilder AdicionarRamal(AreaRamal ramal)
        {
            _ramais.Add(ramal);
            return this;
        }

        internal AreaBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal AreaBuilder ComSigla(string sigla)
        {
            _sigla = sigla;
            return this;
        }

        internal AreaBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal AreaBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal AreaBuilder ComAreaPaiID(int areaPaiID)
        {
            _areaPaiID = areaPaiID;
            return this;
        }

        internal AreaBuilder ComAreaPai(Area areaPai)
        {
            _areaPai = areaPai;
            _areaPaiID = areaPai.AreaID;
            return this;
        }

        internal AreaBuilder ComMunicipioID(int municipioID)
        {
            _municipioID = municipioID;
            return this;
        }

        internal AreaBuilder ComMunicipio(Municipio municipio)
        {
            _municipio = municipio;
            _municipioID = municipio.MunicipioID;
            return this;
        }

        internal AreaBuilder ComSituacao(ESituacaoArea situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AreaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal AreaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal AreaBuilder AdicionarAreaCargo(AreaCargo areaCargo)
        {
            _cargos.Add(areaCargo);
            return this;
        }

        internal AreaBuilder AdicionarCargo(Cargo cargo)
        {
            _cargos.Add(new AreaCargo { CargoID = cargo.CargoID, SituacaoValorID = ESituacaoCargo.ATIVO, Cargo = cargo });
            return this;
        }

        internal AreaBuilder AdicionarEstruturaBasica(EstruturaBasica estruturaBasica)
        {
            _estruturasBasicas.Add(estruturaBasica);
            return this;
        }

        internal AreaBuilder AdicionarConselheiro(ProfissionalSistemaConselheiro conselheiro)
        {
            _conselheiros.Add(conselheiro);
            return this;
        }

        internal AreaBuilder AdicionarInstanciaJulgadora(ProcessoAIInstanciaJulgadora instanciaJulgadora)
        {
            instanciasJulgadoras.Add(instanciaJulgadora);
            return this;
        }

        internal Area Criar()
        {
            return new Area
            {
                AreaID = _areaID,
                Cargos = _cargos,
                Sigla = _sigla,
                Descricao = _descricao,
                Email = _email,
                AreaPaiID = _areaPaiID,
                AreaPai = _areaPai,
                MunicipioID = _municipioID,
                Municipio = _municipio,
                SituacaoValorID = _situacaoValorID,
                PessoasAreas = _pessoasAreas,
                Ramais = _ramais,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID,
                EstruturasBasicas = _estruturasBasicas,
                Conselheiros = _conselheiros,
                InstanciasJulgadoras =  instanciasJulgadoras
            };
        }
    }
}