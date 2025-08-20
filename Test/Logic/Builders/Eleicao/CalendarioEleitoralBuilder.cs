namespace Test.Logic.Builders.Eleicao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Eleicao;
    using System.Collections.Generic;
    public class CalendarioEleitoralBuilder
    {
        private int calendarioEleitoralID;
        private string descricao;
        private DateTime dataInicio;
        private DateTime dataFim;
        private ETipoCalendarioEleitoral tipoCalendarioEleitoralValorID;
        private ESituacaoCalendarioEleitoral situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private IList<LocalVotacao> locais = new List<LocalVotacao>();

        public static CalendarioEleitoralBuilder CriarUmNovoCalendarioEleitoral()
        {
            return new CalendarioEleitoralBuilder();
        }

        public CalendarioEleitoralBuilder ComCalendarioEleitoralID(int calendarioEleitoralID)
        {
            this.calendarioEleitoralID = calendarioEleitoralID;
            return this;
        }

        public CalendarioEleitoralBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        public CalendarioEleitoralBuilder ComDataInicio(DateTime dataInicio)
        {
            this.dataInicio = dataInicio;
            return this;
        }

        public CalendarioEleitoralBuilder ComDataFim(DateTime dataFim)
        {
            this.dataFim = dataFim;
            return this;
        }

        public CalendarioEleitoralBuilder ComTipoCalendarioEleitoralValorID(ETipoCalendarioEleitoral tipoCalendarioEleitoralValorID)
        {
            this.tipoCalendarioEleitoralValorID = tipoCalendarioEleitoralValorID;
            return this;
        }

        public CalendarioEleitoralBuilder ComSituacaoValorID(ESituacaoCalendarioEleitoral situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public CalendarioEleitoralBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public CalendarioEleitoralBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public CalendarioEleitoralBuilder AdicionarLocalVotacao(LocalVotacao localVotacao)
        {
            locais.Add(localVotacao);
            return this;
        }

        public CalendarioEleitoral Criar()
        {
            return new CalendarioEleitoral
            {
                CalendarioEleitoralID = calendarioEleitoralID,
                Descricao = descricao,
                DataInicio = dataInicio,
                DataFim = dataFim,
                TipoCalendarioEleitoralValorID = tipoCalendarioEleitoralValorID,
                SituacaoValorID = situacaoValorID,
                DataCadastro = dataCadastro,
                UsuarioCadastroID = usuarioCadastroID,
                LocaisVotacao =  locais
            };
        }

    }
}
