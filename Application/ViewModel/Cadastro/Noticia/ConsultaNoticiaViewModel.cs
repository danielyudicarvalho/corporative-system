using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.Noticia
{
    public class ConsultaNoticiaViewModel : BaseViewModel
    {
        [Display(Name = "Título")]
        public string Titulo { get; set; }

        [Display(Name = "Descrição")]
        public string Descricao { get; set; }

        [Display(Name = "Situação")]
        public ESituacaoNoticia? SituacaoValorID { get; set; }

        [Display(Name = "Dt Inicial")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Dt Final")]
        public DateTime? DataFinal { get; set; }
        public int? PerfilID { get; set; }
        public IEnumerable<NoticiaViewModel> Noticias { get; set; }

    }
}
