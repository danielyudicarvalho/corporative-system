using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    public class ProfissionalTituloVisualizacaoViewModel
    {
        public int ProfissionalTituloID { get; set; }
        public int PessoaID { get; set; }

        [Display(Name = "Título:")]
        public string DescricaoTitulo { get; protected set; }
    }
}
