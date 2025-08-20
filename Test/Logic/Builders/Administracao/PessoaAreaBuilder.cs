namespace Test.Logic.Builders.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System;
    using System.Collections.Generic;

    internal class PessoaAreaBuilder
    {
        private int _pessoaAreaID;
        private int _pessoaID;
        private int _areaID;
        private int? _cargoID;
        private DateTime _dataInicio;
        private DateTime? _dataFinal;
        private DateTime? _dataPrevisaoTermino;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private Area _area;
        private Cargo _cargo;
        private PessoaFisica _pessoa;
        private readonly List<Relato> _relatos = new List<Relato>();
        private readonly List<ColaboradorAreaLotacaoRamal> _ramais  = new List<ColaboradorAreaLotacaoRamal>();

        internal static PessoaAreaBuilder CriarUmaNovaPessoaArea()
        {
            return new PessoaAreaBuilder();
        }

        internal PessoaAreaBuilder ComPessoaAreaID(int pessoaAreaID)
        {
            _pessoaAreaID = pessoaAreaID;
            return this;
        }

        internal PessoaAreaBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal PessoaAreaBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal PessoaAreaBuilder ComCargoID(int cargoID)
        {
            _cargoID = cargoID;
            return this;
        }

        internal PessoaAreaBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal PessoaAreaBuilder ComCargo(Cargo cargo)
        {
            _cargo = cargo;
            _cargoID = cargo.CargoID;
            return this;
        }

        internal PessoaAreaBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal PessoaAreaBuilder ComDataFinal(DateTime dataFinal)
        {
            _dataFinal = dataFinal;
            return this;
        }

        internal PessoaAreaBuilder ComDataPrevisaoTermino(DateTime dataPrevisaoTermino)
        {
            _dataPrevisaoTermino = dataPrevisaoTermino;
            return this;
        }

        internal PessoaAreaBuilder ComPessoa(PessoaFisica pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            return this;
        }

        internal PessoaAreaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal PessoaAreaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal PessoaAreaBuilder AdicionarRelato(Relato relato)
        {
            _relatos.Add(relato);
            return this;
        }

        internal PessoaAreaBuilder AdicionarRamal(ColaboradorAreaLotacaoRamal ramal)
        {
            _ramais.Add(ramal);
            return this;
        }

        internal PessoaArea Criar()
        {
            return new PessoaArea
            {
                PessoaAreaID = _pessoaAreaID,
                PessoaID = _pessoaID,
                AreaID = _areaID,
                CargoID = _cargoID,
                Pessoa = _pessoa,
                DataInicio = _dataInicio,
                DataFinal = _dataFinal,
                DataPrevisaoTermino = _dataPrevisaoTermino,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                Area = _area,
                Cargo = _cargo,
                Ramais = _ramais,
                Relatos = _relatos
            };
        }
    }
}