namespace Test.Logic.Builders.Diaria
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using System;

    internal class DiariaDeslocamentoTerrestreBuilder
    {
        private int _diariaDeslocamentoTerrestreID;
        private int _municipioOrigemID;
        private int _municipioDestinoID;
        private int _quilometro;
        private ESituacaoDiariaDeslocamentoTerrestre _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private Municipio _municipioOrigem;
        private Municipio _municipioDestino;

        internal static DiariaDeslocamentoTerrestreBuilder CriarUmaNovaDiariaDeslocamentoTerrestre()
        {
            return new DiariaDeslocamentoTerrestreBuilder();
        }

        internal DiariaDeslocamentoTerrestreBuilder ComDiariaDeslocamentoTerrestreID(int diariaDeslocamentoTerrestreID)
        {
            _diariaDeslocamentoTerrestreID = diariaDeslocamentoTerrestreID;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComMunicipioOrigemID(int municipioOrigemID)
        {
            _municipioOrigemID = municipioOrigemID;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComMunicipioOrigem(Municipio municipioOrigem)
        {
            _municipioOrigem = municipioOrigem;
            _municipioOrigemID = municipioOrigem.MunicipioID;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComMunicipioDestinoID(int municipioDestinoID)
        {
            _municipioDestinoID = municipioDestinoID;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComMunicipioDestino(Municipio municipioDestino)
        {
            _municipioDestino = municipioDestino;
            _municipioDestinoID = municipioDestino.MunicipioID;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComQuilometro(int quilometro)
        {
            _quilometro = quilometro;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComSituacao(ESituacaoDiariaDeslocamentoTerrestre situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaDeslocamentoTerrestreBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaDeslocamentoTerrestre Criar()
        {
            return new DiariaDeslocamentoTerrestre
            {
                MunicipioOrigemID = _municipioOrigemID,
                MunicipioDestinoID = _municipioDestinoID,
                MunicipioDestino = _municipioDestino,
                MunicipioOrigem = _municipioOrigem,
                Quilometro = _quilometro,
                SituacaoValorID = _situacaoValorID,
                DiariaDeslocamentoTerrestreID = _diariaDeslocamentoTerrestreID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}