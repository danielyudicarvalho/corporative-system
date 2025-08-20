namespace Application.ViewModel.Art.TOS.DePara
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class ConsultaDeParaTOSViewModel : BaseViewModel
    {
        [Display(Name = "Grupo Vigente:")]
        public int? GrupoPaiID { get; set; }
        public IEnumerable<SelectListItem> GruposVigentes { get; set; } = new List<SelectListItem>();

        [Display(Name = "Subgrupo Vigente:")]
        public int? GrupoID { get; set; }

        [Display(Name = "Obra/Serviço ou Complemento Vigente:")]
        public int? TipoObraServicoArtID { get; set; }

        [Display(Name = "Novo Grupo:")]
        public int? NovoGrupoPaiID { get; set; }
        public IEnumerable<SelectListItem> NovosGrupos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Novo Subgrupo:")]
        public int? NovoGrupoID { get; set; }

        [Display(Name = "Nova Obra/Serviço ou Complemento:")]
        public int? NovoTipoObraServicoArtID { get; set; }

        [Display(Name = "Já possuiu De x Para?")]
        public EBoleano? JaPossuiuDexPara { get; set; }

        [Display(Name = "Estão em uso nas ARTs?")]
        public EBoleano? EstaoEmUsoNasARTs { get; set; }

        [Display(Name = "Foi realizado De x Para?")]
        public EBoleano? FoiRealizadoDexPara { get; set; }

        public IEnumerable<ResultadoConsultaDeParaTOSViewModel> TiposObraServicoArts { get; set; } = new List<ResultadoConsultaDeParaTOSViewModel>();
    }
}