using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Postagem;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Postagem.DiarioOficial.Manutencao
{
    public class ConsultaPublicacaoDiarioOficialViewModel : BaseViewModel
    {

        [Display(Name = "Tipo publicação:")]
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }

        [Display(Name = "Tipo de documento:")]
        public ETipoDocumentoDiarioOficial? TipoDocumentoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPublicacaoDiarioOficial? SituacaoValorID { get; set; }


        [Display(Name = "Data da publicação:")]
        public DateTime? DataPublicacao { get; set; }

        [Display(Name = "Edição:")]
        public int? Edicao { get; set; }

        [Display(Name = "Seção:")]
        public int? Secao { get; set; }

        [Display(Name = "Página:")]
        public int? Pagina { get; set; }

        [Display(Name = "Nº AI")]
        public  string NumeroProtocoloAI { get; set; }


        public List<ResultadoConsultaPublicacaoDiarioOficialViewModel> Publicacoes { get; set; } = new List<ResultadoConsultaPublicacaoDiarioOficialViewModel>();


    }
}
