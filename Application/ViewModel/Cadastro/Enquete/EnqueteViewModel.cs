namespace Application.ViewModel.Cadastro.Enquete
{
    using System.Web.Mvc;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class EnqueteViewModel
    {
        public int EnqueteID { get; set; }

        [Display(Name = "Descrição:"),AllowHtml]
        [Required(ErrorMessage = "Informe a Descrição!")]
        [StringLength(200, ErrorMessage = "Máximo 500 caracteres!")]
        public string Descricao { get; set; }

        [Display(Name = "Pergunta:")]
        [Required(ErrorMessage = "Informe a Pergunta!")]
        public int? PerguntaID { get; set; }
        public List<Domain.Logic.Entities.Cadastro.Pergunta> Perguntas { get; set; }

        [Display(Name = "Data de Início:")]
        [Required(ErrorMessage = "Informe a data de início!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Observação:")]
        public string Observacao { get; set; }

        [Display(Name = "Os funcionários do CREA devem responder?")]
        public bool EhCrea { get; set; }

        [Display(Name = "Os profissionais devem responder?")]
        public bool EhProfissional { get; set; }

        [Display(Name = "As empresas do sistema devem responder?")]
        public bool EhEmpresa { get; set; }
    }
}
