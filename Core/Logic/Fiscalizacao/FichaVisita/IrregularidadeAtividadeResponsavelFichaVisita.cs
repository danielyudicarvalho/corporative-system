using System.Collections.Generic;
using Core.Logic.Fiscalizacao.Comunicado;

namespace Core.Logic.Fiscalizacao.FichaVisita
{
    public class IrregularidadeAtividadeResponsavelFichaVisita
    {
        public IrregularidadeAtividadeResponsavelFichaVisita()
        {
            Comunicados = new List<ComunicadoFiscalizacao>();
        }

        public int IrregularidadeAtividadeID { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
        public int AtividadeResponsavelFichaVisitaID { get; set; }

        public virtual AtividadeResponsavelFichaVisita AtividadeResponsavelFichaVisita { get; set; }
        public virtual IrregularidadeFiscalizada IrregularidadeFiscalizada { get; set; }
        public virtual ICollection<ComunicadoFiscalizacao> Comunicados { get; set; }
    }
}
