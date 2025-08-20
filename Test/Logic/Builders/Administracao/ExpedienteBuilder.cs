namespace Test.Logic.Builders.Administracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    internal class ExpedienteBuilder
    {
        private int expedienteID;
        private TimeSpan inicio;
        private TimeSpan fim;
        private DateTime? data;
        private ESituacaoExpediente situacaoValorID;
        private int? perfilID;
        private Perfil perfil;

        internal static ExpedienteBuilder CriarUmNovoExpediente()
        {
            return new ExpedienteBuilder();
        }

        internal ExpedienteBuilder ComExpedienteID(int expedienteID) 
        { 
            this.expedienteID = expedienteID;
            return this;
        }

        internal ExpedienteBuilder ComInicio(TimeSpan inicio)
        {
            this.inicio  = inicio;
            return this;
        }

        internal ExpedienteBuilder ComFim(TimeSpan fim)
        {
            this.fim = fim;
            return this;
        }

        internal ExpedienteBuilder ComData(DateTime data)
        {
            this.data = data;
            return this;
        }


        internal ExpedienteBuilder ComSituacaoValorID(ESituacaoExpediente situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ExpedienteBuilder ComPerfilID(int perfilID)
        {
            this.perfilID = perfilID;
            return this;
        }

        internal ExpedienteBuilder ComPerfil(Perfil perfil)
        {
            this.perfil = perfil;
            return this;
        }

        internal Expediente Criar() 
        {
            return new Expediente
            {
                ExpedienteID = expedienteID,
                Inicio = inicio,    
                Fim = fim,
                Data = data,
                SituacaoValorID = situacaoValorID,
                PerfilID = perfilID,
                Perfil = perfil,
            };
        }
    }
}
