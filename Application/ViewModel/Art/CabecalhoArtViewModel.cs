namespace Application.ViewModel.Art
{
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using static System.DateTime;

    public class CabecalhoArtViewModel
    {
        public string NumeroArt;
        public ESituacaoART? SituacaoValorID;

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Nome:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        [Display(Name = "Títulos:")]
        public string Titulos { get; set; }

        [Display(Name = "Número da ART:")]
        public string NumeroArtFormatado => SituacaoValorID.HasValue && new[] { ESituacaoART.ATIVA, ESituacaoART.EM_ANÁLISE, ESituacaoART.BAIXADA, ESituacaoART.SUBSTITUÍDA }.Contains(SituacaoValorID.Value) ? NumeroArt : $"{13}{Now.Year}*******";
    }
}