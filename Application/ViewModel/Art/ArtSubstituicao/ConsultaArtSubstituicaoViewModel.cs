namespace Application.ViewModel.Art.ArtSubstituicao
{
    using Base;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Art;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaArtSubstituicaoViewModel : BaseViewModel
    {
        public ConsultaArtSubstituicaoViewModel()
        {
            Substituicoes = new List<ResultadoPesquisaArtSubstituicaoViewModel>();
        }

        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }
        public int ProfissionalID { get; set; }

        [Display(Name = "Nome do Profissional:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Número ART Origem:")]
        public string NumeroArtOrigem { get; set; }

        [Display(Name = "Número ART Substituta:")]
        public string NumeroArtSubstituta { get; set; }

        [Display(Name = "Situação Análise:")]
        public ESituacaoAprovacaoSubstituicaoART? SituacaoAnaliseValorID { get; set; }

        [Display(Name = "Tipo da ART:")]
        public ETipoArt? TipoArtValorID { get; set; }

        public IEnumerable<ResultadoPesquisaArtSubstituicaoViewModel> Substituicoes { get; set; }
    }
}