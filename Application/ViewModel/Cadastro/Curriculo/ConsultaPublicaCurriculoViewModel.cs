namespace Application.ViewModel.Cadastro.Curriculo
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.Entities.Cadastro.Curriculo;
    public class ConsultaPublicaCurriculoViewModel : BaseViewModel
    {
        public ConsultaPublicaCurriculoViewModel()
        {
            Curriculos = new List<Curriculo>();
            Municipios = new List<SelectListItem>();
            Titulos = new List<SelectListItem>();
        }

        [Required(ErrorMessage = "Informe o número da figura!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Município:")]
        [Required(ErrorMessage = "Informe o município!")]
        public int MunicipioID { get; set; }
        public List<SelectListItem> Municipios { get; set; }

        [Display(Name = "Título:")]
        [Required(ErrorMessage = "Informe o título!")]
        public int TituloProfissionalID { get; set; }
        public List<SelectListItem> Titulos { get; set; }

        [Display(Name = "Nome Profissional (opcional):")]        
        public string Nome { get; set; }
        
        public List<Curriculo> Curriculos { get; set; }        
    }
}