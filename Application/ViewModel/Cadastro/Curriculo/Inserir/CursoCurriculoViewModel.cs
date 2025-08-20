using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Cadastro.Curriculo.Inserir
{
    public class CursoCurriculoViewModel
    {
        [Display(Name = "Descrição:")]
        public string DescricaoCurso { get; set; } // deixei com esse nome, pq sempre aparece campo como Descricao. E poderá dar problema futuramente

        [Display(Name = "Ano início:")]
        public int? AnoInicio { get; set; }

        [Display(Name = "Ano término:")]
        public int? AnoTermino { get; set; }
    }
}