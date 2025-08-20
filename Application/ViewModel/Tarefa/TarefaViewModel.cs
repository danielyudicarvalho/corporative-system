namespace Application.ViewModel.Tarefa
{
    using Cadastro.Arquivo.Anexo;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Base;
    public class TarefaViewModel  : BaseViewModel
    {
        public int TarefaID { get; set; }

        [Display(Name = "Origem:")]
        [Required(ErrorMessage = "Selecione uma área.")]
        public int? AreaOrigemID { get; set; }
        public List<SelectListItem> AreasOrigem { get; set; }

        [Display(Name = "Destino:")]
        [Required(ErrorMessage = "Selecione uma área.")]
        public int? AreaDestinoID { get; set; }
        public List<SelectListItem> AreasDestino { get; set; }

        [Display(Name = "Solicitação externa?")]
        public bool EhDestinoExterno { get; set; }

        public bool PodeSolicitarParaExterno { get; set; }

        [Display(Name = "Serviços:")]
        [Required(ErrorMessage = "Selecione uma serviço.")]
        public int? ServicoID { get; set; }
        public List<SelectListItem> Servicos { get; set; }


        [Display(Name = "Prioridade:")]
        [Required(ErrorMessage = "Selecione uma prioridade.")]
        public EPrioridade PrioridadeValorID { get; set; }

        [Display(Name = "Descrição:")]
        [Required(ErrorMessage = "Informe a descrição da tarefa.")]
        public string Descricao { get; set; }


        [Display(Name = "Data da abertura:")]
        [Required(ErrorMessage = "Informe a data da abertura.")]
        public DateTime? DataAbertura { get; set; }

        [Display(Name = "Contato:")]
        [StringLength(100, ErrorMessage = "O campo contato suporta no máximo 100 caracteres.")]
        public string Contato { get; set; }

        public List<NovoAnexoViewModel> Anexos { get; set; } = new List<NovoAnexoViewModel>();
    }
}