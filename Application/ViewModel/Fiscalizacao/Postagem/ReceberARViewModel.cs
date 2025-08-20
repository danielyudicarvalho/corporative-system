namespace Application.ViewModel.Fiscalizacao.Postagem
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Arquivo.Anexo;

    public class ReceberARViewModel : BaseViewModel
    {
        public int AutoInfracaoID { get; set; }
        public int ControlePostagemID { get; set; }

        [Display(Name = "AR Recebido?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? RecebeuAR { get; set; }

        [Display(Name = "Data Recebimento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataRecebimento { get; set; }

        [Display(Name = "Data Devolução:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataDevolucao { get; set; }

        [Display(Name = "Motivos:")]
        public List<int> MotivosDevolucao { get; set; } = new List<int>();
        public List<SelectListItem> TodosMotivos { get; set; } = new List<SelectListItem>();

        public NovoAnexoViewModel Anexo { get; set; }
        public AutoInfracao AutoInfracao { get; set; }
    }
}