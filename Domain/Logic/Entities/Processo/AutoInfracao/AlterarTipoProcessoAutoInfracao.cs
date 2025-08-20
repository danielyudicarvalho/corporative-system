namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administrativo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using System.Linq;

    public partial class ProcessoAutoInfracao
    {
        private readonly ESituacaoProcessoAutoInfracao[] _situacoesQueImpedemAlterarTipoDoProcesso =
        {
            ESituacaoProcessoAutoInfracao.JULGADO,
            ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO,
            ESituacaoProcessoAutoInfracao.ARQUIVADO,
            ESituacaoProcessoAutoInfracao.PRESCRITO,
            ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
            ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA,
            ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA
        };

        public bool PodeAlterarTipoProcesso()
        {
            return ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && !_situacoesQueImpedemAlterarTipoDoProcesso.Contains(SituacaoValorID);
        }

        internal void AlterarTipoDoProcesso(int usuarioID, ETipoProcessoAutoInfracao tipoProcesso)
        {
            VerificaSePodeAlterarTipoDoProcesso(tipoProcesso);
            if (!EhValido) return;

            TipoProcessoValorID = tipoProcesso;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAutoInfracao.Alterado_Tipo_do_Processo, usuarioID);
        }

        private void VerificaSePodeAlterarTipoDoProcesso(ETipoProcessoAutoInfracao tipoProcesso)
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            if (_situacoesQueImpedemAlterarTipoDoProcesso.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"O Tipo do Processo não pode ser alterado pois a situação atual do processo ({SituacaoValorID.Descricao()}) não permite alteração!");

            if (TipoProcessoValorID == tipoProcesso)
                AdicionarQuebraDeRegra($"O Tipo do Processo já consta como {tipoProcesso.Descricao()}!");
        }
    }
}