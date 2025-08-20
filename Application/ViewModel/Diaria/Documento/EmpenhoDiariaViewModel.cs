namespace Application.ViewModel.Diaria.Documento
{
    using System;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    public class EmpenhoDiariaViewModel : BaseViewModel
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

        [Display(Name = "Usuários:")]
        [Required(ErrorMessage = "Informe ao menos um usuário!")]
        public List<int> UsuarioIds { get; set; }
        public List<SelectListItem> Usuarios { get; set; }

        public List<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();
    }
}
