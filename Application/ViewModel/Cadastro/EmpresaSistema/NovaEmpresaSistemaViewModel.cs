using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Atendimento;

namespace Application.ViewModel.Cadastro.EmpresaSistema
{
    public class NovaEmpresaSistemaViewModel
    {
        [Display(Name = "CNPJ:")]
        [Required(ErrorMessage = "Informe um CNPJ.")]
        public string CpfCnpj { get; set; }

        [StringLength(156, ErrorMessage = "O campo restrição aceita no máximo 156 caracteres.")]
        [Display(Name = "Restição:")]
        public string Restricao { get; set; }

        public ProcessoPessoaJuridica Processo { get; set; }
    }
}