namespace Application.ViewModel.Processo.Administrativo.Postagem.AR
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ReceberARProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdmPostagemID { get; set; }

        [Display(Name = "Data Cadastro AR:")]
        public DateTime DataCadastroAR { get; set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Número AR:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroAR { get; set; }

        [Display(Name = "AR Recebido?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EBoleano? RecebeuAR { get; set; }

        [Display(Name = "Data Recebimento:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataRecebimento { get; set; }

        [Display(Name = "Data Devolução:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataDevolucao { get; set; }

        [Display(Name = "Motivos:")]
        public List<int> MotivosDevolucao { get; set; } = new List<int>();

        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();
        public NovoAnexoViewModel Anexo { get; set; }
    }
}
