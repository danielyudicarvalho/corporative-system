namespace Application.ViewModel.Art.Emissao.AtividadeTecnica
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using System.Linq;

    [Serializable]
    public class NovaAtividadeTecnicaArtViewModel : BaseArtViewModel
    {
        public int AtividadeTecnicaArtID { get; set; }
        public int? TipoObraServicoComplementoArtID { get; set; }

        [Display(Name = "Nível:"), Required(ErrorMessage = "Informe o Nível.")]
        public int? NivelOperacaoArtID { get; set; }
        public IEnumerable<SelectListItem> Niveis { get; set; } = new List<SelectListItem>();

        [Display(Name = "Atividade:"), Required(ErrorMessage = "Informe a Atividade.")]
        public int? AtividadeArtID { get; set; }
        public IEnumerable<SelectListItem> AtividadesArt { get; set; } = new List<SelectListItem>();

        [Display(Name = "Obra / Serviço:"), Required(ErrorMessage = "Informe a Obra / Serviço.")]
        public int? TipoObraServicoArtID { get; set; }
        public IEnumerable<SelectListItem> TiposObraServico { get; set; } = new List<SelectListItem>();

        [Display(Name = "Unidade Medida:"), Required(ErrorMessage = "Informe a Unidade Medida.")]
        public int? UnidadeMedidaAtividadeArtID { get; set; }
        public IEnumerable<SelectListItem> UnidadesMedidasAtividadeArt { get; set; } = new List<SelectListItem>();

        [Display(Name = "Quantidade:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public decimal? Quantidade { get; set; }
        public IEnumerable<AtividadeTecnicaArtViewModel> AtividadesTecnicas { get; set; } = new List<AtividadeTecnicaArtViewModel>();
        public IList<AtividadeTecnicaArtViewModel> AtividadesTecnicasSemDeXPara { get; set; } = new List<AtividadeTecnicaArtViewModel>();

        public void Editar(int atividadeID)
        {
            var atividade = AtividadesTecnicas.FirstOrDefault(x => x.AtividadeTecnicaArtID == atividadeID);

            if(atividade == null) return;

            AtividadeTecnicaArtID = atividade.AtividadeTecnicaArtID;
            AtividadeArtID = atividade.AtividadeArtID;
            TipoObraServicoArtID = atividade.TipoObraServicoComplementoArtID.HasValue ? atividade.TipoObraServicoComplementoArtID : atividade.TipoObraServicoArtID;
            NivelOperacaoArtID = atividade.NivelOperacaoArtID;
            Quantidade = atividade.Quantidade;
            UnidadeMedidaAtividadeArtID = atividade.UnidadeMedidaAtividadeArtID;
        }
    }
}