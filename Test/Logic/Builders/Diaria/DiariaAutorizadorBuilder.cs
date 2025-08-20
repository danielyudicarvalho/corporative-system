namespace Test.Logic.Builders.Diaria
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Diaria;
    using System;

    internal class DiariaAutorizadorBuilder
    {
        private int _diariaAutorizadorID;
        private int _cargoID;
        private ESituacaoDiariaAutorizador _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private Cargo _cargo;

        internal static DiariaAutorizadorBuilder CriarUmaNovaDiariaAutorizador()
        {
            return new DiariaAutorizadorBuilder();
        }

        internal DiariaAutorizadorBuilder ComDiariaAutorizadorID(int diariaAutorizadorID)
        {
            _diariaAutorizadorID = diariaAutorizadorID;
            return this;
        }

        internal DiariaAutorizadorBuilder ComCargoID(int cargoID)
        {
            _cargoID = cargoID;
            return this;
        }

        internal DiariaAutorizadorBuilder ComCargo(Cargo cargo)
        {
            _cargo = cargo;
            _cargoID = cargo.CargoID;
            return this;
        }

        internal DiariaAutorizadorBuilder ComSituacao(ESituacaoDiariaAutorizador situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaAutorizadorBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaAutorizadorBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaAutorizador Criar()
        {
            return new DiariaAutorizador
            {
                CargoID = _cargoID,
                SituacaoValorID = _situacaoValorID,
                Cargo = _cargo,
                DiariaAutorizadorID = _diariaAutorizadorID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}