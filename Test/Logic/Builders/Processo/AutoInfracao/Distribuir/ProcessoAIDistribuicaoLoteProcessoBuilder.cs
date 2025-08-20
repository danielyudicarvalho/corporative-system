namespace Test.Logic.Builders.Processo.AutoInfracao.Distribuir
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using System;
    internal class ProcessoAIDistribuicaoLoteProcessoBuilder
    {
        private int processoAIDistribuicaoLoteProcessoID;
        private int processoAIDistribuicaoLoteID;
        private int processoAutoInfracaoID;
        private int? processoAIDistribuicaoLoteProfissionalID;
        private ESituacaoProcessoAIDistribuicaoLoteProcesso situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private ProcessoAutoInfracao processoAutoInfracao;
        private ProcessoAIDistribuicaoLoteProfissional conselheiroDistribuicao;

        internal static ProcessoAIDistribuicaoLoteProcessoBuilder CriarUmNovoProcesso()
        {
            return new ProcessoAIDistribuicaoLoteProcessoBuilder();
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComProcessoAIDistribuicaoLoteID(int processoAIDistribuicaoLoteID)
        {
            this.processoAIDistribuicaoLoteID = processoAIDistribuicaoLoteID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComProcessoAIDistribuicaoLoteProcessoID(int processoAIDistribuicaoLoteProcessoID)
        {
            this.processoAIDistribuicaoLoteProcessoID = processoAIDistribuicaoLoteProcessoID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComSituacaoValorID(ESituacaoProcessoAIDistribuicaoLoteProcesso situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            this.processoAutoInfracaoID = processoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComProcessoAIDistribuicaoLoteProfissionalID(int processoAIDistribuicaoLoteProfissionalID)
        {
            this.processoAIDistribuicaoLoteProfissionalID = processoAIDistribuicaoLoteProfissionalID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComConselheiroDistribuicao(ProcessoAIDistribuicaoLoteProfissional conselheiroDistribuicao)
        {
            this.conselheiroDistribuicao = conselheiroDistribuicao;
            processoAIDistribuicaoLoteProfissionalID = conselheiroDistribuicao.ProcessoAIDistribuicaoLoteProfissionalID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComDataCadastro()
        {
            dataCadastro = DateTime.Now;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcessoBuilder ComProcessoAutoInfracao(ProcessoAutoInfracao processoAutoInfracao)
        {
            this.processoAutoInfracao = processoAutoInfracao;
            processoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProcesso Criar()
        {
            return new ProcessoAIDistribuicaoLoteProcesso
            {
                ProcessoAIDistribuicaoLoteProcessoID = processoAIDistribuicaoLoteProcessoID,
                ProcessoAIDistribuicaoLoteID = processoAIDistribuicaoLoteID,
                ProcessoAutoInfracaoID = processoAutoInfracaoID,
                ProcessoAIDistribuicaoLoteProfissionalID = processoAIDistribuicaoLoteProfissionalID,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                ProcessoAutoInfracao = processoAutoInfracao,
                ProfissionalDistribuicao = conselheiroDistribuicao
            };
        }
    }
}