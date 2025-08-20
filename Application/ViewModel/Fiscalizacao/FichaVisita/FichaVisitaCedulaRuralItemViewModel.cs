using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Art;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Fiscalizacao;
using Domain.Logic.Entities.Receituario;

namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    public class FichaVisitaCedulaRuralItemViewModel
    {
        public FichaVisitaCedulaRuralItemViewModel()
        {
            ServicosFinalidade = new List<TipoServicoFinalidade>();
            Culturas = new List<Cultura>();
        }

        public int FichaVisitaCedulaRuralItemID { get; set; }
        public int FichaVisitaID { get; set; }
        public ETipoFinalidade TipoFinalidadeID { get; set; }
        public EUnidadeAtividadeArt UnidadeAtividadeArtID { get; set; }

        [Display(Name = "Serviço:")]
        public int?[] TiposServicoFinalidadeID { get; set; }
        public IEnumerable<TipoServicoFinalidade> ServicosFinalidade { get; set; }

        [StringLength(250, ErrorMessage = "Máximo 250 caracteres!")]
        public string Descricao { get; set; }

        [Display(Name = "Cultura:")]
        public int? CulturaID { get; set; }
        public IEnumerable<Cultura> Culturas { get; set; }

        [Display(Name = "Área:")]
        public decimal? Area { get; set; }

        [Display(Name = "Tipo Descrição:")]
        public ETipoDescricaoItemCedulaRural? TipoDescricaoValorID { get; set; }

        public TipoServicoFinalidade TipoServicoFinalidade { get; set; }
        public Cultura Cultura { get; set; }      
    }
}