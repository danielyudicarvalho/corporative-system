namespace Application.ViewModel.Fiscalizacao.Auto
{
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class ComplementarDefesaInstrucaoAIViewModel : BaseViewModel
    {
        public int AutoInfracaoID { get; set; }

        [Display(Name = "Tipo do responsável:")]
        [Required(ErrorMessage = "Informe o tipo do resonsável!")]
        public ETipoResponsavelFiscalizacaoSistema? TipoResponsavel { get; set; }

        [Display(Name = "Profissional:")]
        [Required(ErrorMessage = "Informe o profissional!")]
        public int? ProfissionalPessoaID { get; set; }

        [Display(Name = "Empresa:")]
        [Required(ErrorMessage = "Informe a empresa!")]
        public int? EmpresaPessoaID { get; set; }

        [Display(Name = "Art:")]
        public int? ArtID { get; set; }

        [Display(Name = "Observação:"),AllowHtml]
        public string Observacao { get; set; }
    }
}
