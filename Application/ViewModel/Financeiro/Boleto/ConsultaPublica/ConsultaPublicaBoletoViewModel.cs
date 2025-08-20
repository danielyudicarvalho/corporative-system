namespace Application.ViewModel.Financeiro.Boleto.ConsultaPublica
{
    using Base;
    using Commons.Util;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    [Serializable]
    public class ConsultaPublicaBoletoViewModel : BaseViewModel
    {
        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Informe o CPF/CNPJ!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Verificação de segurança:"), Required(ErrorMessage = "Informe o número da figura acima!")]
        public string ValorCaptcha { get; set; }

        public List<ResultadoConsultaPublicaBoletoViewModel> Boletos { get; set; } = new List<ResultadoConsultaPublicaBoletoViewModel>();

        public void EstadoValido()
        {
            ValidarCaptcha(ValorCaptcha);

            CpfCnpj = CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(CpfCnpj)) return;

            AdicionarQuebraDeRegra("Informe o CPF/CNPJ!");
        }
    }
}