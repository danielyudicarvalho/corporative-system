using Domain.Logic.Entities.Cadastro.Calendario;

namespace Test.Logic.Builders.Cadastro
{
    using System.Collections.Generic;
    using System;
    using Domain.Logic.ConstantTypes;
    public class CalendarioBuilder
    {
        private int calendarioID;
        private string descricao;
        private DateTime dataInicio;
        private DateTime dataFim;
        private ETipoCalendario tipoCalendarioValorID;
        private ESituacaoCalendario situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private readonly IList<CalendarioPerfil> perfis = new List<CalendarioPerfil>();

        public static CalendarioBuilder CriarUmNovoCalendario()
        {
            return new CalendarioBuilder();
        }

        public CalendarioBuilder ComCalendarioID(int calendarioID)
        {
            this.calendarioID = calendarioID;
            return this;
        }

        public CalendarioBuilder ComDescricao(string descricao)
        {
            this.descricao = descricao;
            return this;
        }

        public CalendarioBuilder ComDataInicio(DateTime dataInicio)
        {
            this.dataInicio = dataInicio;
            return this;
        }

        public CalendarioBuilder ComDataFim(DateTime dataFim)
        {
            this.dataFim = dataFim;
            return this;
        }

        public CalendarioBuilder ComTipoCalendarioValorID(ETipoCalendario tipoCalendarioValorID)
        {
            this.tipoCalendarioValorID = tipoCalendarioValorID;
            return this;
        }

        public CalendarioBuilder ComSituacaoValorID(ESituacaoCalendario situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public CalendarioBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public CalendarioBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public CalendarioBuilder AdicionarPerfil(int perfilID, int metodoID)
        {
            perfis.Add(new CalendarioPerfil(perfilID,metodoID,usuarioCadastroID));
            return this;
        }

        public Calendario Criar()
        {
            return new Calendario
            {
                CalendarioID = calendarioID,
                Descricao = descricao,
                DataInicio = dataInicio,
                DataFim = dataFim,
                TipoCalendarioValorID = tipoCalendarioValorID,
                SituacaoValorID = situacaoValorID,
                DataCadastro = dataCadastro,
                UsuarioCadastroID = usuarioCadastroID,
                Perfis = perfis
            };
        }

    }
}
