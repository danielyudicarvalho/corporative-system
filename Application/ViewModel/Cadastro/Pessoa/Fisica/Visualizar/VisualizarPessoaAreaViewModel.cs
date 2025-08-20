namespace Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar
{
    using System;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarPessoaAreaViewModel
    {
        public int PessoaAreaID { get; set; }
        public int PessoaID { get; set; }

        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public string Area { get; set; }

        [Display(Name = "Cargo:")]
        public int? CargoID { get; set; }
        public string Cargo { get; set; }

        [Display(Name = "Data de início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data de final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Data previsão de término:")]
        public DateTime? DataPrevisaoTermino { get; set; }
        public  string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
