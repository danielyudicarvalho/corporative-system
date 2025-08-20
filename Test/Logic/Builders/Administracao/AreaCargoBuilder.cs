namespace Test.Logic.Builders.Administracao
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using System;
    public class AreaCargoBuilder
    {
        private int areaCargoID;
        private int areaID;
        private int cargoID;
        private int? cargoPaiID;
        private int qtdMaximaCargo;
        private int? areaCargoPaiID;
        private ESituacaoCargo situacaoValorID;
        private DateTime dataCadastro;
        private int usuarioCadastroID;
        private Cargo cargo;
        private AreaCargo areaCargoPai;
        private Area area;
        private readonly IList<AreaCargo> filhos  = new List<AreaCargo>();

        internal static AreaCargoBuilder CriarUmaNovaAreaCargo()
        {
            return new AreaCargoBuilder();
        }

        internal AreaCargoBuilder ComAreaCargoID(int areaCargoID)
        {
            this.areaCargoID = areaCargoID;
            return this;
        }

        internal AreaCargoBuilder ComAreaID(int areaID)
        {
            this.areaID = areaID;
            return this;
        }

        internal AreaCargoBuilder ComArea(Area area)
        {
            areaID = area.AreaID;
            this.area = area;
            return this;
        }


        internal AreaCargoBuilder ComCargoID(int cargoID)
        {
            this.cargoID = cargoID;
            return this;
        }

        internal AreaCargoBuilder ComCargoPaiID(int cargoPaiID)
        {
            this.cargoPaiID = cargoPaiID;
            return this;
        }

        internal AreaCargoBuilder ComCargo(Cargo cargo)
        {
            this.cargo = cargo;
            cargoID = cargo.CargoID;
            return this;
        }

        internal AreaCargoBuilder ComAreaCargoPai(AreaCargo pai)
        {
            areaCargoPai = pai;
            areaCargoPaiID = pai.AreaCargoID;
            return this;
        }

        internal AreaCargoBuilder ComAreaCargoPaiID(int areaCargoID)
        {
            areaCargoPaiID = areaCargoID;
            return this;
        }

        internal AreaCargoBuilder ComQtdMaximaCargo(int qtdMaximaCargo)
        {
            this.qtdMaximaCargo = qtdMaximaCargo;
            return this;
        }

        internal AreaCargoBuilder ComSituacao(ESituacaoCargo situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal AreaCargoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal AreaCargoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal AreaCargoBuilder AdicionarFilho(AreaCargo areaCargo)
        {
            filhos.Add(areaCargo);
            return this;
        }

        public AreaCargo Criar()
        {
            return new AreaCargo
            {
                AreaCargoID = areaCargoID,
                AreaID = areaID,
                CargoID = cargoID,
                CargoPaiID = cargoPaiID,
                AreaCargoPaiID = areaCargoPaiID,
                QtdMaximaCargo = qtdMaximaCargo,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                Cargo = cargo,
                Area = area,
                AreaCargoPai = areaCargoPai,
                Filhos = filhos
            };
        }
    }
}
