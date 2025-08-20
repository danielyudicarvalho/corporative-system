namespace Test.Logic.Builders.Diaria.AlcadaAprovacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using System;

    internal class DiariaAlcadaAprovacaoAprovadorBuilder
    {
        private int _diariaAlcadaAprovacaoAprovadorID;
        private int _diariaAlcadaAprovacaoID;
        private int _areaID;
        private int _cargoID;
        private int _ordem;
        private ESituacaoDiariaAlcadaAprovacaoAprovador _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DiariaAlcadaAprovacao _alcadaAprovacao;
        private Area _area;
        private Cargo _cargo;

        internal static DiariaAlcadaAprovacaoAprovadorBuilder CriarUmaNovaDiariaAlcadaAprovacao()
        {
            return new DiariaAlcadaAprovacaoAprovadorBuilder();
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComDiariaAlcadaAprovacaoAprovadorID(int diariaAlcadaAprovacaoAprovadorID)
        {
            _diariaAlcadaAprovacaoAprovadorID = diariaAlcadaAprovacaoAprovadorID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComDiariaAlcadaAprovacaoID(int diariaAlcadaAprovacaoID)
        {
            _diariaAlcadaAprovacaoID = diariaAlcadaAprovacaoID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComAlcadaAprovacao(DiariaAlcadaAprovacao alcadaAprovacao)
        {
            _alcadaAprovacao = alcadaAprovacao;
            _diariaAlcadaAprovacaoID = alcadaAprovacao.DiariaAlcadaAprovacaoID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComCargoID(int cargoID)
        {
            _cargoID = cargoID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComCargo(Cargo cargo)
        {
            _cargo = cargo;
            _cargoID = cargo.CargoID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComOrdem(int ordem)
        {
            _ordem = ordem;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovadorBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaAlcadaAprovacaoAprovador Criar()
        {
            return new DiariaAlcadaAprovacaoAprovador
            {
                AlcadaAprovacao = _alcadaAprovacao,
                CargoID = _cargoID,
                Ordem = _ordem,
                Area = _area,
                SituacaoValorID = _situacaoValorID,
                DiariaAlcadaAprovacaoID = _diariaAlcadaAprovacaoID,
                Cargo = _cargo,
                AreaID = _areaID,
                DiariaAlcadaAprovacaoAprovadorID = _diariaAlcadaAprovacaoAprovadorID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}