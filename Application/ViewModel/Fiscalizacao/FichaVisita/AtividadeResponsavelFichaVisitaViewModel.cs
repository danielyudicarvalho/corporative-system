namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System;

    public class AtividadeResponsavelFichaVisitaViewModel
    {
        public AtividadeResponsavelFichaVisitaViewModel()
        {
            //AreasModalidade = new List<AreaViewModel>();
            //ArtsRrtsAtividadeResponsavelFichaVisita = new List<ArtRrtAtividadeResponsavelFichaVisitaViewModel>();
            //IrregularidadesFiscalizadas = new List<IrregularidadeAtividadeResponsavelFichaVisitaViewModel>();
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

        public ResponsavelFichaVisitaViewModel ResponsavelFichaVisita { get; set; }
        //public AtividadeFiscalizadaViewModel AtividadeFiscalizada { get; set; }
        //public FaseExecucaoFiscalizacaoViewModel FaseExecucaoFiscalizacao { get; set; }

        //public List<ArtRrtAtividadeResponsavelFichaVisitaViewModel> ArtsRrtsAtividadeResponsavelFichaVisita { get; set; }
        //public List<IrregularidadeAtividadeResponsavelFichaVisitaViewModel> IrregularidadesFiscalizadas { get; set; }
        //public List<AreaViewModel> AreasModalidade { get; set; }
    }
}
