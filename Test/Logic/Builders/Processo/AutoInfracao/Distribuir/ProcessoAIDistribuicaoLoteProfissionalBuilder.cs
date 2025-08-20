namespace Test.Logic.Builders.Processo.AutoInfracao.Distribuir
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAIDistribuicaoLoteProfissionalBuilder
    {
        private int processoAIDistribuicaoLoteProfissionalID;
        private int processoAIDistribuicaoLoteID;
        private int conselheiroPessoaID;
        private ESituacaoProcessoAIDistribuicaoLoteConselheiro situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private ProfissionalSistema conselheiro;
        private IList<ProcessoAIDistribuicaoLoteProcesso> processosDistribuicao = new List<ProcessoAIDistribuicaoLoteProcesso>();

        internal static ProcessoAIDistribuicaoLoteProfissionalBuilder CriarUmNovoProcessoAiDistribuicaoLoteConselheiroBuilder()
        {
            return new ProcessoAIDistribuicaoLoteProfissionalBuilder();
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComProcessoAIDistribuicaoLoteID(int processoAIDistribuicaoLoteID)
        {
            this.processoAIDistribuicaoLoteID = processoAIDistribuicaoLoteID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComProcessoAIDistribuicaoLoteProfissionalID(int processoAIDistribuicaoLoteProfissionalID)
        {
            this.processoAIDistribuicaoLoteProfissionalID = processoAIDistribuicaoLoteProfissionalID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComConselheiroPessoaID(int conselheiroPessoaID)
        {
            this.conselheiroPessoaID = conselheiroPessoaID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComSituacaoValorID(ESituacaoProcessoAIDistribuicaoLoteConselheiro situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComDataCadastro()
        {
            dataCadastro = DateTime.Now;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder ComConselheiro(ProfissionalSistema conselheiro)
        {
            this.conselheiro = conselheiro;
            conselheiroPessoaID = conselheiro.PessoaID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissionalBuilder AdicionarProcesso(ProcessoAIDistribuicaoLoteProcesso processo)
        {
            processosDistribuicao.Add(processo);
            return this;
        }

        internal ProcessoAIDistribuicaoLoteProfissional Criar()
        {
            return new ProcessoAIDistribuicaoLoteProfissional
            {
                ProcessoAIDistribuicaoLoteID = processoAIDistribuicaoLoteID,
                ProcessoAIDistribuicaoLoteProfissionalID = processoAIDistribuicaoLoteProfissionalID,
                ConselheiroPessoaID = conselheiroPessoaID,
                Conselheiro = conselheiro,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                ProcessosDistribuicao = processosDistribuicao
            };
        }
    }
}