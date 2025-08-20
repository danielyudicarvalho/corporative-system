namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using ConstantTypes;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using Julgamento;
    using System.Linq;

    public partial class ProcessoAutoInfracao
    {
        public bool PodeAlterarSituacaoRelato()
        {
            return SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO 
                && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && ProcessoAIJulgamentoValido?.ProcessoAIInstanciaJulgadora?.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA;
        }

        internal void AlterarSituacaoRelato(ProcessoAIJulgamentoRelator relatoTela, int usuarioID)
        {
            VerificaSePodeAlterarSituacaoRelato();
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.AlterarSituacaoRelato(relatoTela, usuarioID);
            if (!ProcessoAIJulgamentoValido.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
                return;
            }

            AtribuirSituacaoAdicionandoHistorico(ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.ObterSituacaoProcessoAIDeAcordoComSituacaoRelato(), EAcaoProcessoAutoInfracao.Atualizar_Situação, usuarioID);
        }

        public bool PodeAlterarSituacaoPenalidadeJulgamento()
        {
            return new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO }.Contains(SituacaoValorID) && ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;
        }

        internal void AlterarSituacaoPenalidadeJulgamento(ProcessoAIJulgamento julgamentoTela, int usuarioID)
        {
            VerificaSePodeAlterarSituacaoJulgamento();
            if (!EhValido) return;

            ProcessoAIJulgamentoValido.AlterarSituacaoPenalidadeJulgamento(julgamentoTela, usuarioID);
            if (ProcessoAIJulgamentoValido.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAIJulgamentoValido.ObterMensagens());
        }

        private void VerificaSePodeAlterarSituacaoRelato()
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO);
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void VerificaSePodeAlterarSituacaoJulgamento()
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO });
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
    }
}