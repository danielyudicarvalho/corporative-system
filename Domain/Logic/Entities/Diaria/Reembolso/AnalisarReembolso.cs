namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using ConstantTypes;
    using Reembolso;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        internal DiariaReembolso ObterReembolsoParaRealizarAnalise(int diariaReembolsoID)
        {
            var reembolso = ObterReembolsoPorID(diariaReembolsoID);
            if (!reembolso.EhValido) return reembolso;

            reembolso.VerificaSeEstaComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE);
            return reembolso;
        }

        public void AnalisarReembolso(DiariaReembolso analisarReembolso, int usuarioID)
        {
            var reembolso = ObterReembolsoPorID(analisarReembolso.DiariaReembolsoID);
            if (!reembolso.EhValido)
            {
                AdicionarQuebrasDeRegra(reembolso.ObterMensagens());
                return;
            }

            reembolso.Analisar(analisarReembolso, usuarioID);
            if (reembolso.EhValido) return;

            AdicionarQuebrasDeRegra(reembolso.ObterMensagens());
        }

        internal DiariaReembolso ObterReembolsoPorID(int diariaReembolsoID)
        {
            var reembolso = Reembolsos.FirstOrDefault(r => r.DiariaReembolsoID == diariaReembolsoID);
            if (reembolso != null) return reembolso;

            reembolso = new DiariaReembolso();
            reembolso.AdicionarQuebraDeRegra("Não foi possível obter o reembolso!");
            return reembolso;
        }
    }
}