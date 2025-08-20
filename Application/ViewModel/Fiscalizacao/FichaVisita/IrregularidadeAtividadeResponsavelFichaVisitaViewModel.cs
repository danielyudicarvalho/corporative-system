namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;

    public class IrregularidadeAtividadeResponsavelFichaVisitaViewModel
    {
        public int IrregularidadeAtividadeID { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public bool DeveGerarComunicado { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        //public UsuarioViewModel UsuarioAtualizacao { get; set; }
        public AtividadeResponsavelFichaVisitaViewModel AtividadeResponsavelFichaVisita { get; set; }
        public IrregularidadeFiscalizadaViewModel IrregularidadeFiscalizada { get; set; }
    }
}