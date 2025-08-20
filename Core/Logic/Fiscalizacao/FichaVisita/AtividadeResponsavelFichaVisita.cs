namespace Core.Logic.Fiscalizacao.FichaVisita
{
    using System;
    using System.Collections.Generic;
    using Administracao;
    using ConstantTypes.Fiscalizacao;
    using Cadastro;

    public class AtividadeResponsavelFichaVisita
    {
        public AtividadeResponsavelFichaVisita()
        {
            AreasModalidade = new List<Area>();
            ArtsRrtsAtividadeResponsavelFichaVisita = new List<ArtRrtAtividadeResponsavelFichaVisita>();
            IrregularidadesFiscalizadas = new List<IrregularidadeAtividadeResponsavelFichaVisita>();
        }

        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public int ResponsavelFichaVisitaID { get; set; }
        public int? AtividadeFiscalizadaID { get; set; }
        public ETipoExecucao? TipoExecucaoValorID { get; set; }
        public int? FaseExecucaoFiscalizacaoID { get; set; }
        public decimal? Area { get; set; }
        public int? NumeroPavimentos { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ResponsavelFichaVisita ResponsavelFichaVisita { get; set; }
        public virtual AtividadeFiscalizada AtividadeFiscalizada { get; set; }
        public virtual FaseExecucaoFiscalizacao FaseExecucaoFiscalizacao { get; set; }

        public virtual ICollection<ArtRrtAtividadeResponsavelFichaVisita> ArtsRrtsAtividadeResponsavelFichaVisita { get; set; }
        public virtual ICollection<IrregularidadeAtividadeResponsavelFichaVisita> IrregularidadesFiscalizadas { get; set; }
        public virtual ICollection<Area> AreasModalidade { get; set; }
    }
}
