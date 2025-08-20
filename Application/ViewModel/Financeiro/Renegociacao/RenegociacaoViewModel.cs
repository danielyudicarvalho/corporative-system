using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Anuidade.Poco;
using Domain.Logic.Entities.Cadastro;

namespace Application.ViewModel.Financeiro.Renegociacao
{
    public class RenegociacaoViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Required(ErrorMessage = "Informe o CPF ou CNPJ.")]
        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        public DateTime VencimentoPrimeiraParcela { get; set; }

        public Pessoa Pessoa { get; set; }

        public  int Exercicio { get; set; }

        public  int Parcela { get; set; }

        public List<Divida> Dividas { get; set; }

    }
}
