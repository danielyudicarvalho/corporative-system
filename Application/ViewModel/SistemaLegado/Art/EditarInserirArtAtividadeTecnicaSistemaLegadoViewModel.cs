namespace Application.ViewModel.SistemaLegado.Art
{
    using Commons.Util;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel
    {
        public EditarInserirArtAtividadeTecnicaSistemaLegadoViewModel()
        {
            Id = Guid.NewGuid();
        }

        public long AtividadeArtID { get; set; }
        public Guid Id { get; set; }

        [Display(Name = "Nível:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Nivel { get; set; }
        public string DescricaoNivel { get; set; }
        public List<SelectListItem> Niveis { get; set; } = new List<SelectListItem>();

        [Display(Name = "Objeto:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Atividade { get; set; }
        public string DescricaoAtividade { get; set; }
        public List<SelectListItem> Atividades { get; set; } = new List<SelectListItem>();

        [Display(Name = "Classificaçäo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Codigo { get; set; }
        public string Classificacao { get; set; }
        public List<SelectListItem> Classificacoes { get; set; } = new List<SelectListItem>();

        [Display(Name = "Unidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Unidade { get; set; }
        public List<SelectListItem> Unidades { get; set; } = new List<SelectListItem>();
        public string DescricaoUnidade { get; set; }

        [Display(Name = "Quantidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Quantidade { get; set; }

        public override string ToString()
        {
            return $"{Atividade} - {DescricaoAtividade} | {Codigo} - {Classificacao} | {Nivel} - {DescricaoNivel} | {Quantidade.StrToDecimalNull():N4} | {Unidade} - {DescricaoUnidade}";
        }

        public string AtividadeFormatadaSemQuantidade()
        {
            return $"{Atividade} - {DescricaoAtividade} | {Codigo} - {Classificacao} | {Nivel} - {DescricaoNivel} | {Unidade} - {DescricaoUnidade}";
        }
    }
}