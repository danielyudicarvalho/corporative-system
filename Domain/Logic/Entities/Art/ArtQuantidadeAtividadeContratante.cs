namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using System;

    public class ArtQuantidadeAtividadeContratante : BaseEntity
    {
        private bool _excluir;

        public ArtQuantidadeAtividadeContratante() { }

        public ArtQuantidadeAtividadeContratante(int atividadeTecnicaArtID, decimal quantidade)
        {
            AtividadeTecnicaArtID = atividadeTecnicaArtID;
            Quantidade = quantidade;
        }

        public int AtividadeTecnicaArtID { get; set; }
        public int ContratanteArtID { get; set; }
        public decimal Quantidade { get; set; }

        public virtual AtividadeTecnicaArt AtividadeTecnicaArt { get; set; }
        public virtual ContratanteArt ContratanteArt { get; set; }

        public bool GetHashCode(Object obj)
        {
            if (!(obj is ArtQuantidadeAtividadeContratante artQuantidadeAtividadeContratante)) return false;

            return AtividadeTecnicaArt.GetHashCode(artQuantidadeAtividadeContratante.AtividadeTecnicaArt)
                   && Quantidade == artQuantidadeAtividadeContratante.Quantidade;
        }

        internal void MarcarParaExcluir()
        {
            _excluir = true;
        }

        public bool DeveExcluir()
        {
            return _excluir;
        }

        public override bool EstadoValido()
        {
            if (Quantidade <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quantidade!");

            if (AtividadeTecnicaArtID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a atividade técnica!");

            return EhValido;
        }
    }
}