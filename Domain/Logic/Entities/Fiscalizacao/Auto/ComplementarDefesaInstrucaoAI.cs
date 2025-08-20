namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using System.Linq;
    public partial class AutoInfracao
    {
        internal void ComplementarDefesa(AutoInfracaoComplementacao complementacao, int usuarioID)
        {
            var defesa = Defesas.LastOrDefault();

            if (defesa == null)
            {
                AdicionarQuebraDeRegra("Defesa não encontrada!");
                return;
            }

            if (defesa.PossuiComplementeacaoAtiva())
            {
                CancelarComplementacao(defesa.AutoInfracaoComplementacaoID.Value,usuarioID);
                
                if(!EhValido) return;
            }

            complementacao.InformarUsuarioDataSituacaoCadastro(usuarioID);

            if(complementacao.EstadoValido())
                defesa.Complementar(complementacao);
            else
                AdicionarQuebrasDeRegra(complementacao.ObterMensagens());
        }

        internal void ComplementarInstrucao(AutoInfracaoComplementacao complementacao, int usuarioID)
        {
            var instrucao = Instrucoes.LastOrDefault();

            if (instrucao == null)
            {
                AdicionarQuebraDeRegra("Instrução não encontrada!");
                return;
            }

            if (instrucao.PossuiComplementeacaoAtiva())
            {
                CancelarComplementacao(instrucao.AutoInfracaoComplementacaoID.Value, usuarioID);

                if (!EhValido) return;
            }

            complementacao.InformarUsuarioDataSituacaoCadastro(usuarioID);

            if (complementacao.EstadoValido())
                instrucao.Complementar(complementacao);
            else
                AdicionarQuebrasDeRegra(complementacao.ObterMensagens());
        }


        internal void CancelarComplementacao(int autoInfracaoComplementacaoID, int usuarioID)
        {

            var complementacao =
                Complementacoes.LastOrDefault(x => x.AutoInfracaoComplementacaoID == autoInfracaoComplementacaoID);

            if (complementacao == null)
            {
                AdicionarQuebraDeRegra("Complementação não encontrada!");
                return;
            }

            complementacao.Cancelar(usuarioID);
            
            if(complementacao.EhValido) return;

            AdicionarQuebrasDeRegra(complementacao.ObterMensagens());
        }
    }
}
