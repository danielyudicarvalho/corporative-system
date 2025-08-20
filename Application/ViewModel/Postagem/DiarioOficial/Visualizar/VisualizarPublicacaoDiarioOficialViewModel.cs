
namespace Application.ViewModel.Postagem.DiarioOficial.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes.Postagem;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Application.ViewModel.Base;

    public class VisualizarPublicacaoDiarioOficialViewModel : BaseViewModel
    {
        public int PublicacaoDiarioOficialID { get; set; }

        [Display(Name = "Tipo publicação:")]
        public ETipoPublicacaoDiarioOficial TipoPublicacaoDiarioOficialValorID { get; set; }

        [Display(Name = "Tipo de documento:")]
        public ETipoDocumentoDiarioOficial TipoDocumentoValorID { get; set; }
        public Guid ArquivoID { get; set; }

        [Display(Name = "Data da publicação:")]
        public DateTime DataPublicacao { get; set; }

        [Display(Name = "Edição:")]
        public int Edicao { get; set; }

        [Display(Name = "Seção:")]
        public int Secao { get; set; }

        [Display(Name = "Página:")]
        public int Pagina { get; set; }
        
        [Display(Name = "Link:")]
        public string Link { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPublicacaoDiarioOficial SituacaoValorID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }        
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public IList<VisualizarAIPublicacaoDiarioOficialViewModel> AutosDeInfracao { get; set; } = new List<VisualizarAIPublicacaoDiarioOficialViewModel>();

    }
}
