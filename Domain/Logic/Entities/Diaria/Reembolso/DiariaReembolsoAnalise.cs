namespace Domain.Logic.Entities.Diaria.Reembolso
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaReembolso
    {
        public bool PodeAnalisar()
        {
            return SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE;
        }

        public void Analisar(DiariaReembolso analisarReembolso, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE);
            if (!EhValido) return;

            SituacaoAnaliseValorID = analisarReembolso.SituacaoAnaliseValorID;
            JustificativaAnalise = analisarReembolso.JustificativaAnalise;
            MotivosRejeicao = analisarReembolso.MotivosRejeicao;
            DataAnalise = Now;
            UsuarioAnaliseID = usuarioID;

            EstadoValidoAnalisar();
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(EAcaoDiariaReembolso.Análise_de_Reembolso_Realizada, SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.DEFERIDO ? ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO : ESituacaoDiariaReembolso.REJEITADO, usuarioID);
        }

        private void EstadoValidoAnalisar()
        {
            if (!UsuarioAnaliseID.HasValue || UsuarioAnaliseID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a usuário da analise!");

            if (!DataAnalise.HasValue || DataAnalise == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data da analise!");

            if (!SituacaoAnaliseValorID.HasValue || SituacaoAnaliseValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação da analise!");
            else if (SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO)
            {
                if (string.IsNullOrWhiteSpace(JustificativaAnalise))
                    AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

                if (!MotivosRejeicao.Any())
                    AdicionarQuebraDeRegra("Obrigatório informar ao menos um motivo!");
                else if (MotivosRejeicao.Any(m => m.SituacaoValorID == ESituacaoDiariaMotivo.CANCELADO))
                    AdicionarQuebraDeRegra("Não é permitido informar motivo cancelado!");
                else if (MotivosRejeicao.Any(m => m.TipoMotivoValorID != ETipoDiariaMotivo.Rejeitar_solicitação_de_reembolso))
                    AdicionarQuebraDeRegra($"Não é permitido informar motivo do tipo diferente de {ETipoDiariaMotivo.Rejeitar_solicitação_de_reembolso.Descricao()}!");
            }
        }
    }
}