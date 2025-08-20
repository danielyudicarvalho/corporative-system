namespace Application.ViewModel.DividaAtiva.Executiva.Envio
{
    using Base;
    using Cadastro.Pessoa;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel : BaseViewModel
    {
        [Display(Name = "CPF/CNPJ Executado:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Tipo do Processo:")]
        public ETipoProcessoDividaAtiva? TipoProcessoValorID { get; set; }

        public List<PessoaViewModel> Executados { get; set; } = new List<PessoaViewModel>();
    }
}