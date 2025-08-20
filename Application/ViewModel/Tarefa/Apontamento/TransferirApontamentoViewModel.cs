using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Administracao;

namespace Application.ViewModel.Tarefa.Apontamento
{
    public class TransferirApontamentoViewModel : BaseViewModel
    {
        public int TarefaID { get; set; }

        [Display(Name = "Área para transferência:"), Required(ErrorMessage = "Selecione uma área.")]
        public int? AreaID { get; set; }
        public IQueryable<Area> Areas { get; set; }

        [Display(Name = "Serviços:"), Required(ErrorMessage = "Selecione uma serviço.")]
        public int ServicoID { get; set; }
        public IQueryable<Servico> Servicos { get; set; }
    }
}