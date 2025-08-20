using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Administracao.Servico;
using Application.ViewModel.Base;

namespace Application.ViewModel.Tarefa.Apontamento
{
    public class AlterarServicoTarefaApontamentoViewModel : BaseViewModel
    {
        public int TarefaID { get; set; }

        [Display(Name = "Serviço:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ServicoID { get; set; }
        public List<ServicoViewModel> Servicos { get; set; } = new List<ServicoViewModel>();
    }
}