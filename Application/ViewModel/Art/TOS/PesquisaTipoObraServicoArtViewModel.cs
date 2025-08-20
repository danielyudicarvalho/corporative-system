using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.Entities.Art.Tos;

namespace Application.ViewModel.Art.TOS
{
    public class PesquisaTipoObraServicoArtViewModel : BaseViewModel
    {
        [StringLength(256, ErrorMessage = "Máximo 256 caracteres!")]
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoGrupoArt? SituacaoValorID { get; set; }

        [Display(Name = "Câmara:")]
        public EAreaInstancia? AreaID { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        [Display(Name = "Número da decisão:")]
        public string NumeroDecisao { get; set; }

        [Display(Name = "Obra/Serviço:")]
        public int? TipoObraServicoArtPaiID { get; set; }
        public IEnumerable<SelectListItem> Tipos { get; set; }


        //[Display(Name = "Subgrupo:")]
        //public int GrupoArtID { get; set; }
        //public IEnumerable<SelectListItem> SubGruposArt { get; set; }

        public IQueryable<TipoObraServicoArt> TiposObraServicoArts { get; set; }

    }
}
