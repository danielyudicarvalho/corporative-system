using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;

namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    public class ConsultaPublicaProfissionalSistemaViewModel : BaseViewModel
    {
        public ConsultaPublicaProfissionalSistemaViewModel()
        {
            Profissionais = new List<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema>();
        }

        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        public IEnumerable<Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema> Profissionais { get; set; }
    }
}