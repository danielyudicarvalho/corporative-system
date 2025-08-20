namespace Test.Logic.Builders.Administracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using System;

    internal class AreaRamalBuilder
    {
        private int _areaRamalID;
        private int _areaID;
        private int _ramal;
        private ESituacaoAreaRamal _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private Area _area;

        internal static AreaRamalBuilder CriarUmaNovaAreaRamal()
        {
            return new AreaRamalBuilder();
        }

        internal AreaRamalBuilder ComAreaRamalID(int areaRamalID)
        {
            _areaRamalID = areaRamalID;
            return this;
        }

        internal AreaRamalBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal AreaRamalBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal AreaRamalBuilder ComRamal(int ramal)
        {
            _ramal = ramal;
            return this;
        }

        internal AreaRamalBuilder ComSituacao(ESituacaoAreaRamal situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AreaRamalBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal AreaRamalBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal AreaRamal Criar()
        {
            return new AreaRamal
            {
                Area = _area,
                AreaID = _areaID,
                AreaRamalID = _areaRamalID,
                Ramal = _ramal,
                SituacaoValorID = _situacaoValorID,
                DataCadastro = _dataCadastro,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}