namespace Domain.Logic.Entities.DividaAtiva
{
    using System.Linq;
    using Commons.Util;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    partial class DividaAtiva
    {
        public bool PodeDarAndamentoNaReanaliseRealizada()
        {
            return SituacaoValorID == ESituacaoDividaAtiva.REANÁLISE_REALIZADA
                          && TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração
                          && ProcessoAutoInfracao.SituacaoDaPenalidadeDoJulgamentoValidoEhGrauMaximoOuGrauMinimo();
        }
        internal bool PodeAtualizaraPenalidade()
        {
            return PodeDarAndamentoNaReanaliseRealizada() && DividaAtivaAI.SituacaoPenalidadeValorID != ProcessoAutoInfracao.ObterSituacaoDaPenalidadeJulgamentoValido();
        }

        internal void VerificaSePodeDarAndamentoNaReanaliseRealizada()
        {
            VerificaSeEstaComSituacao(ESituacaoDividaAtiva.REANÁLISE_REALIZADA);
            VerificaSeEhDoTipo(ETipoProcessoDividaAtiva.Auto_de_infração);

            if (!EhValido) return;

            if (!ProcessoAutoInfracao.SituacaoDaPenalidadeDoJulgamentoValidoEhGrauMaximoOuGrauMinimo())
                AdicionarQuebraDeRegra($"O grau da penalidade  ({ProcessoAutoInfracao?.ProcessoAIJulgamentoValido?.SituacaoPenalidadeValorID.Descricao()}) só permite o arquivamento do processo!");
        }

        internal void VerificaSePodeAtualizarPenalidade()
        {
            VerificaSePodeDarAndamentoNaReanaliseRealizada();
            if (!EhValido) return;

            if (DividaAtivaAI.SituacaoPenalidadeValorID == ProcessoAutoInfracao.ObterSituacaoDaPenalidadeJulgamentoValido())
                AdicionarQuebraDeRegra($"O grau da penalidade ({ProcessoAutoInfracao.ObterSituacaoDaPenalidadeJulgamentoValido().Descricao()}) não foi alterado!");
        }

        internal void VerificaAtualizarParaUltimaSituacaoAposReanaliseRealizada()
        {
            VerificaSePodeDarAndamentoNaReanaliseRealizada();
            if (!EhValido) return;

            if (DividaAtivaAI.SituacaoPenalidadeValorID != ProcessoAutoInfracao.ObterSituacaoDaPenalidadeJulgamentoValido())
                AdicionarQuebraDeRegra($"O grau da penalidade ({ProcessoAutoInfracao.ObterSituacaoDaPenalidadeJulgamentoValido().Descricao()}) sofreu alteração!");
        }

        internal void AtualizarPenalidade(decimal novoValorOriginal, decimal novoValorDevido, int usuarioID)
        {
            VerificaSePodeAtualizarPenalidade();

            if (!EhValido) return;

            DividaAtivaAI.AtualizarPenalidade(novoValorOriginal, novoValorDevido, ProcessoAutoInfracao.ObterSituacaoDaPenalidadeJulgamentoValido(), usuarioID);

            if (!DividaAtivaAI.EhValido)
            {
                AdicionarQuebrasDeRegra(DividaAtivaAI.ObterMensagens());
                return;
            }

            foreach (var cobranca in CobrancasAtivas)
            {
                cobranca.Cancelar(usuarioID);
                if (cobranca.EhValido) continue;

                AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                return;
            }

            DividaAtivaCobrancaValidaID = null;
            AtualizarSituacaoGerandoHistorico(ESituacaoDividaAtiva.GERADO, EAcaoDividaAtiva.Revisão_da_decisão________Alteração_da_penalidade, usuarioID);
        }

        internal void AtualizarParaUltimaSituacaoAposReanaliseRealizada(int usuarioID)
        {

            VerificaAtualizarParaUltimaSituacaoAposReanaliseRealizada();
            if(!EhValido) return;

            var historicoInicial = Historicos.LastOrDefault(x => x.SituacaoValorID == ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA);
            if (historicoInicial == null)
            {
                AdicionarQuebraDeRegra($"Não foi possível obter o histórico {ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA.Descricao()}!");
                return;
            }

            var situacaoAnterior = Historicos.LastOrDefault(x => x.SituacaoValorID.HasValue && x.SituacaoValorID != ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA && x.DividaAtivaHistoricoID < historicoInicial.DividaAtivaHistoricoID)?.SituacaoValorID ?? ESituacaoDividaAtiva.GERADO;

            AtualizarSituacaoGerandoHistorico(situacaoAnterior, EAcaoDividaAtiva.Atualizar_Situação, usuarioID);

        }
    }
}
