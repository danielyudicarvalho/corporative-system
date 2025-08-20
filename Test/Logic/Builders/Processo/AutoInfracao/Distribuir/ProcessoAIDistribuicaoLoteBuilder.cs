namespace Test.Logic.Builders.Processo.AutoInfracao.Distribuir
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAIDistribuicaoLoteBuilder
    {
        private int processoAIDistribuicaoLoteID;
        private int processoAIInstanciaJulgadoraID;
        private ENivelInstanciaProcesso nivelInstanciaValorID;
        private ESituacaoProcessoAutoInfracao situacaoProcessoAIValorID;
        private ETipoProcessoAutoInfracao tipoProcessoProcessoAIValorID;
        private int? profissionalPessoaID;
        private ESituacaoProcessoAIDistribuicaoLote situacaoValorID;
        private ETipoDistribuicao tipoDistribuicaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private ProcessoAIInstanciaJulgadora instanciaJulgadora;
        private ProfissionalSistema profissionalSistema;
        private IList<ProcessoAIDistribuicaoLoteProfissional> profissionais = new List<ProcessoAIDistribuicaoLoteProfissional>();
        private IList<ProcessoAIDistribuicaoLoteProcesso> processos = new List<ProcessoAIDistribuicaoLoteProcesso>();

        internal static ProcessoAIDistribuicaoLoteBuilder CriarUmaNovaDistribuicaoLote()
        {
            return new ProcessoAIDistribuicaoLoteBuilder();
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComProcessoAIDistribuicaoLoteID(int processoAIDistribuicaoLoteID)
        {
            this.processoAIDistribuicaoLoteID = processoAIDistribuicaoLoteID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComProcessoAIInstanciaJulgadoraID(int processoAIInstanciaJulgadoraID)
        {
            this.processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComNivelInstancia(ENivelInstanciaProcesso nivelInstanciaValorID)
        {
            this.nivelInstanciaValorID = nivelInstanciaValorID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComTipoDistribuicao(ETipoDistribuicao tipoDistribuicaoValorID)
        {
            this.tipoDistribuicaoValorID = tipoDistribuicaoValorID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComSituacaoProcessoAI(ESituacaoProcessoAutoInfracao situacaoProcessoAIValorID)
        {
            this.situacaoProcessoAIValorID = situacaoProcessoAIValorID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComTipoProcessoProcessoAI(ETipoProcessoAutoInfracao tipoProcessoProcessoAIValorID)
        {
            this.tipoProcessoProcessoAIValorID = tipoProcessoProcessoAIValorID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            this.profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComSituacao(ESituacaoProcessoAIDistribuicaoLote situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComDataCadastro()
        {
            dataCadastro = DateTime.Now;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComInstanciaJulgadora(ProcessoAIInstanciaJulgadora instanciaJulgadora)
        {
            this.instanciaJulgadora = instanciaJulgadora;
            processoAIInstanciaJulgadoraID = instanciaJulgadora.ProcessoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder ComProfissional(ProfissionalSistema profissional)
        {
            profissionalSistema = profissional;
            profissionalPessoaID = profissional.PessoaID;
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder AdicionarProcesso(ProcessoAIDistribuicaoLoteProcesso processo)
        {
            processos.Add(processo);
            return this;
        }

        internal ProcessoAIDistribuicaoLoteBuilder AdicionarConcelheiro(ProcessoAIDistribuicaoLoteProfissional conselheiro)
        {
            profissionais.Add(conselheiro);
            return this;
        }

        internal ProcessoAIDistribuicaoLote Criar()
        {
            return new ProcessoAIDistribuicaoLote
            {
                TipoDistribuicaoValorID = tipoDistribuicaoValorID,
                ProcessoAIDistribuicaoLoteID = processoAIDistribuicaoLoteID,
                ProcessoAIInstanciaJulgadoraID = processoAIInstanciaJulgadoraID,
                NivelInstanciaValorID = nivelInstanciaValorID,
                SituacaoProcessoAIValorID = situacaoProcessoAIValorID,
                ProfissionalPessoaID = profissionalPessoaID,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                InstanciaJulgadora = instanciaJulgadora,
                Profissionais = profissionais,
                Processos = processos,
                ProfissionalSistema = profissionalSistema,
                TipoProcessoProcessoAIValorID = tipoProcessoProcessoAIValorID
            };
        }
    }
}