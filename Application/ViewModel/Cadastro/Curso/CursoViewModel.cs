namespace Application.ViewModel.Cadastro.Curso
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations;

    public class CursoViewModel
    {
        public int CursoID { get; set; }

        [Display(Name = "Nome:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Nome { get; set; }

        [Display(Name = "Registro Nacional:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int RegistroNacional { get; set; }

        [Display(Name = "Titulo Profissional:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int TituloProfissionalID { get; set; }

        public TituloProfissional TituloProfissional { get; set; }
    }
}