using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Cadastro.PF;

namespace Application.ViewModel.Administracao.PessoaArea
{
    public class PesquisaPessoaAreaViewModel : BaseViewModel
    {
        [Display(Name = "CPF:"), Required(ErrorMessage = "Informe um CPF")]
        public string CpfCnpj { get; set; }

        public PessoaFisica Pessoa { get; set; }
    }
}