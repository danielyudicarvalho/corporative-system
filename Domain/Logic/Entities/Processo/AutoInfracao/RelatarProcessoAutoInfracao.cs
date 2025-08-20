namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Julgamento;

    public partial class ProcessoAutoInfracao
    {
        public bool PodeRelatar()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO && ProcessoAIJulgamentoValidoID.HasValue && !UsuarioBloqueioDistribuicaoID.HasValue;
        }

        internal void Relatar(ProcessoAIJulgamentoRelator relatoTela, bool enviandoParaJulgamento, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeRelatar(usuarioLogado);
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.Relatar(relatoTela, enviandoParaJulgamento, usuarioLogado.UsuarioID);
            if (!ProcessoAIJulgamentoValido.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
                return;
            }

            if (!enviandoParaJulgamento) return;

            if (ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID.HasValue)
            {
                AnalistaRelatorDiligenciaImpedimento = ProcessoAIJulgamentoValido.RelatorProcesso;
                AnalistaRelatorDiligenciaImpedimentoPessoaID = ProcessoAIJulgamentoValido.RelatorProcessoID;
                TipoDiligenciaImpedimentoValorID = ETipoDiligenciaImpedimentoProcessoAutoInfracao.Relato;
            }

            AtribuirSituacaoAdicionandoHistorico(ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.ObterSituacaoProcessoAIDeAcordoComSituacaoRelato(), EAcaoProcessoAutoInfracao.Relatado, usuarioLogado.UsuarioID);
        }

        internal void VerificaSePodeRelatar(UsuarioLogado usuarioLogado)
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            VerificaSeFoiAtribuidoAoUsuarioLogado(usuarioLogado);
            if (!EhValido) return;

            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO);
            if (!EhValido) return;

            VerificaSeEstaBloqueadoParaDistribuicao();
            if (!EhValido) return;

            VerificaSeExisteUltimoJulgamentoAtivo();
        }
    }
}