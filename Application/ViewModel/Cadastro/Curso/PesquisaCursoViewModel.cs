using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Cadastro.Curso
{
    public class PesquisaCursoViewModel : BaseViewModel
    {
        public PesquisaCursoViewModel()
        {
            Cursos = new List<CursoViewModel>();
        }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Registro Nacional:")]
        public int? RegistroNacional { get; set; }

        public List<CursoViewModel> Cursos { get; set; }
    }
}