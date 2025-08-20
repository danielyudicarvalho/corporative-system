namespace Application.ViewModel.Art.Visualizar
{
    using System;

    public class VisualizarArtQuantidadeAtividadeContratanteViewModel
    {
        public int AtividadeTecnicaArtID { get; set; }
        public int ContratanteArtID { get; set; }
        public decimal Quantidade { get; set; }

        public virtual VisualizarAtividadeTecnicaArtViewModel AtividadeTecnicaArt { get; set; }
        //public virtual VisualizarContratanteArtViewModel ContratanteArt { get; set; }

        public bool GetHashCode(Object obj)
        {
            if (!(obj is VisualizarArtQuantidadeAtividadeContratanteViewModel artQuantidadeAtividadeContratante)) return false;

            return AtividadeTecnicaArt.GetHashCode(artQuantidadeAtividadeContratante.AtividadeTecnicaArt)
                   && Quantidade == artQuantidadeAtividadeContratante.Quantidade;
        }
    }
}
