using Application.ViewModel.Base;
using Application.ViewModel.Fiscalizacao.Auto;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Postagem;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Application.ViewModel.Postagem.DiarioOficial
{
    public class VincularAIPublicacaoDiarioOficialViewModel : BaseViewModel
    {
        public VincularAIPublicacaoDiarioOficialViewModel()
        {
            ConfigurarQuantidadesPorPaginas();
        }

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


        [Display(Name = "Nº AI:")]
        public string NumeroProtocoloAI { get; set; }

        [Display(Name = "Quantidade de registros por página:")]
        [Required(ErrorMessage ="Informe a quantidade por página!")]
        public int QuantidadePorPagina { get; set; } = EQuantidadePorPagina.C________VINTE.ToInt32();

        public IList<SelectListItem> SelectListQuantidadesPorPagina { get; set; }

        public List<ResultadoConsultaAIViewModel> Autos { get; set; } = new List<ResultadoConsultaAIViewModel>();
        public List<int> AutosSelecionados { get; set; } = new List<int>();


        private void ConfigurarQuantidadesPorPaginas() 
        {
            SelectListQuantidadesPorPagina = new List<SelectListItem>();
            for (var i = 10; i <= 100; i++ )
                SelectListQuantidadesPorPagina.Add(new SelectListItem { Text = i.ToString(), Value = i.ToString() });
        }



    }
}
