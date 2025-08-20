namespace Test.Logic.Builders.Eleicao
{
    using Domain.Logic.Entities.Eleicao;
    using System;
    using Domain.Logic.ConstantTypes;
    public class LocalVotacaoBuilder
    {
        private int localVotacaoID;
        private int calendarioEleitoralID;
        private int municipioID;
        private ESituacaoLocalVotacao situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        public static LocalVotacaoBuilder CriarUmNovoLocalVotacao()
        {
            return new LocalVotacaoBuilder();
        }
        public LocalVotacaoBuilder ComCalendarioEleitoralID(int calendarioEleitoralID)
        {
            this.calendarioEleitoralID = calendarioEleitoralID;
            return this;
        }

        public LocalVotacaoBuilder ComLocalVotacaoID(int localVotacaoID)
        {
            this.localVotacaoID = localVotacaoID;
            return this;
        }

        public LocalVotacaoBuilder ComMunicipioID(int municipioID)
        {
            this.municipioID = municipioID;
            return this;
        }


        public LocalVotacaoBuilder ComSituacaoValorID(ESituacaoLocalVotacao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public LocalVotacaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public LocalVotacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }
        public LocalVotacao Criar()
        {
            return new LocalVotacao
            {
                MunicipioID = municipioID,
                LocalVotacaoID = localVotacaoID,
                CalendarioEleitoralID = calendarioEleitoralID,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro
            };
        }
    }
}
