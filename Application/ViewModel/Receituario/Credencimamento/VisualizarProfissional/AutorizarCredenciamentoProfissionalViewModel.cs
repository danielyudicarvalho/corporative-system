using System;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Receituario.Credencimamento.VisualizarProfissional
{
    public class AutorizarCredenciamentoProfissionalViewModel : BaseViewModel
    {
        public int ReceitaAgroCredenciamentoID { get; set; }
        public bool Autoriza { get; private set; }

        [Display(Name = "Interessado:")]
        public string Interessado { get; set; }

        [Required(ErrorMessage = "Informe a sua senha.")]
        [Display(Name = "Senha:")]
        [StringLength(80, ErrorMessage = "A {0} deve possuir no mínimo {2} caracteres.", MinimumLength = 6)]
        public string Senha { get; set; }

        [Required(ErrorMessage = "Informe a sua decisão.")]
        [Display(Name = "Autoriza?")]
        public EBoleano? EBoleano
        {
            get { return eBoleano; }
            set
            {
                Autoriza = Convert.ToBoolean(value);
                eBoleano = value;
            }
        }
        private EBoleano? eBoleano;
    }
}
