namespace Application.ViewModel.Diaria.Documento
{
    using System;
    using Base;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    public class AutorizacaoParaPagamentoDiariaViewModel : BaseViewModel 
    {
        public Guid Codigo { get; set; }
        public int DiariaSolicitacaoID { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Beneficiário:")]
        public string PessoaFisica { get; set; }

        [Display(Name = "Tipo do Beneficiário:")]
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }

        [Display(Name = "Tipo da Participação:")]
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }

        [Display(Name = "Tipo da Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }

        [AllowHtml, Display(Name = "Descrição:"), Required(ErrorMessage = "Campo obrigatório!")]        
        public string Descricao { get; set; }

        [Display(Name = "Primeiro usuário:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? PrimeiroUsuarioID { get; set; }
        public List<SelectListItem> Usuarios { get; set; }

        [Display(Name = "Segundo usuário:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? SegundoUsuarioID { get; set; }
    }
}
