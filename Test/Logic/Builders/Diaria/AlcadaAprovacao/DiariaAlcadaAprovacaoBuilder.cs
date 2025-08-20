namespace Test.Logic.Builders.Diaria.AlcadaAprovacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using System;
    using System.Collections.Generic;

    internal class DiariaAlcadaAprovacaoBuilder
    {
        private int _diariaAlcadaAprovacaoID;
        private int _areaID;
        private ETipoParticipacao _tipoParticipacaoValorID;
        private ESituacaoDiariaAlcadaAprovacao _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private Area _area;
        private readonly List<DiariaAlcadaAprovacaoAprovador> _aprovadores = new List<DiariaAlcadaAprovacaoAprovador>();

        internal static DiariaAlcadaAprovacaoBuilder CriarUmaNovaDiariaAlcadaAprovacao()
        {
            return new DiariaAlcadaAprovacaoBuilder();
        }

        internal DiariaAlcadaAprovacaoBuilder ComDiariaAlcadaAprovacaoID(int diariaAlcadaAprovacaoID)
        {
            _diariaAlcadaAprovacaoID = diariaAlcadaAprovacaoID;
            return this;
        }

        internal DiariaAlcadaAprovacaoBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal DiariaAlcadaAprovacaoBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal DiariaAlcadaAprovacaoBuilder ComTipoParticipacao(ETipoParticipacao tipoParticipacaoValorID)
        {
            _tipoParticipacaoValorID = tipoParticipacaoValorID;
            return this;
        }

        internal DiariaAlcadaAprovacaoBuilder ComSituacao(ESituacaoDiariaAlcadaAprovacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaAlcadaAprovacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaAlcadaAprovacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaAlcadaAprovacaoBuilder AdicionarAprovador(DiariaAlcadaAprovacaoAprovador aprovador)
        {
            _aprovadores.Add(aprovador);
            return this;
        }

        internal DiariaAlcadaAprovacao Criar()
        {
            return new DiariaAlcadaAprovacao
            {
                Aprovadores = _aprovadores,
                Area = _area,
                TipoParticipacaoValorID = _tipoParticipacaoValorID,
                SituacaoValorID = _situacaoValorID,
                AreaID = _areaID,
                DiariaAlcadaAprovacaoID = _diariaAlcadaAprovacaoID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}