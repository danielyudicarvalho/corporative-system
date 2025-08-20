namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Administracao;
    using Cadastro;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;
    using Entities.Art;
    using System;
    using System.Collections.Generic;

    public class AtividadeResponsavelFichaVisita
    {
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public int ResponsavelFichaVisitaID { get; set; }
        public int? AtividadeFiscalizadaID { get; set; }
        public ETipoExecucao? TipoExecucaoValorID { get; set; }
        public int? FaseExecucaoFiscalizacaoID { get; set; }
        public decimal? Area { get; set; }
        public int? UnidadeMedidaAreaID { get; set; }
        public int? NumeroPavimentos { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ResponsavelFichaVisita ResponsavelFichaVisita { get; set; }
        public virtual AtividadeFiscalizada AtividadeFiscalizada { get; set; }
        public virtual FaseExecucaoFiscalizacao FaseExecucaoFiscalizacao { get; set; }
        public virtual UnidadeAtividadeArt UnidadeMedidaArea { get; set; }

        public virtual ICollection<ArtRrtAtividadeResponsavelFichaVisita> ArtsRrtsAtividadeResponsavelFichaVisita { get; set; } = new List<ArtRrtAtividadeResponsavelFichaVisita>();
        public virtual ICollection<IrregularidadeAtividadeResponsavelFichaVisita> IrregularidadesFiscalizadas { get; set; } = new List<IrregularidadeAtividadeResponsavelFichaVisita>();
        public virtual ICollection<Area> AreasModalidade { get; set; } = new List<Area>();
    }
}