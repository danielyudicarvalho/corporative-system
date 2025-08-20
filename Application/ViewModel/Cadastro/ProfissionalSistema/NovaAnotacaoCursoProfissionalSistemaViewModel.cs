namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class NovaAnotacaoCursoProfissionalSistemaViewModel : BaseViewModel
    {
        public int ProfissionalSistemaID { get; set; }
        public string NomeProfissional { get; set; }

        [Display(Name = "Tipo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoAnotacaoCurso? TipoValorID { get; set; }

        [Display(Name = "Instituição de Ensino:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres!")]
        public string InstituicaoEnsino { get; set; }

        [Display(Name = "Nome do Curso:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {2} caracteres!")]
        public string NomeCurso { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Descricao { get; set; }

        [Display(Name = "Data de Início:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data da Conclusão:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataConclusao { get; set; }
    }
}