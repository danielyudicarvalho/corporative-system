using System;

namespace Application.ViewModel.Fiscalizacao.FichaVisita.Visualizar
{
    public class VisualizarIrregularidadeAtividadeResponsavelFichaVisitaViewModel
    {
        public int IrregularidadeAtividadeID { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public bool DeveGerarComunicado { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}
