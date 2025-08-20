namespace Application.ViewModel.Reuniao.Pauta.Inserir
{
    using Base;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class InserirPautaItemViewModel : BaseViewModel
    {
        public int ReuniaoPautaID { get; set; }
        public int ReuniaoPautaItemID { get; set; }
        public int? ReuniaoPautaItemPaiID { get; set; }
        public bool PossuiProcessosAutoInfracaoOuAtendimentoVinculados { get; protected set; }
        public bool EhProcessoAIOuAtendimento { get; protected set; }

        [Display(Name = "Resumo:"), AllowHtml, Required(ErrorMessage = "Campo obrigatório!")]
        public string Resumo { get; set; }

        [Display(Name = "Ação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }

        [Display(Name = "Processo Administrativo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAdministrativoID { get; set; }
        public List<SelectListItem> ProcessosAdm { get; set; } = new List<SelectListItem>();

        [Display(Name = "Documento do Processo Administrativo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAdmDocumentoID { get; set; }
        public List<SelectListItem> DocumentosProcessoAdm { get; set; } = new List<SelectListItem>();

        [Display(Name = "Processo do Atendimento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProcessoAtendimentoID { get; set; }
        public List<SelectListItem> ProcessosAtendimento { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo Processo:")]
        public ETipoProcessoReuniaoConfiguradorPauta? TipoProcessoValorID { get; set; }
    }
}