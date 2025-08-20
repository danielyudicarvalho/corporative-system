namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Autenticacao;
    using Auto;
    using Comunicado;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class IrregularidadeAtividadeResponsavelFichaVisita
    {
        public int IrregularidadeAtividadeID { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public bool DeveGerarComunicado { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string ObservacaoAutoInfracao { get; set; }

        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual AtividadeResponsavelFichaVisita AtividadeResponsavelFichaVisita { get; set; }
        public virtual IrregularidadeFiscalizada IrregularidadeFiscalizada { get; set; }

        public virtual ICollection<ComunicadoFiscalizacao> Comunicados { get; set; } = new List<ComunicadoFiscalizacao>();
        public virtual ICollection<AutoInfracao> AutosDeInfracao { get; set; } = new List<AutoInfracao>();

        public bool PodeGerarComunicado => !Comunicados.Any() && !AutosDeInfracao.Any() && DeveGerarComunicado;
        public bool PodeGerarAutoDeInfracao => !AutosDeInfracao.Any() && IrregularidadeFiscalizada != null && IrregularidadeFiscalizada.PodeGerarAutoInfracao;

        //não mapeado
        public bool Selecionado { get; set; }
    }
}