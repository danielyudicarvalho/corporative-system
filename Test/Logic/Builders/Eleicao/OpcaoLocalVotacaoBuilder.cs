namespace Test.Logic.Builders.Eleicao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Eleicao;
    public class OpcaoLocalVotacaoBuilder
    {
        private int opcaoLocalVotacaoID;
        private long protocoloID;
        private int localVotacaoID;
        private int profissionalSistemaID;
        private ESituacaoOpcaoLocalVotacao situacaoValorID;
        private DateTime dataCadastro;

        public static OpcaoLocalVotacaoBuilder CriarUmaNovaOpcao()
        {
            return new OpcaoLocalVotacaoBuilder();
        }
        public OpcaoLocalVotacaoBuilder ComProtocoloID(long protocoloID)
        {
            this.protocoloID = protocoloID;
            return this;
        }
        public OpcaoLocalVotacaoBuilder ComOpcaoLocalVotacaoID(int opcaoLocalVotacaoID)
        {
            this.opcaoLocalVotacaoID = opcaoLocalVotacaoID;
            return this;
        }
        public OpcaoLocalVotacaoBuilder ComLocalVotacaoID(int localVotacaoID)
        {
            this.localVotacaoID = localVotacaoID;
            return this;
        }
        public OpcaoLocalVotacaoBuilder ComSituacaoValorID(ESituacaoOpcaoLocalVotacao situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }
        public OpcaoLocalVotacaoBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            this.profissionalSistemaID = profissionalSistemaID;
            return this;
        }
        public OpcaoLocalVotacaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public OpcaoLocalVotacao Criar()
        {
            return new OpcaoLocalVotacao
            {
                OpcaoLocalVotacaoID = opcaoLocalVotacaoID,
                ProtocoloID = protocoloID,
                LocalVotacaoID = localVotacaoID,
                ProfissionalSistemaID = profissionalSistemaID,
                SituacaoValorID = situacaoValorID,
                DataCadastro = dataCadastro
            };
        }
    }
}
