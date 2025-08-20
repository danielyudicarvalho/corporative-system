namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System;

    internal class ProcessoAIHistoricoBuilder
    {
        private int _processoAIHistoricoID;
        private int _processoAutoInfracaoID;
        private int? _processoAdministrativoID;
        private EAcaoProcessoAutoInfracao _acaoValorID;
        private ESituacaoProcessoAutoInfracao? _situacaoValorID;
        private int? _processoAIJulgamentoID;
        private string _justificativa;
        private int? _processoMotivoID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private EModalidadeCurso? _modalidadeValorID;
        private string _justificativaModalidade;
        private int? _processoMotivoModalidadeID;
        private ProcessoAdministrativo _processoAdministrativo;
        private ProcessoMotivo _processoMotivo;
        private ProcessoMotivo _processoMotivoModalidade;
        private ProcessoAutoInfracao _processoAutoInfracao;
        private ProcessoAIJulgamento _processoAIJulgamento;

        internal static ProcessoAIHistoricoBuilder CriarUmNovoProcessoAIHistoricoBuilder()
        {
            return new ProcessoAIHistoricoBuilder();
        }

        internal ProcessoAIHistoricoBuilder ComProcessoAIHistoricoID(int processoAIHistoricoID)
        {
            _processoAIHistoricoID = processoAIHistoricoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoAIJulgamentoID(int processoAIJulgamentoID)
        {
            _processoAIJulgamentoID = processoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoAIJulgamento(ProcessoAIJulgamento processoAIJulgamento)
        {
            _processoAIJulgamento = processoAIJulgamento;
            _processoAutoInfracaoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoAutoInfracaoID(int processoAutoInfracaoID)
        {
            _processoAutoInfracaoID = processoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoAutoInfracao(ProcessoAutoInfracao processoAutoInfracao)
        {
            _processoAutoInfracao = processoAutoInfracao;
            _processoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComSituacaoValorID(ESituacaoProcessoAutoInfracao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoMotivoID(int processoMotivoID)
        {
            _processoMotivoID = processoMotivoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoMotivo(ProcessoMotivo processoMotivo)
        {
            _processoMotivo = processoMotivo;
            _processoMotivoID = processoMotivo.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComModalidade(EModalidadeCurso modalidadeValorID)
        {
            _modalidadeValorID = modalidadeValorID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComJustificativaModalidade(string justificativaModalidade)
        {
            _justificativaModalidade = justificativaModalidade;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoMotivoModalidadeID(int processoMotivoModalidadeID)
        {
            _processoMotivoModalidadeID = processoMotivoModalidadeID;
            return this;
        }

        internal ProcessoAIHistoricoBuilder ComProcessoMotivoModalidade(ProcessoMotivo processoMotivoModalidade)
        {
            _processoMotivoModalidade = processoMotivoModalidade;
            _processoMotivoModalidadeID = processoMotivoModalidade.ProcessoMotivoID;
            return this;
        }

        internal ProcessoAIHistorico Criar()
        {
            return new ProcessoAIHistorico
            {
                ProcessoAIHistoricoID = _processoAIHistoricoID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                ProcessoAdministrativo = _processoAdministrativo,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                Justificativa = _justificativa,
                ProcessoMotivo = _processoMotivo,
                ProcessoMotivoID = _processoMotivoID,
                ProcessoAutoInfracao = _processoAutoInfracao,
                ProcessoAutoInfracaoID = _processoAutoInfracaoID,
                ProcessoAIJulgamento = _processoAIJulgamento,
                ProcessoAIJulgamentoID = _processoAIJulgamentoID,
                AcaoValorID = _acaoValorID,
                ModalidadeValorID = _modalidadeValorID,
                ProcessoMotivoModalidadeID = _processoMotivoModalidadeID,
                ProcessoMotivoModalidade = _processoMotivoModalidade,
                JustificativaModalidade = _justificativaModalidade
            };
        }
    }
}