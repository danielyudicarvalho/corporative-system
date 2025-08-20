namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.Collections.Generic;

    internal class ProcessoAIRecursoBuilder
    {
        private int _processoAIRecursoID;
        private int _processoAutoInfracaoID;
        private int _processoAIInstanciaJulgadoraID;
        private int _defesaRecursoID;
        private ESituacaoProcessoAIRecurso _situacaoValorID;
        private ProcessoAutoInfracao _processoAutoInfracao;
        private ProcessoAIInstanciaJulgadora _processoAIInstanciaJulgadora;
        private DefesaRecurso _defesaRecurso;
        private readonly List<ProcessoAIRecursoDocumento> _documentos = new List<ProcessoAIRecursoDocumento>();

        internal static ProcessoAIRecursoBuilder CriarUmNovoProcessoAIRecurso()
        {
            return new ProcessoAIRecursoBuilder();
        }

        internal ProcessoAIRecursoBuilder ComProcessoAIRecursoID(int processoAIRecursoID)
        {
            _processoAIRecursoID = processoAIRecursoID;
            return this;
        }

        internal ProcessoAIRecursoBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            _processoAutoInfracaoID = processoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIRecursoBuilder ComProcessoAutoInfracao(ProcessoAutoInfracao processoAutoInfracao)
        {
            _processoAutoInfracao = processoAutoInfracao;
            _processoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIRecursoBuilder ComProcessoAIInstanciaJulgadoraID(int processoAIInstanciaJulgadoraID)
        {
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIRecursoBuilder ComInstanciaJulgadora(ProcessoAIInstanciaJulgadora processoAIInstanciaJulgadora)
        {
            _processoAIInstanciaJulgadora = processoAIInstanciaJulgadora;
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadora.ProcessoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIRecursoBuilder ComDefesaRecursoID(int defesaRecursoID)
        {
            _defesaRecursoID = defesaRecursoID;
            return this;
        }

        internal ProcessoAIRecursoBuilder ComDefesaRecurso(DefesaRecurso defesaRecurso)
        {
            _defesaRecurso = defesaRecurso;
            _defesaRecursoID = defesaRecurso.DefesaRecursoID;
            return this;
        }

        internal ProcessoAIRecursoBuilder ComSituacaoValorID(ESituacaoProcessoAIRecurso situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIRecursoBuilder AdicionarDocumento(ProcessoAIRecursoDocumento documento)
        {
            _documentos.Add(documento);
            return this;
        }

        internal ProcessoAIRecurso Criar()
        {
            return new ProcessoAIRecurso
            {
                DefesaRecurso = _defesaRecurso,
                DefesaRecursoID = _defesaRecursoID,
                Documentos = _documentos,
                SituacaoValorID = _situacaoValorID,
                ProcessoAutoInfracao = _processoAutoInfracao,
                ProcessoAutoInfracaoID = _processoAutoInfracaoID,
                ProcessoAIInstanciaJulgadoraID = _processoAIInstanciaJulgadoraID,
                ProcessoAIInstanciaJulgadora = _processoAIInstanciaJulgadora,
                ProcessoAIRecursoID = _processoAIRecursoID
            };
        }
    }
}