namespace Application.ViewModel.Administracao.Area
{
    using Base;
    using Cadastro.Municipio;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class EditarOuInserirAreaViewModel : BaseViewModel
    {
        public int AreaID { get; set; }
        public bool EhEdicao { get; set; }
        public List<InserirAreaRamalViewModel> Ramais { get; set; } = new List<InserirAreaRamalViewModel>();

        [Display(Name = "Sigla:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(10, ErrorMessage = "A sigla deve possuir no máximo 10 caracteres!")]
        public string Sigla { get; set; }

        [Display(Name = "E-mail:"), StringLength(255, ErrorMessage = "O e-mail deve possuir no máximo 255 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(255, ErrorMessage = "O e-mail deve possuir no máximo 255 caracteres!")]
        public string Descricao { get; set; }

        [Display(Name = "Município:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MunicipioID { get; set; }
        public IEnumerable<MunicipioViewModel> MunicipiosMS { get; set; } = new List<MunicipioViewModel>();

        [Display(Name = "Área Principal:")]
        public int? AreaPaiID { get; set; }
        public IEnumerable<AreaViewModel> AreasAtivas { get; set; } = new List<AreaViewModel>();

        [Display(Name = "Permite Tarefa Externa?:")]
        public bool PermiteTarefaExterna { get; set; }
    }
}