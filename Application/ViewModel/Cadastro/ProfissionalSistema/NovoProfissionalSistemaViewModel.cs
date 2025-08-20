using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Atendimento;

namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    public class NovoProfissionalSistemaViewModel
    {
        [Display(Name = "CPF:")]
        [Required(ErrorMessage = "Informe um CPF.")]
        public string CpfCnpj { get; set; }
        public string RegistroNacionalProfissional { get; set; }

        public ProcessoPessoaFisica Processo { get; set; }

        public List<ProfissionalTituloViewModel> Titulos { get; set; }
    }
}