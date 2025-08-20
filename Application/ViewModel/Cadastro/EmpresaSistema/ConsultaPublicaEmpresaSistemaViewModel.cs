namespace Application.ViewModel.Cadastro.EmpresaSistema
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Base;
    public class ConsultaPublicaEmpresaSistemaViewModel : BaseViewModel
    {
        public ConsultaPublicaEmpresaSistemaViewModel()
        {
            Empresas = new List<EmpresaSistema>();
        }

        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CNPJ:")]
        public string CpfCnpj { get; set; }

        public IEnumerable<EmpresaSistema> Empresas { get; set; }
    }
}