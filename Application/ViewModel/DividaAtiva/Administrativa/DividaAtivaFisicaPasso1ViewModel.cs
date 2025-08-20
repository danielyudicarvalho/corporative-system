namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using Base;
    using Cadastro.Pessoa;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class DividaAtivaFisicaPasso1ViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Número Processo:"), Required(ErrorMessage = "Campo obrigatório!"), MaxLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string NumeroProcesso { get; set; }

        [Display(Name = "Interessado/Autuado:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? PessoaID { get; set; }
        public List<PessoaViewModel> Interessados { get; set; } = new List<PessoaViewModel>();

        [Display(Name = "Tipo do Processo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoProcessoDividaAtivaFisica? TipoProcessoValorID { get; set; }

        [Display(Name = "Data do Cadastro/Recebimento:"), Required(ErrorMessage = "Campo obrigatório!"), DataType(DataType.Date, ErrorMessage = "Data em formato inválido")]
        public DateTime? DataRecebimento { get; set; }

        //Visualizar - Edição
        public string Interessado { get; set; }
    }
}