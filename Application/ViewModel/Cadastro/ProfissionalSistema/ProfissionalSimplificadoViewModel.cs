namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class ProfissionalSimplificadoViewModel : BaseViewModel
    {
        public ProfissionalSimplificadoViewModel()
        {
            TitulosValidos = new List<ProfissionalTituloVisualizacaoViewModel>();
        }

        public int PessoaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        public EUF UFRegistroID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Cpf:")]
        public string Cpf { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }
        public IEnumerable<ProfissionalTituloVisualizacaoViewModel> TitulosValidos { get; set; }
    }
}
