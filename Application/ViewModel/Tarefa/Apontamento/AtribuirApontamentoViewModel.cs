namespace Application.ViewModel.Tarefa.Apontamento
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Web.Mvc;
    public class AtribuirApontamentoViewModel : BaseViewModel
    {
        public List<SelectListItem> Usuarios { get; set; }

        [Required(ErrorMessage = "Selecione um usuário.")]
        [Display(Name = "Usuário:")]
        public int UsuarioID { get; set; }
        public int  TarefaID { get; set; }
    }
}