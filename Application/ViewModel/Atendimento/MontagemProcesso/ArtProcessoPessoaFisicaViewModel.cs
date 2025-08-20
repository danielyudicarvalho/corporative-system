namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;

    public class ArtProcessoPessoaFisicaViewModel
    {
        public int ArtProcessoPessoaFisicaID { get; set; }
        public int ProcessoID { get; set; }
        public string NumeroArt { get; set; }
        public string TipoArt { get; set; }
        public string Contratante { get; set; }
        public int? ArtID { get; set; }
        public int? SolicitacaoItemArtID { get; set; }
        public int? ArtProcessoPessoaFisicaAnteriorID { get; set; }
        public ESituacaoArtProcessoPessoaFisica SituacaoValorID { get; set; }

        public SolicitacaoItemArt SolicitacaoItemArt { get; set; }
        public ArtProcessoPessoaFisica ArtProcessoPessoaFisicaAnterior { get; set; }
        public Art Art { get; set; }

        public bool ArtPodeSerImpressa { get; set; }
    }
}