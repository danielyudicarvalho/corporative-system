namespace Application.ViewModel.Receituario
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;
    public class ProdutorReceitaAgronomicaViewModel : BaseViewModel
    {
        public int ReceitaAgronomicaID { get; set; }

        [Display(Name = "Quantidade de receitas já utilizada:")]
        public int QuantidadeUtilizada { get; set; }

        [Display(Name = "Quantidade de receitas disponíveis para emissão:")]
        public int Saldo { get; set; }

        [Display(Name = "Nome produtor:")]
        [Required(ErrorMessage = "Informe o Nome.")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ produtor:")]
        [Required(ErrorMessage = "Informe o CPF/CNPJ.")]
        [StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Propriedade:")]
        [Required(ErrorMessage = "Informe a propriedade.")]
        [StringLength(96, ErrorMessage = "Máximo 96 caracteres!")]
        public string Propriedade { get; set; }

        [Display(Name = "Localização:")]
        [Required(ErrorMessage = "Informe a localização.")]
        [StringLength(156, ErrorMessage = "Máximo 156 caracteres!")]
        public string Localizacao { get; set; }

        [Display(Name = "Município:")]
        [Required(ErrorMessage = "Selecione o municipio.")]
        public int? MunicipioID { get; set; }
        public List<SelectListItem> Municipios { get; set; }

        [Display(Name = "Inscrição Estadual:")]
        //[Required(ErrorMessage = "Informe a inscrição estadual.")]
        [StringLength(9, ErrorMessage = "Máximo 9 caracteres!")]
        public string InscricaoEstadual { get; set; }

        [Display(Name = "Cultura:")]
        [Required(ErrorMessage = "Selecione a cultura.")]
        public int? CodigoCulturaIagroID { get; set; }
        public IQueryable<SelectListItem> CulturasAgronomicas { get; set; }

        [Display(Name = "Cultura:")]
        [Required(ErrorMessage = "Selecione a cultura!")]
        public int? CulturaIDIAGRO { get; set; }
        public string CulturaDescricao { get; set; }
        public List<SelectListItem> Culturas { get; set; }

    }
}
