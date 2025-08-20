using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.InstituicaoCampus
{
    public class InstituicaoCursoViewModel
    {
        public InstituicaoCursoViewModel()
        {
            CursoID = new List<int>();
        }

        [Required(ErrorMessage = "Campo Obrigatório!")]
        public List<int> CursoID { get; set; }
    }
}
