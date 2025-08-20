namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using ConstantTypes;
    using System.Collections.Generic;
    using DefesaRecurso;
    using Architecture;
    public class DefesaAutoInfracao : BaseEntity
    {
        public DefesaAutoInfracao()
        {
            HistoricoDefesas = new List<HistoricoAutoInfracao>();
        }

        public int DefesaAutoInfracaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public int DefesaRecursoID { get; set; }
        public int? AutoInfracaoComplementacaoID { get; set; }
        public virtual AutoInfracao AutoInfracao { get; set; }
        public virtual DefesaRecurso DefesaRecurso { get; set; }
        public virtual AutoInfracaoComplementacao Complementacao { get; set; }
        public virtual ICollection<HistoricoAutoInfracao> HistoricoDefesas { get; set; }

        public bool PossuiComplementeacaoAtiva()
        {
            return Complementacao?.SituacaoValorID == ESituacaoAIComplementacaoDefesaInstrucao.ATIVO;
        }
        internal void Complementar(AutoInfracaoComplementacao complementacao)
        {
            Complementacao = complementacao;
        }

        public override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }
    }
}
