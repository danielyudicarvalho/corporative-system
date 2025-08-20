using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using System.Collections.Generic;

namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    public partial class FichaVisita
    {
        public void AprovarConclusao(int usuarioID) 
        {
            VerificaSeEstaComSituacao(ESituacaoFichaVisita.AGUARDANDO_VALIDAÇÃO);
            
            if (!EhValido) return;                       

            SituacaoValorID = ESituacaoFichaVisita.AGUARDANDO_ASSINATURA;
            
            AdicionarSituacao(SituacaoValorID, usuarioID);
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

            JustificativaSituacao = null;
            MotivoFiscalizacaoSituacaoID = null;
            
        }

        public void RejeitarConclusao(List<MotivoFiscalizacao> motivos,string justificativa, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoFichaVisita.AGUARDANDO_VALIDAÇÃO);

            if (!EhValido) return;

            SituacaoValorID = ESituacaoFichaVisita.PENDENTE;

            AdicionarSituacao(new FichaVisitaSituacao(SituacaoValorID, motivos,justificativa, usuarioID));
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

            JustificativaSituacao = justificativa;
            MotivoFiscalizacaoSituacaoID = null;
        }

    }
}
